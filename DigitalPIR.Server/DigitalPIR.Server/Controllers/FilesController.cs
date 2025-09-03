using AutoMapper;
using ClosedXML.Excel;
using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.Options;
using MimeKit;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static DigitalPIR.Server.Controllers.PIRsController;
using static System.Net.WebRequestMethods;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly HttpClient client;
        private readonly IMapper mapper;
        private readonly AppSettings _appSettings;

        private readonly IWebHostEnvironment _env;

        private excellFormat format_cols = new excellFormat();
        private Models.Company company;

        private List<DbbContentDto> users;
        private List<DbbContentDto> models;
        private List<DbbContentDto> plants;
        private List<DbbContentDto> suppliers;

        private List<Models.Users> AllUsers;
        private List<VehicleModel> AllModels;
        private List<Plants> AllPlants;
        private List<Supplier> AllSuppliers;

        public FilesController(DatabaseContext context, IMapper mapper, IWebHostEnvironment env, IOptions<AppSettings> appSettings)
        {
            this.context = context;
            this.mapper = mapper;
            _env = env;
            _appSettings = appSettings.Value;

            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            client = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://10.91.49.59:10204/"),
                //BaseAddress = new Uri("https://localhost:7226/"),
            };
        }

        [EnableCors]
        [HttpPost]
        public async Task<ActionResult<ServiceResponse<UploadPartsResponse>>> UploadFiles([FromForm] PostDataDto request)
        {
            ServiceResponse<UploadPartsResponse> response = new ServiceResponse<UploadPartsResponse>();
            if (request.Files == null)
            {
                response.Message = "No files uploaded.";
                response.Success = false;
                return BadRequest(response);
            }
            if (request.CompanyId == 0)
            {
                response.Message = "Company ID is required.";
                response.Success = false;
                return BadRequest(response);
            }
            if (request.Files.Length==0)
            {
                response.Message = "One or more files are empty.";
                response.Success = false;
                return BadRequest(response);
            }
            if (!request.Files.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                response.Message = "All files must be in .xlsx format.";
                response.Success = false;
                return BadRequest(response);
            }

            //validamos si todas las columnas requeridas estan en el excel
           var responseValidateColumns = await ValidateFormatFile(request.Files);
            if(responseValidateColumns.Count > 0)
            {
                response.Data = new UploadPartsResponse
                {
                    Success = false,
                    NotFoundColumns = responseValidateColumns
                };
                response.Message = " Not Found Some Columns (Invalid Format)";
                response.Success = false;
                return BadRequest(response);
            }

            company = await context.Companies.Include(e => e.Flags).FirstOrDefaultAsync(p => p.CompanyID == request.CompanyId);
            //string[] uploadedFiles = new string[request.Files.Count];
            List<PartsDto> dtTable;

            this.AllUsers = await context.Users.Where(p => p.IsActive).AsNoTracking().ToListAsync();
            this.AllModels = await context.VehicleModels.Where(p => p.IsActive).AsNoTracking().ToListAsync();
            this.AllPlants = await context.Plants.Where(p => p.IsActive).AsNoTracking().ToListAsync();
            this.AllSuppliers = await context.Suppliers.Where(p => p.IsActive).AsNoTracking().ToListAsync();

            this.users = AllUsers.Select(p => new DbbContentDto { ID = p.UserID, Text = p.DisplayName }).ToList();
            this.models = AllModels.Select(p => new DbbContentDto { ID = p.ModelID, Text = p.Code }).ToList();
            this.plants = AllPlants.Select(p => new DbbContentDto { ID = p.PlantID, Text = p.Code }).ToList();
            this.suppliers = AllSuppliers.Select(p => new DbbContentDto { ID = p.SupplierID, Text = p.SupplierNumber }).ToList();

            var file = request.Files;
            //creamos la tabla de partes que ya contiene el resumen
            var responseRegisters = await GetDataTableFromExcel(file);
            var resumen = responseRegisters.Resume;
            dtTable = responseRegisters.Parts;
                int counter = 0;
              //  int updated = 0;
               // int added = 0;

                foreach (var row in dtTable)
                {

                    PartMaster _part = await context.PartsMaster.FirstOrDefaultAsync(p => p.PartNumber == row.PartNumber) ?? new PartMaster();

                     _part.PartNumber = row.PartNumber;
                     _part.AditionalPartNumber = row.AditionalPartNumber;
                     _part.Model = await context.VehicleModels.FirstOrDefaultAsync(m => m.ModelID == row.ModelID);
                     _part.CompasStaff = await context.Users.FirstOrDefaultAsync(u => u.UserID == row.StaffUserID);
                     _part.PartDescription = row.PartDescription;
                     _part.SupplierInfo = await context.Suppliers.FirstOrDefaultAsync(s => s.SupplierID == row.SupplierInfoID);
                     _part.IsActive = true;
                    _part.Company = company;
                //agregamos la relacion con el supplier staff
                if (row.SupplierStaffID != 0)
                {
                    _part.SupplierStaff = await context.Users.FirstOrDefaultAsync(u => u.UserID == row.SupplierStaffID);
                }
                else
                {
                    _part.SupplierStaff = null;
                }
                
                if (row.MotherCompanyStaffUserID != null && company.Flags.UsesMotherCompanyStaff)
                    {
                        _part.MotherCompanyStaff = await context.Users.FirstOrDefaultAsync(u => u.UserID == row.MotherCompanyStaffUserID);
                    }
                   
                    if (row.PlantID != null)
                    {
                        _part.Plant = await context.Plants.FirstOrDefaultAsync(p => p.PlantID == row.PlantID);
                    }
                   

                    if (_part.PartID != 0)
                    {
                        context.Update(_part);
                    resumen.TotalUpdatedParts++;
                    //updated++;
                    }
                    else
                    {
                        context.Add(_part);
                    resumen.TotalInsertedParts++;
                    // added++;
                }
                        

                    counter++;
                    Console.WriteLine(counter);

                
                await context.SaveChangesAsync();
              //  Console.WriteLine($"Parts Added: {added}");
              //  Console.WriteLine($"Parts Updated: {updated}");
              //  Console.WriteLine($"Total Parts: {updated}");
            }

            this.users = null;
            this.models = null;
            this.plants = null;
            this.suppliers = null;

            resumen.Success = true;
            response.Data = resumen;
            response.Success = true;
            response.Message = "Files processed successfully.";

            return Ok(response);
        }

        [HttpPost("UploadUsers")]
        public async Task<ActionResult> UploadBulkUsers(IFormFile file)
        {
            try
            {
                await GetDataForUsers(file);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }


            return Ok();
        }

        [EnableCors]
        [HttpPost("UploadEvidences")]
        public async Task<ActionResult<FileUpload>> UploadEvidences(int pirId, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            trustedFileNameForStorage = Path.GetRandomFileName();

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                var path = "uploads\\attachents";
                using var content = new MultipartFormDataContent();
                var fileContent = new StreamContent(file.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                content.Add(content: new StringContent(path), name: "dir");
                content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                content.Add(
                    content: fileContent,
                    name: "file",
                fileName: file.FileName
                );

                var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {file.FileName}");
                }
            }
            else
            {
                var path = Path.Combine(_appSettings.FilePath, "uploads\\attachents", trustedFileNameForStorage);

                await using FileStream fs = new(path, FileMode.Create);
                await file.CopyToAsync(fs);
            }

            #region local
            //var path = Path.Combine(_appSettings.FilePath, "uploads\\attachents", trustedFileNameForStorage);

            //await using FileStream fs = new(path, FileMode.Create);
            //await file.CopyToAsync(fs);
            #endregion

            #region remote
            //var path = "uploads\\attachents";
            //using var content = new MultipartFormDataContent();
            //var fileContent = new StreamContent(file.OpenReadStream());
            //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            //content.Add(content: new StringContent(path), name: "dir");
            //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
            //content.Add(
            //    content: fileContent,
            //    name: "file",
            //fileName: file.FileName
            //);

            //var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
            //if (!response.IsSuccessStatusCode)
            //{
            //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {file.FileName}");
            //}
            #endregion

            uploadResult.FileName = unstrustedFileName;
            uploadResult.StorageFileName = trustedFileNameForStorage;
            uploadResult.ContentType = file.ContentType;
            uploadResult.UploadDate = DateTime.Now;

            context.Add(uploadResult);
            await context.SaveChangesAsync();
            FileUpload entity = await context.FileUpload.Where(f => f.FileUploadId == uploadResult.FileUploadId).FirstOrDefaultAsync();

            if (entity == null)
            {
                return NotFound("No hay file");
            }

            PIR pir = await context.PIR.Where(p => p.PIRID == pirId).FirstOrDefaultAsync();
            if (pir != null)
            {
                if (pir.Attachments != null)
                {
                    pir.Attachments.Add(uploadResult);
                }
                else
                {
                    pir.Attachments = new List<FileUpload>();
                    pir.Attachments.Add(uploadResult);
                }
            }
            await context.SaveChangesAsync();

            return Ok(uploadResult);

        }

        [EnableCors]
        [HttpPost("UploadPartsDocumentation")]
        public async Task<ActionResult<FileUpload>> UploadPartsDocumentation(int pirId, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            var pir = await context.PIR.Include(p => p.Company).ThenInclude(p => p.Flags).FirstOrDefaultAsync(p => p.PIRID == pirId);

            if (pir != null)
            {
                trustedFileNameForStorage = Path.GetRandomFileName();

                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    var baseD = $"uploads\\documentation\\{pir.Company.Flags.DocumentationName}\\{pir.ControlNumber}";
                    await client.GetAsync($"ServerFiles/CreateDirectory?dir={baseD}");
                    baseD = Path.Combine(baseD, pir.ControlNumber);
                    using var content = new MultipartFormDataContent();
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    content.Add(content: new StringContent(baseD), name: "dir");
                    content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                    content.Add(
                        content: fileContent,
                        name: "file",
                        fileName: file.FileName
                    );

                    var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {file.FileName}");
                    }
                }
                else
                {
                    var baseD = Path.Combine(_appSettings.FilePath, $"uploads\\documentation\\{pir.Company.Flags.DocumentationName}\\{pir.ControlNumber}");
                    if (!Directory.Exists(baseD))
                    {
                        Directory.CreateDirectory(baseD);
                    }

                    var path = Path.Combine(baseD, trustedFileNameForStorage);

                    await using FileStream fs = new(path, FileMode.Create);
                    await file.CopyToAsync(fs);
                }

                #region local
                //var baseD = Path.Combine(_appSettings.FilePath, $"uploads\\documentation\\{pir.Company.Flags.DocumentationName}\\{pir.ControlNumber}");
                //if (!Directory.Exists(baseD))
                //{
                //    Directory.CreateDirectory(baseD);
                //}

                //var path = Path.Combine(baseD, trustedFileNameForStorage);

                //await using FileStream fs = new(path, FileMode.Create);
                //await file.CopyToAsync(fs);
                #endregion

                #region remote
                //var baseD = $"uploads\\documentation\\{pir.Company.Flags.DocumentationName}\\{pir.ControlNumber}";
                //await client.GetAsync($"ServerFiles/CreateDirectory?dir={baseD}");
                //baseD = Path.Combine(baseD, pir.ControlNumber);
                //using var content = new MultipartFormDataContent();
                //var fileContent = new StreamContent(file.OpenReadStream());
                //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                //content.Add(content: new StringContent(baseD), name: "dir");
                //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                //content.Add(
                //    content: fileContent,
                //    name: "file",
                //    fileName: file.FileName
                //);

                //var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                //if (!response.IsSuccessStatusCode)
                //{
                //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {file.FileName}");
                //}
                #endregion

                uploadResult.FileName = unstrustedFileName;
                uploadResult.StorageFileName = trustedFileNameForStorage;
                uploadResult.ContentType = file.ContentType;
                uploadResult.UploadDate = DateTime.Now;

                context.Add(uploadResult);
                await context.SaveChangesAsync();
                FileUpload entity = await context.FileUpload.Where(f => f.FileUploadId == uploadResult.FileUploadId).FirstOrDefaultAsync();

                if (entity == null)
                {
                    return NotFound("Not found file");
                }

                if (pir.Documentation != null)
                {
                    pir.Documentation.Add(uploadResult);
                }
                else
                {
                    pir.Documentation = new List<FileUpload>();
                    pir.Documentation.Add(uploadResult);
                }
                await context.SaveChangesAsync();
            }

            return Ok(uploadResult);
        }

        [EnableCors]
        [HttpPost("UploadSupplierDocumentation")]
        public async Task<ActionResult<FileUpload>> UploadSupplierDocumentation(int pirId, int type, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            var pir = await context.PIR.Include(p => p.Company).ThenInclude(p => p.Flags).FirstOrDefaultAsync(p => p.PIRID == pirId);

            string extension = "";

            switch (type)
            {
                case 1:
                    extension = $"supplierdocumentation\\RANWarranty\\{pir.ControlNumber}"; break;
                case 2:
                    extension = $"supplierdocumentation\\Q3\\{pir.ControlNumber}"; break;
                case 3:
                    extension = $"8Dattachments\\{pir.ControlNumber}"; break;
            }

            if (pir != null)
            {
                trustedFileNameForStorage = Path.GetRandomFileName();

                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    var baseD = $"uploads\\supplierdocumentation\\{extension}\\{pir.ControlNumber}";
                    await client.GetAsync($"ServerFiles/CreateDirectory?dir={baseD}");
                    baseD = Path.Combine(baseD, pir.ControlNumber);
                    using var content = new MultipartFormDataContent();
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    content.Add(content: new StringContent(baseD), name: "dir");
                    content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                    content.Add(
                        content: fileContent,
                        name: "file",
                        fileName: file.FileName
                    );

                    var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {file.FileName}");
                    }
                }
                else
                {
                    var baseD = Path.Combine(_appSettings.FilePath, $"uploads\\{extension}");
                    if (!Directory.Exists(baseD))
                    {
                        Directory.CreateDirectory(baseD);
                    }

                    var path = Path.Combine(baseD, trustedFileNameForStorage);

                    await using FileStream fs = new(path, FileMode.Create);
                    await file.CopyToAsync(fs);
                }

                #region local
                //var baseD = Path.Combine(_appSettings.FilePath, $"uploads\\{extension}");
                //if (!Directory.Exists(baseD))
                //{
                //    Directory.CreateDirectory(baseD);
                //}

                //var path = Path.Combine(baseD, trustedFileNameForStorage);

                //await using FileStream fs = new(path, FileMode.Create);
                //await file.CopyToAsync(fs);
                #endregion

                #region remote
                //var baseD = $"uploads\\supplierdocumentation\\{extension}\\{pir.ControlNumber}";
                //await client.GetAsync($"ServerFiles/CreateDirectory?dir={baseD}");
                //baseD = Path.Combine(baseD, pir.ControlNumber);
                //using var content = new MultipartFormDataContent();
                //var fileContent = new StreamContent(file.OpenReadStream());
                //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                //content.Add(content: new StringContent(baseD), name: "dir");
                //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                //content.Add(
                //    content: fileContent,
                //    name: "file",
                //    fileName: file.FileName
                //);

                //var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                //if (!response.IsSuccessStatusCode)
                //{
                //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {file.FileName}");
                //}
                #endregion

                uploadResult.FileName = unstrustedFileName;
                uploadResult.StorageFileName = trustedFileNameForStorage;
                uploadResult.ContentType = file.ContentType;
                uploadResult.UploadDate = DateTime.Now;

                context.Add(uploadResult);
                await context.SaveChangesAsync();
                FileUpload entity = await context.FileUpload.Where(f => f.FileUploadId == uploadResult.FileUploadId).FirstOrDefaultAsync();

                switch (type)
                {
                    case 1:
                        if (entity == null)
                        {
                            return NotFound("Not found file");
                        }

                        if (pir.RANWarranty != null)
                        {
                            pir.RANWarranty.Add(uploadResult);
                        }
                        else
                        {
                            pir.RANWarranty = new List<FileUpload>();
                            pir.RANWarranty.Add(uploadResult);
                        }
                        pir.RANWarrantyDate = DateTime.Now;
                        break;
                    case 2:
                        if (entity == null)
                        {
                            return NotFound("Not found file");
                        }

                        if (pir.Q3 != null)
                        {
                            pir.Q3.Add(uploadResult);
                        }
                        else
                        {
                            pir.Q3 = new List<FileUpload>();
                            pir.Q3.Add(uploadResult);
                        }
                        pir.Q3Date = DateTime.Now;
                        break;
                    case 3:
                        if (entity == null)
                        {
                            return NotFound("Not found file");
                        }
                        if(pir.Plan == null)
                        {
                            pir.Plan = new _8D();
                        }
                        pir.Plan.InitialUploadDate = DateTime.Now;
                        pir.Plan.InitialFile = uploadResult;
                        pir.Plan.status = 1;
                        break;
                }

                await context.SaveChangesAsync();
            }

            return Ok(uploadResult);
        }

        [EnableCors]
        [HttpPost("UploadPartsRejectDocumentation")]
        public async Task<ActionResult<FileUpload>> UploadPartsRejectDocumentation(int pirId, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            var pir = await context.PIR.Include(p => p.Company).ThenInclude(p => p.Flags).FirstOrDefaultAsync(p => p.PIRID == pirId);

            if (pir != null)
            {
                trustedFileNameForStorage = Path.GetRandomFileName();

                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    var baseD = $"uploads\\rejectdocumentation\\{pir.ControlNumber}";
                    await client.GetAsync($"ServerFiles/CreateDirectory?dir={baseD}");
                    baseD = Path.Combine(baseD, pir.ControlNumber);
                    using var content = new MultipartFormDataContent();
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    content.Add(content: new StringContent(baseD), name: "dir");
                    content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                    content.Add(
                        content: fileContent,
                        name: "file",
                        fileName: file.FileName
                    );

                    var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {file.FileName}");
                    }
                }
                else
                {
                    var baseD = Path.Combine(_appSettings.FilePath, $"uploads\\rejectdocumentation\\{pir.ControlNumber}");
                    if (!Directory.Exists(baseD))
                    {
                        Directory.CreateDirectory(baseD);
                    }

                    var path = Path.Combine(baseD, trustedFileNameForStorage);

                    await using FileStream fs = new(path, FileMode.Create);
                    await file.CopyToAsync(fs);
                }

                #region local
                //var baseD = Path.Combine(_appSettings.FilePath, $"uploads\\rejectdocumentation\\{pir.ControlNumber}");
                //if (!Directory.Exists(baseD))
                //{
                //    Directory.CreateDirectory(baseD);
                //}

                //var path = Path.Combine(baseD, trustedFileNameForStorage);

                //await using FileStream fs = new(path, FileMode.Create);
                //await file.CopyToAsync(fs);
                #endregion

                #region remote
                //var baseD = $"uploads\\rejectdocumentation\\{pir.ControlNumber}";
                //await client.GetAsync($"ServerFiles/CreateDirectory?dir={baseD}");
                //baseD = Path.Combine(baseD, pir.ControlNumber);
                //using var content = new MultipartFormDataContent();
                //var fileContent = new StreamContent(file.OpenReadStream());
                //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                //content.Add(content: new StringContent(baseD), name: "dir");
                //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                //content.Add(
                //    content: fileContent,
                //    name: "file",
                //    fileName: file.FileName
                //);

                //var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                //if (!response.IsSuccessStatusCode)
                //{
                //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {file.FileName}");
                //}
                #endregion

                uploadResult.FileName = unstrustedFileName;
                uploadResult.StorageFileName = trustedFileNameForStorage;
                uploadResult.ContentType = file.ContentType;
                uploadResult.UploadDate = DateTime.Now;

                context.Add(uploadResult);
                await context.SaveChangesAsync();
                FileUpload entity = await context.FileUpload.Where(f => f.FileUploadId == uploadResult.FileUploadId).FirstOrDefaultAsync();

                if (entity == null)
                {
                    return NotFound("Not found file");
                }

                if (pir.RejectDocumentation != null)
                {
                    pir.RejectDocumentation.Add(uploadResult);
                }
                else
                {
                    pir.RejectDocumentation = new List<FileUpload>();
                    pir.RejectDocumentation.Add(uploadResult);
                }
                await context.SaveChangesAsync();
            }

            return Ok(uploadResult);
        }

        [HttpPost("supplier")]
        public async Task<ActionResult> UploadedSupplier(IFormFile file)
        {
            List<SupplierDto> dtTable;
            if (file != null)
            {
                dtTable = await GetDataFromSupplierExcel(file);

                foreach (var row in dtTable)
                {
                    Supplier supplier = new Supplier();
                    supplier = mapper.Map<Supplier>(row);

                    supplier.Contacts = new ContactGroup();
                    supplier.Contacts.Description = row.Contacts.Description;

                    supplier.Contacts.Contacts = new List<Models.Users>();
                    foreach (var user in row.Contacts.Contacts)
                    {
                        var usr = await context.Users.FirstOrDefaultAsync(p => p.UserID == user);
                        if (usr != null)
                            supplier.Contacts.Contacts.Add(usr);
                    }

                    context.Add(supplier);
                }

                await context.SaveChangesAsync();
            }
            return Ok();
        }

        [EnableCors]
        [HttpPost("Upload8D")]
        public async Task<ActionResult<_8D>> Upload8Ds([FromForm] Post8D _8d)
        {
            var pir = await context.PIR.Include(p => p.Plan).ThenInclude(p => p.InitialFile)
                .Include(p => p.Plan).ThenInclude(p => p.FinalFile)
                .Select(s => new PIR
                {
                    PIRID = s.PIRID,
                    ControlNumber = s.ControlNumber,
                    Plan = s.Plan
                })
                 .FirstOrDefaultAsync(m => m.PIRID == _8d.pirId);
            if (pir == null)
            {
                return NotFound();
            }

            if (pir.Plan == null)
            {
                pir.Plan = new _8D();
            }

            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = _8d.Files.FileName;

            trustedFileNameForStorage = Path.GetRandomFileName();

            string path = string.Empty;

            if(_appSettings.Enviroment.IsSuppliersTarget)
            {
                path = Path.Combine(_appSettings.FilePath, $"uploads\\8Dattachments\\{pir.ControlNumber}");
                using var content = new MultipartFormDataContent();
                var fileContent = new StreamContent(_8d.Files.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(_8d.Files.ContentType);

                content.Add(content: new StringContent(path), name: "dir");
                content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                content.Add(
                    content: fileContent,
                    name: "file",
                    fileName: _8d.Files.FileName
                );

                var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {_8d.Files.FileName}");
                }
            }
            else 
            {
                path = Path.Combine(_appSettings.FilePath, $"uploads\\8Dattachments\\{pir.ControlNumber}");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var finalpath = Path.Combine(path, trustedFileNameForStorage);

                await using FileStream fs = new(finalpath, FileMode.Create);
                await _8d.Files.CopyToAsync(fs);
            }

            #region local
            //var path = Path.Combine(_appSettings.FilePath, $"uploads\\8Dattachments\\{pir.ControlNumber}");
            //if (!Directory.Exists(path))
            //{
            //    Directory.CreateDirectory(path);
            //}
            //var finalpath = Path.Combine(path, trustedFileNameForStorage);

            //await using FileStream fs = new(finalpath, FileMode.Create);
            //await _8d.Files.CopyToAsync(fs);
            #endregion

            #region remote
            //var path = $"uploads\\8Dattachments\\{pir.ControlNumber}";
            //using var content = new MultipartFormDataContent();
            //var fileContent = new StreamContent(_8d.Files.OpenReadStream());
            //fileContent.Headers.ContentType = new MediaTypeHeaderValue(_8d.Files.ContentType);

            //content.Add(content: new StringContent(path), name: "dir");
            //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
            //content.Add(
            //    content: fileContent,
            //    name: "file",
            //    fileName: _8d.Files.FileName
            //);

            //var response = await client.PostAsync("ServerFiles/SaveTrusted", content);
            //if (!response.IsSuccessStatusCode)
            //{
            //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading documentation file {_8d.Files.FileName}");
            //}
            #endregion

            uploadResult.FileName = unstrustedFileName;
            uploadResult.StorageFileName = trustedFileNameForStorage;
            uploadResult.ContentType = _8d.Files.ContentType;
            uploadResult.UploadDate = DateTime.Now;

            if (_8d.ChangeState)
            {
                switch (pir.Plan.status)
                {
                    case 0:
                        pir.Plan.InitialFile = uploadResult;
                        pir.Plan.status = 1;
                        pir.Plan.InitialUploadDate = DateTime.Now;
                        break;
                    case 1:
                        pir.Plan.FinalFile = uploadResult;
                        pir.Plan.status = 2;
                        pir.Plan.FinalUploadDate = DateTime.Now;
                        break;
                }
            }
            else
            {
                string FFpath = string.Empty;
                switch (pir.Plan.status - 1)
                {
                    case 0:
                        if(_appSettings.Enviroment.IsSuppliersTarget)
                            FFpath = pir.Plan.InitialFile.StorageFileName;
                        else
                            FFpath = Path.Combine(path, pir.Plan.InitialFile.StorageFileName);

                        #region local
                        //FFpath = Path.Combine(path, pir.Plan.InitialFile.StorageFileName);
                        #endregion
                        #region remote
                        //FFpath = pir.Plan.InitialFile.StorageFileName;
                        #endregion

                        pir.Plan.InitialFile.FileName = uploadResult.FileName;
                        pir.Plan.InitialFile.StorageFileName = uploadResult.StorageFileName;
                        pir.Plan.InitialFile.ContentType = uploadResult.ContentType;
                        pir.Plan.InitialFile.UploadDate = uploadResult.UploadDate;
                        pir.Plan.InitialUploadDate = DateTime.Now;
                        break;
                    case 1:
                        if (_appSettings.Enviroment.IsSuppliersTarget)
                            FFpath = pir.Plan.FinalFile.StorageFileName;
                        else
                            FFpath = Path.Combine(path, pir.Plan.FinalFile.StorageFileName);

                        #region local
                        //FFpath = Path.Combine(path, pir.Plan.FinalFile.StorageFileName);
                        #endregion
                        #region remote
                        //FFpath = pir.Plan.FinalFile.StorageFileName;
                        #endregion

                        pir.Plan.FinalFile.FileName = uploadResult.FileName;
                        pir.Plan.FinalFile.StorageFileName = uploadResult.StorageFileName;
                        pir.Plan.FinalFile.ContentType = uploadResult.ContentType;
                        pir.Plan.FinalFile.UploadDate = uploadResult.UploadDate;
                        pir.Plan.FinalUploadDate = DateTime.Now;
                        break;
                }

                if(_appSettings.Enviroment.IsSuppliersTarget)
                    await client.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={FFpath}");
                else
                {
                    if (Directory.Exists(path))
                    {

                        if (System.IO.File.Exists(FFpath))
                        {
                            System.IO.File.Delete(FFpath);
                        }
                        if (Directory.GetFiles(path).Length == 0)
                            Directory.Delete(path);
                    }
                }

                #region local
                //if (Directory.Exists(path))
                //{

                //    if (System.IO.File.Exists(FFpath))
                //    {
                //        System.IO.File.Delete(FFpath);
                //    }
                //    if (Directory.GetFiles(path).Length == 0)
                //        Directory.Delete(path);
                //}
                #endregion
                #region remote
                //await client.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={FFpath}");
                #endregion
            }

            context.PIR.Entry(pir).Reference(x => x.Plan).IsModified = true;
            context.Update(pir.Plan);

            await context.SaveChangesAsync();
            return pir.Plan;
        }


        [HttpPost("areas")]
        public async Task<ActionResult> UploadedArea(IFormFile file)
        {
            List<AreasDto> dtTable;
            if (file != null)
            {
                dtTable = await GetDataFromAreasExcel(file);

                foreach (var row in dtTable)
                {
                    Areas area = new Areas();
                    area = mapper.Map<Areas>(row);

                    context.Add(area);
                }

                await context.SaveChangesAsync();
            }
            return Ok();
        }

        [EnableCors]
        [HttpGet("Evidence/{fileid}")]
        public async Task<IActionResult> DownloadEvidence(int fileid, int? type, string? relation)
        {
            FileUpload FileInfo = await context.FileUpload.Where(f => f.FileUploadId == fileid).FirstOrDefaultAsync();

            if (FileInfo is not null)
            {
                var dir = "attachents";
                if (type != null)
                {
                    if (relation != null)
                    {
                        switch (type)
                        {
                            case 1:
                                dir = $"8Dattachments\\{relation}";
                                break;
                            case 2:
                                dir = $"PSFiles\\{relation}";
                                break;
                            case 3:
                                dir = $"NgTickets\\{relation}";
                                break;
                            case 4:
                                dir = $"documentation\\{relation}";
                                break;
                            case 5:
                                dir = $"supplierdocumentation\\{relation}";
                                break;
                        }

                    }
                    else
                    {
                        return NotFound();
                    }
                }

                if(_appSettings.Enviroment.IsSuppliersTarget)
                {
                    var path = Path.Combine("uploads", dir, FileInfo.StorageFileName);
                    var dwnfile = await client.GetAsync($"ServerFiles/Download?dir={path}&&type={FileInfo.ContentType}");
                    var response = await dwnfile.Content.ReadAsStreamAsync();

                    return File(response, FileInfo.ContentType);
                }
                else
                {
                    var path = Path.Combine(_appSettings.FilePath, $"uploads\\{dir}", FileInfo.StorageFileName);

                    var memory = new MemoryStream();
                    using (var stream = new FileStream(path, FileMode.Open))
                    {
                        await stream.CopyToAsync(memory);
                    }
                    memory.Position = 0;
                    return File(memory, FileInfo.ContentType, Path.GetFileName(path));
                }

                //For Local storage
                #region local
                //var path = Path.Combine(_appSettings.FilePath, $"uploads\\{dir}", FileInfo.StorageFileName);

                //var memory = new MemoryStream();
                //using (var stream = new FileStream(path, FileMode.Open))
                //{
                //    await stream.CopyToAsync(memory);
                //}
                //memory.Position = 0;
                //return File(memory, FileInfo.ContentType, Path.GetFileName(path));
                #endregion

                //For remote storage
                #region remote
                //var path = Path.Combine("uploads", dir, FileInfo.StorageFileName);
                //var dwnfile = await client.GetAsync($"ServerFiles/Download?dir={path}&&type={FileInfo.ContentType}");
                //var response = await dwnfile.Content.ReadAsStreamAsync();

                //return File(response, FileInfo.ContentType);
                #endregion
            }
            return NotFound("Error File download");
        }

        [HttpGet("Recover/{relation}")]
        public async Task<ActionResult> GetResources(int relation, int type, string filename)
        {
            string path=string.Empty;
            List<ResourceUri> res = new List<ResourceUri>();
            switch (type)
            {
                case 0:
                    var pir = await context.PIR.Include(p=>p.Resources).FirstOrDefaultAsync(p=>p.PIRID == relation);
                    res = (List<ResourceUri>)pir.Resources;
                    path = Path.Combine("Resources",pir.ControlNumber); 
                    break;
                case 1:
                    var tkt = await context.NGTickets.Include(p => p.Evidence).FirstOrDefaultAsync(p => p.TicketID == relation);
                    res.Add(tkt.Evidence);
                    path = Path.Combine("NgTicketsMedia", tkt.ControlNumber);
                    break;
            }

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                var content = new MultipartFormDataContent();
                content.Add(content: new StringContent(path), name: "dir");
                content.Add(content: new StringContent(filename), name: "name");
                var response = await client.PostAsync("ServerFiles/Recover", content);
                //var headers = response.Content.Headers;
                var Rcontent = await response.Content.ReadAsStreamAsync();
                //using MemoryStream ms = new();
                //await Rcontent.CopyToAsync(ms);
                //string MediaUri = $"data:{headers.ContentType.MediaType};base64,{Convert.ToBase64String(ms.ToArray())}";
                //media.Add(MediaUri);
                return File(Rcontent, response.Content.Headers.ContentType.MediaType, filename);
            }
            else
            {
                var dir = Path.Combine(_appSettings.FilePath, path);
                if (Directory.Exists(dir))
                {
                    var full = Path.Combine(dir, filename);
                    var memory = new MemoryStream();
                    using (var file = System.IO.File.OpenRead(full))
                    {
                        await file.CopyToAsync(memory);
                    }
                    memory.Position = 0;

                    var provider = new FileExtensionContentTypeProvider();

                    if (!provider.TryGetContentType(full, out string contentType))
                    {
                        contentType = "application/octet-stream";
                    }

                    return File(memory, contentType, filename);
                }
                return StatusCode(StatusCodes.Status404NotFound);
            }

            #region local
            //var dir = Path.Combine(_appSettings.FilePath, path);
            //if (Directory.Exists(dir))
            //{
            //    var full = Path.Combine(dir, filename);
            //    var memory = new MemoryStream();
            //    using (var file = System.IO.File.OpenRead(full))
            //    {
            //        await file.CopyToAsync(memory);
            //    }
            //    memory.Position = 0;

            //    var provider = new FileExtensionContentTypeProvider();

            //    if (!provider.TryGetContentType(full, out string contentType))
            //    {
            //        contentType = "application/octet-stream";
            //    }

            //    return File(memory, contentType, filename);
            //}
            //return StatusCode(StatusCodes.Status404NotFound);
            #endregion

            #region remote
            //var content = new MultipartFormDataContent();
            //content.Add(content: new StringContent(path), name: "dir");
            //content.Add(content: new StringContent(filename), name: "name");
            //var response = await client.PostAsync("ServerFiles/Recover", content);
            ////var headers = response.Content.Headers;
            //var Rcontent = await response.Content.ReadAsStreamAsync();
            ////using MemoryStream ms = new();
            ////await Rcontent.CopyToAsync(ms);
            ////string MediaUri = $"data:{headers.ContentType.MediaType};base64,{Convert.ToBase64String(ms.ToArray())}";
            ////media.Add(MediaUri);
            //return File(Rcontent, response.Content.Headers.ContentType.MediaType, filename);
            #endregion
        }

        protected async Task<List<ColumnsNotFoundDto>> ValidateFormatFile(IFormFile file)
        {
            //este metodo funciona para validar que las columnas del excel sean correctas
            List<ColumnsNotFoundDto> notFound = new List<ColumnsNotFoundDto>();
            Regex MoCoPartNumber = new Regex(".+\\ Part Number");
            Regex MoCoStaff = new Regex(".+\\ Staff");
            using (Stream memStream = new MemoryStream())
            {
                await file.OpenReadStream().CopyToAsync(memStream);
                using(XLWorkbook workbook = new XLWorkbook(memStream))
                {
                    var row = workbook.Worksheet(1).Row(1);
                    
                            int i = 1;
                            bool IncCounterflag;
                            //Columns.Clear();
                            foreach (IXLCell cell in row.Cells())
                            {
                                IncCounterflag = true;
                                //Columns.Add(cell.Value.ToString());
                                switch (cell.Value.ToString())
                                {
                                    case "Part Number":
                                        format_cols.PartNumber_Col = i;
                                        break;
                                    case "Model":
                                        format_cols.Model_Col = i;
                                        break;
                                    case "Staff":
                                        format_cols.Staff_Col = i;
                                        break;
                                    case "Item Description":
                                        format_cols.ItemDescription_Col = i;
                                        break;
                                    case "Supplier ID":
                                        format_cols.SupplierNumber_Col = i;
                                        break;
                                    case "Supplier Country Code":
                                        format_cols.SupplierCountryCode_Col = i;
                                        break;
                                    case "Supplier Name":
                                        format_cols.SupplierName_Col = i;
                                        break;
                                    case "Plant":
                                        format_cols.Plant_Col = i;
                                        break;
                                    case "Shop":
                                        format_cols.Shop_Col = i;
                                        break;
                                case "SupplierStaff":
                                        format_cols.SupplierStaff_Col = i;
                                        break;
                            case var match when MoCoPartNumber.IsMatch(match):
                                        format_cols.MotherCopmanyPartNumber_Col = i;
                                        break;
                                    case var match when MoCoStaff.IsMatch(match):
                                        format_cols.MotherCompanyStaff_Col = i;
                                        break;
                                    default:
                                        IncCounterflag = false;
                                        break;
                                }
                                if (IncCounterflag)
                                    i++;
                            }
                            if (format_cols.PartNumber_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Part Number", Description = "This column is required" });
                            if(format_cols.MotherCopmanyPartNumber_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Mother Company Part Number", Description = "This column is required" });
                            if (format_cols.Model_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Model", Description = "This column is required" });
                            if (format_cols.Staff_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Staff", Description = "This column is required" });
                            if (format_cols.ItemDescription_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Item Description", Description = "This column is required" });
                            if (format_cols.SupplierNumber_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Supplier ID", Description = "This column is required" });
                            if (format_cols.SupplierCountryCode_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Supplier Country Code", Description = "This column is required" });
                            if (format_cols.SupplierName_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Supplier Name", Description = "This column is required" });
                            if (format_cols.Plant_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Plant", Description = "This column is required" });
                            if(format_cols.MotherCompanyStaff_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "Mother Company Staff", Description = "This column is required" });
                            if(format_cols.SupplierStaff_Col == 0)
                                notFound.Add(new ColumnsNotFoundDto { ColumnName = "SupplierStaff", Description = "This column is required" });
                }
                    }
            return notFound;

        }
        protected async Task<PartsDtoResponse> GetDataTableFromExcel(IFormFile file)
        {
            PartsDtoResponse response = new PartsDtoResponse();
            //objeto que contiene el resumen de los registros
            var resumeParts = new UploadPartsResponse();
            List<PartsDto> dtTable = new List<PartsDto>();
            
            PartsDto Columns;
           
           


            using (Stream memStream = new MemoryStream())
            {
                await file.OpenReadStream().CopyToAsync(memStream);
                using (XLWorkbook workBook = new XLWorkbook(memStream))
                {
                    Regex MoCoPartNumber = new Regex(".+\\ Part Number");
                    Regex MoCoStaff = new Regex(".+\\ Staff");
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);

                    //Loop through the Worksheet rows.
                    bool firstRow = true;

                    foreach (IXLRow row in workSheet.RowsUsed())
                    {
                        //Use the first row to add columns to DataTable.
                        if (firstRow)
                        {
                            int i = 1;
                            bool IncCounterflag;
                            //Columns.Clear();
                            foreach (IXLCell cell in row.Cells())
                            {
                                IncCounterflag = true;
                                //Columns.Add(cell.Value.ToString());
                                switch (cell.Value.ToString())
                                {
                                    case "Part Number":
                                        format_cols.PartNumber_Col = i;
                                        break;
                                    case "Model":
                                        format_cols.Model_Col = i;
                                        break;
                                    case "Staff":
                                        format_cols.Staff_Col = i;
                                        break;
                                    case "Item Description":
                                        format_cols.ItemDescription_Col = i;
                                        break;
                                    case "Supplier ID":
                                        format_cols.SupplierNumber_Col = i;
                                        break;
                                    case "Supplier Country Code":
                                        format_cols.SupplierCountryCode_Col = i;
                                        break;
                                    case "Supplier Name":
                                        format_cols.SupplierName_Col = i;
                                        break;
                                    case "Plant":
                                        format_cols.Plant_Col = i;
                                        break;
                                    case "Shop":
                                        format_cols.Shop_Col = i;
                                        break;
                                    case "SupplierStaff":
                                        format_cols.SupplierStaff_Col = i;
                                        break;      
                                    case var match when MoCoPartNumber.IsMatch(match):
                                        format_cols.MotherCopmanyPartNumber_Col = i;
                                        break;
                                    case var match when MoCoStaff.IsMatch(match):
                                        format_cols.MotherCompanyStaff_Col = i;
                                        break;
                                    default:
                                        IncCounterflag = false;
                                        break;

                                }
                                if (IncCounterflag)
                                    i++;
                            }
                            //dtTable.Add(Columns.ToArray());
                            firstRow = false;
                        }
                        else
                        {
                            //Verificamos que no es columna vacia
                            if (!row.IsEmpty())
                            {
                                Columns = new PartsDto();

                                Columns.PartNumber = row.Cell(format_cols.PartNumber_Col).Value.ToString().Trim();
                                //Columns.MotherCompanyStaffUserID = context.Users.Where(e => e.UserPrincipalName == row.Cell(format_cols.MotherCompanyStaff_Col).ToString()).Select(p => p.UserID).FirstOrDefault();
                                //Columns.StaffUserID = context.Users.Where(e => e.UserPrincipalName == row.Cell(format_cols.Staff_Col).Value.ToString()).Select(p => p.UserID).FirstOrDefault();

                                if (!row.Cell(format_cols.Staff_Col).IsEmpty())
                                { 
                                    var StaffText = row.Cell(format_cols.Staff_Col).Value.ToString().Trim().ToLower();
                                    DbbContentDto user = users.FirstOrDefault(e => e.Text.ToLower().Trim() == StaffText);
                                    if (user == null)
                                    {
                                        var sta = new Models.Users
                                        {
                                            UserPrincipalName = $"Temporal{DateTime.Now.Ticks}@compasdcpcs.local",
                                            DisplayName = StaffText,
                                            Email = string.Empty,
                                            PhoneNumber = string.Empty,
                                            JobTitle = string.Empty,
                                            IsActive = true
                                        };
                                        context.Add(sta);
                                        await context.SaveChangesAsync();
                                        AllUsers.Add(sta);
                                        Columns.StaffUserID = sta.UserID;
                                        users.Add(new DbbContentDto { ID = sta.UserID, Text = sta.DisplayName });
                                        //sumamos el contador de usuarios
                                        resumeParts.TotalCreatedUsers++;
                                    }
                                    else
                                    {
                                        Columns.StaffUserID = user.ID;
                                    }
                                }

                                Columns.PartDescription = row.Cell(format_cols.ItemDescription_Col).Value.ToString().Trim();

                                if (company.Flags.UsesMotherCompanyStaff)
                                {
                                    if (!row.Cell(format_cols.MotherCompanyStaff_Col).IsEmpty())
                                    {
                                        var MCStaffText = row.Cell(format_cols.MotherCompanyStaff_Col).Value.ToString().Trim();
                                        DbbContentDto user = users.FirstOrDefault(e => e.Text == MCStaffText);
                                        if (user == null)
                                        {
                                            var muta = new Models.Users
                                            {
                                                UserPrincipalName = $"Temporal{DateTime.Now.Ticks}@compasdcpcs.local",
                                                DisplayName = MCStaffText,
                                                Email = string.Empty,
                                                PhoneNumber = string.Empty,
                                                JobTitle = string.Empty,
                                                IsActive = true
                                            };
                                            context.Add(muta);
                                            await context.SaveChangesAsync();
                                            AllUsers.Add(muta);
                                            Columns.MotherCompanyStaffUserID = muta.UserID;
                                            users.Add(new DbbContentDto { ID = muta.UserID, Text = muta.DisplayName });
                                            //sumamos el contador de usuarios
                                            resumeParts.TotalCreatedUsers++;
                                        }
                                        else
                                        {
                                            Columns.MotherCompanyStaffUserID = user.ID;
                                        }
                                    }
                                }

                                if (company.Flags.UsesAditionalPartNumber)
                                    Columns.AditionalPartNumber = row.Cell(format_cols.MotherCopmanyPartNumber_Col).Value.ToString().Trim();
                                if (company.Flags.UsesShop)
                                    Columns.Shop = row.Cell(format_cols.Shop_Col).Value.ToString().Trim();

                                if (!row.Cell(format_cols.Model_Col).IsEmpty())
                                {
                                    var modelText = row.Cell(format_cols.Model_Col).Value.ToString().Trim();
                                    DbbContentDto model = models.FirstOrDefault(e => e.Text == modelText);
                                    if (model == null)
                                    {
                                        var mta = new VehicleModel
                                        {
                                            Code = modelText,
                                            Company = company,
                                            Description = "New Model Description Pending",
                                            IsActive = true
                                        };

                                        context.Add(mta);
                                        await context.SaveChangesAsync();
                                        AllModels.Add(mta);
                                        Columns.ModelID = mta.ModelID;
                                        models.Add(new DbbContentDto { ID = mta.ModelID, Text = mta.Code });
                                        //sumamos el contador de modelos
                                        resumeParts.TotalCreatedModels++;

                                    }
                                    else
                                    {
                                        Columns.ModelID = model.ID;
                                    }
                                }

                                if (!row.Cell(format_cols.Plant_Col).IsEmpty())
                                {
                                    var PlantText = row.Cell(format_cols.Plant_Col).Value.ToString().Trim();
                                    DbbContentDto plant = plants.FirstOrDefault(p=>p.Text == PlantText);
                                    if (plant == null)
                                    {
                                        var pta = new Plants
                                        {
                                            Code = PlantText,
                                            Description = "New Plant Description Pending",
                                            IsActive = true
                                        };

                                        context.Add(pta);
                                        await context.SaveChangesAsync();
                                        AllPlants.Add(pta);
                                        Columns.PlantID = pta.PlantID;
                                        plants.Add(new DbbContentDto { ID = pta.PlantID, Text = pta.Code });
                                        //sumamos el contador de plantas
                                        resumeParts.TotalCreatedPlants++;
                                    }
                                    else
                                    {
                                        Columns.PlantID = plant.ID;
                                    }
                                }

                                if (!row.Cell(format_cols.SupplierNumber_Col).IsEmpty())
                                {
                                    var SupText = row.Cell(format_cols.SupplierNumber_Col).Value.ToString().Trim();
                                    DbbContentDto supplier = suppliers.FirstOrDefault(p => p.Text == SupText);
                                    if (supplier == null)
                                    {
                                        var sta = new Supplier
                                        {
                                            SupplierNumber = SupText,
                                            CountryCode = row.Cell(format_cols.SupplierCountryCode_Col).Value.ToString(),
                                            SupplierName = row.Cell(format_cols.SupplierName_Col).Value.ToString()
                                        };

                                        context.Add(sta);
                                        await context.SaveChangesAsync();
                                        AllSuppliers.Add(sta);
                                        Columns.SupplierInfoID = sta.SupplierID;
                                        suppliers.Add(new DbbContentDto { ID = sta.SupplierID, Text = sta.SupplierNumber });
                                        //sumamos el contador de proveedores
                                        resumeParts.TotalCreatedSuppliers++;
                                    }
                                    else
                                    {
                                        Columns.SupplierInfoID = supplier.ID;
                                    }
                                }

                                if(!row.Cell(format_cols.SupplierStaff_Col).IsEmpty())
                                {
                                    var SupStaffText = row.Cell(format_cols.SupplierStaff_Col).Value.ToString().Trim();
                                    DbbContentDto user = users.FirstOrDefault(e => e.Text == SupStaffText);
                                    if (user == null)
                                    {
                                        //si no existe el usuario solo agregamos al resumen que el usuario no existe
                                        resumeParts.TotalSupplierStaffNotFound++;
                                    }
                                    else
                                    {
                                        Columns.SupplierStaffID = user.ID;
                                    }
                                }


                                dtTable.Add(Columns);
                            }
                        }
                    }
                }
            }
            //hacemos nuestro resumen de los registros y lo devolvemos junto con la tabla de registros
            response.Parts = dtTable;
            response.Resume = resumeParts;
            return response;
        }

        protected async Task GetDataForUsers(IFormFile file)
        {
            Models.Users Column;


            using (Stream memStream = new MemoryStream())
            {
                await file.OpenReadStream().CopyToAsync(memStream);
                using (XLWorkbook workBook = new XLWorkbook(memStream))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);

                    //Loop through the Worksheet rows.
                    bool firstRow = true;

                    foreach (IXLRow row in workSheet.Rows())
                    {
                        //Use the first row to add columns to DataTable.
                        if (firstRow)
                        {
                            firstRow = false;
                        }
                        else
                        {
                            //Verificamos que no es fila vacia
                            if (!row.IsEmpty())
                            {
                                Column = await context.Users.FirstOrDefaultAsync(p=>p.UserPrincipalName == row.Cell(1).Value.ToString()) ?? new Models.Users();

                                if(Column.ID == Guid.Empty)
                                    //validamos que si viene el GUID asignarlo
                                    if(!row.Cell(7).IsEmpty())
                                        Column.ID = Guid.Parse(row.Cell(7).Value.ToString());
                                    else
                                        //si no viene el GUID asignamos uno vacio
                                        Column.ID = Guid.Empty;
                                if(Column.UserID == 0)
                                    Column.UserPrincipalName = row.Cell(1).Value.ToString();
                                Column.DisplayName = row.Cell(2).Value.ToString();
                                Column.JobTitle = row.Cell(3).Value.ToString();
                                Column.Email = getEmail(row.Cell(4).Value.ToString());
                                Column.PhoneNumber = row.Cell(5).Value.ToString(); 
                                
                                Column.IsActive = true;
                                
                                if (Column.UserID != 0)
                                {
                                    context.Update(Column);
                                }
                                else
                                {
                                    context.Add(Column);
                                    await context.SaveChangesAsync();
                                }

                                //agregamos las relaciones del usuario con partmaster
                                if (!row.Cell(8).IsEmpty())
                                {
                                    var partmastersIds = row.Cell(8).Value.ToString().Split(',').Select(p => p.Trim()).ToList();

                                    foreach (var partmasterId in partmastersIds)
                                    {
                                        var partmaster = await context.PartsMaster.FirstOrDefaultAsync(p => p.PartNumber == partmasterId);
                                        if (partmaster != null)
                                        {
                                            partmaster.SupplierStaffID = Column.UserID;
                                        }
                                    }
                                }
                                //agregamos las relaciones del usuario con tipos de usuario
                                if (!row.Cell(6).IsEmpty())
                                {
                                    var typesId = row.Cell(6).Value.ToString().Split(',').Select(p => p.Trim()).ToList();
                                    var principalUserType = typesId.FirstOrDefault(); //para evitar el error de null en el primer elemento
                                    Column.UserType = await context.UserTypes.FirstOrDefaultAsync(p => p.UserTypeID ==int.Parse(principalUserType));

                                    typesId.Remove(principalUserType); //removemos el primer elemento ya que es el principal
                                    //agregamos los tipos de usuarios alternativos
                                    if (typesId.Count > 0)
                                    {
                                        foreach (var typeId in typesId)
                                        {
                                            var newRelationUsersUsersType = new RelationUsersUsersType
                                            {
                                                UserID = Column.UserID,
                                                UserTypeID = int.Parse(typeId)
                                            };
                                            await context.RelationUsersUsersTypes.AddAsync(newRelationUsersUsersType);
                                        }
                                    }
                                    
                                }

                            }
                        }
                    }

                    await context.SaveChangesAsync();


                }
            }
        }

		protected string getEmail(string input)
		{
			string pattern = @"\b[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+\b";

			Match match = Regex.Match(input, pattern);
			if (match.Success)
			{
				return match.Value;
			}
			return string.Empty;
		}

		protected async Task<List<SupplierDto>> GetDataFromSupplierExcel(IFormFile file)
        {
            List<SupplierDto> dtTable = new List<SupplierDto>();
            SupplierDto Columns;


            using (Stream memStream = new MemoryStream())
            {
                await file.OpenReadStream().CopyToAsync(memStream);
                using (XLWorkbook workBook = new XLWorkbook(memStream))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);

                    //Loop through the Worksheet rows.
                    bool firstRow = true;

                    foreach (IXLRow row in workSheet.Rows())
                    {
                        //Use the first row to add columns to DataTable.
                        if (firstRow)
                        {
                            //dtTable.Add(Columns.ToArray());
                            firstRow = false;
                            continue;
                        }
                        else
                        {
                            //Verificamos que no es columna vacia
                            if (!row.IsEmpty())
                            {
                                Columns = new SupplierDto();

                                Columns.SupplierNumber = row.Cell(1).Value.ToString();
                                Columns.SupplierName = row.Cell(2).Value.ToString();
                                Columns.CountryCode = row.Cell(3).Value.ToString();

                                Columns.Contacts = new ContactGroupDto();
                                Columns.Contacts.Description = row.Cell(4).Value.ToString();

                                Columns.Contacts.Contacts = new List<int>(); 

                                for(int i =5; i<10; i++)
                                {
                                    if (!row.Cell(i).IsEmpty())
                                    {
                                        Columns.Contacts.Contacts.Add(context.Users
                                            .Where(p => p.UserPrincipalName == row.Cell(i).Value.ToString())
                                            .Select(p => p.UserID)
                                            .FirstOrDefault());
                                    }
                                }
                                
                                dtTable.Add(Columns);

                            }
                        }
                    }

                    return dtTable;
                }
            }
        }

		protected async Task<List<AreasDto>> GetDataFromAreasExcel(IFormFile file)
        {
            List<AreasDto> dtTable = new List<AreasDto>();
            AreasDto Columns;


            using (Stream memStream = new MemoryStream())
            {
                await file.OpenReadStream().CopyToAsync(memStream);
                using (XLWorkbook workBook = new XLWorkbook(memStream))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);

                    //Loop through the Worksheet rows.
                    bool firstRow = true;

                    foreach (IXLRow row in workSheet.Rows())
                    {
                        //Use the first row to add columns to DataTable.
                        if (firstRow)
                        {
                            //dtTable.Add(Columns.ToArray());
                            firstRow = false;
                            continue;
                        }
                        else
                        {
                            //Verificamos que no es columna vacia
                            if (!row.IsEmpty())
                            {
                                Columns = new AreasDto();

                                Columns.Code = row.Cell(1).Value.ToString();
                                Columns.Description = row.Cell(2).Value.ToString();
                                Columns.IsActive = true;
                                //if (row.Cell(3).Value.ToString() == "Active")
                                //{
                                //    Columns.IsActive = true;
                                //}
                                //else
                                //{
                                //    Columns.IsActive = false;
                                //}

                                dtTable.Add(Columns);

                            }
                        }
                    }

                    return dtTable;
                }
            }
        }

        [HttpPost("UpdatePartialUsersInfo")]
        public async Task<ActionResult<ServiceResponse<UploadResumeDto>>> UpdatePartialUsersInfo(IFormFile file)
        {
            var response = new ServiceResponse<UploadResumeDto>();
            var info = new UploadResumeDto();
            List<string> notFoundParts = new List<string>();
            if (file == null || file.Length == 0)
            {
                response.Data = info;
                response.Success = false;
                response.Message = "File is empty or not provided.";
                return BadRequest(response);
            }
            try
            {
                Models.Users Column;


                using (Stream memStream = new MemoryStream())
                {
                    await file.OpenReadStream().CopyToAsync(memStream);
                    using (XLWorkbook workBook = new XLWorkbook(memStream))
                    {
                      
                        //Read the first Sheet from Excel file.
                        IXLWorksheet workSheet = workBook.Worksheet(1);

                        //Loop through the Worksheet rows.
                        bool firstRow = true;

                        foreach (IXLRow row in workSheet.Rows())
                        {
                            //Use the first row to add columns to DataTable.
                            if (firstRow)
                            {
                                firstRow = false;
                            }
                            else
                            {
                                //Verificamos que no es fila vacia
                                if (!row.IsEmpty())
                                {
                                   // var email = row.Cell(4).Value.ToString().Trim(); 
                                    Column = await context.Users.FirstOrDefaultAsync(p => p.Email == row.Cell(4).Value.ToString().Trim()) ?? new Models.Users();

                                  
                                    //si el usuario no existe lo creamos
                                    if (Column.UserID == 0)
                                    {
                                        info.NewUsersCount++;
                                        //validamos que si viene el GUID asignarlo
                                        if (!row.Cell(7).IsEmpty())
                                            Column.ID = Guid.Parse(row.Cell(7).Value.ToString());
                                        else
                                            //si no viene el GUID asignamos uno vacio
                                            Column.ID = Guid.Empty;
                                        Column.UserPrincipalName = "";
                                        Column.DisplayName = row.Cell(2).Value.ToString();
                                        Column.JobTitle = row.Cell(3).Value.ToString();
                                        Column.Email = row.Cell(4).Value.ToString().Trim();
                                        Column.PhoneNumber = row.Cell(5).Value.ToString();
                                        Column.IsActive = true;

                                        context.Add(Column);
                                        await context.SaveChangesAsync();

                                        //agregamos las relaciones del usuario con partmaster
                                        if (!row.Cell(8).IsEmpty())
                                        {
                                            var partMasterV = new PartMaster();
                                         


                                             partMasterV = await context.PartsMaster.Include(p => p.SupplierInfo).FirstOrDefaultAsync(p => p.PartNumber.Trim() == row.Cell(8).Value.ToString().Trim() || p.AditionalPartNumber.Trim()==row.Cell(8).Value.ToString().Trim());

                                            if(partMasterV==null)
                                            {
                                                var parte = row.Cell(8).Value.ToString().Trim();
                                                // validamos que la parte venga con espacios o no
                                                var parteSplit = Regex.Split(parte.Trim(), @"\s+");


                                                partMasterV = await context.PartsMaster.Include(p => p.SupplierInfo).Where(p => p.PartNumber.Contains(parteSplit[0]) && p.PartNumber.Contains(parteSplit[1])).FirstOrDefaultAsync();
                                                if(partMasterV == null || partMasterV.PartID==0)
                                                {
                                                    partMasterV = await context.PartsMaster.Include(p => p.SupplierInfo).Where(p => p.AditionalPartNumber.Contains(parteSplit[0]) && p.AditionalPartNumber.Contains(parteSplit[1])).FirstOrDefaultAsync();
                                                }
                                            }

                                            if (partMasterV != null || partMasterV.PartID!=0 )
                                            {
                                                if (partMasterV.SupplierInfo != null)
                                                {
                                                    UsersTypeAsignationsPartialInfo(partMasterV, Column,info).Wait();

                                                    //relacionamos la parte con el usuario
                                                    if(partMasterV.SupplierStaffID==0 || partMasterV.SupplierStaffID == null)
                                                    {
                                                        partMasterV.SupplierStaffID = Column.UserID;
                                                        await context.SaveChangesAsync();
                                                        info.PartsBindingCorrectlyCount++;
                                                    }
                                                    
                                                }
                                                else 
                                                { 
                                                    info.SupplierInfoNotFoundCount++;
                                                }

                                            }
                                            else 
                                            { 
                                                info.NotFoundPartsCount++;
                                                notFoundParts.Add(row.Cell(8).Value.ToString());
                                            }

                                        }

                                    }
                                    //de existir el usuario simplemente creamos la relacion con el partmaster
                                    else
                                    {
                                        //validamos que si viene el GUID asignarlo
                                        if (!row.Cell(7).IsEmpty())
                                            Column.ID = Guid.Parse(row.Cell(7).Value.ToString());
                                            await context.SaveChangesAsync();
                                        //agregamos las relaciones del usuario con partmaster
                                        if (!row.Cell(8).IsEmpty())
                                        {
                                          
                                           var partMasterV = new PartMaster();
                                           partMasterV = await context.PartsMaster.Include(p => p.SupplierInfo).FirstOrDefaultAsync(p => p.PartNumber.Trim() == row.Cell(8).Value.ToString().Trim() || p.AditionalPartNumber.Trim() == row.Cell(8).Value.ToString().Trim());

                                            if (partMasterV == null)
                                            {
                                                var parte = row.Cell(8).Value.ToString().Trim();
                                                // validamos que la parte venga con espacios o no
                                                var parteSplit = Regex.Split(parte.Trim(), @"\s+");


                                                partMasterV = await context.PartsMaster.Include(p => p.SupplierInfo).Where(p => p.PartNumber.Contains(parteSplit[0]) && p.PartNumber.Contains(parteSplit[1])).FirstOrDefaultAsync();
                                                if (partMasterV == null || partMasterV.PartID == 0)
                                                {
                                                    partMasterV = await context.PartsMaster.Include(p => p.SupplierInfo).Where(p => p.AditionalPartNumber.Contains(parteSplit[0]) && p.AditionalPartNumber.Contains(parteSplit[1])).FirstOrDefaultAsync();
                                                }
                                            }

                                            if (partMasterV != null)
                                            {
                                                if(partMasterV.SupplierInfo != null)
                                                {
                                                   UsersTypeAsignationsPartialInfo(partMasterV, Column,info).Wait();
                                                    //relacionamos la parte con el usuario
                                                    if (partMasterV.SupplierStaffID == 0 || partMasterV.SupplierStaffID == null)
                                                    {
                                                        partMasterV.SupplierStaffID = Column.UserID;
                                                        await context.SaveChangesAsync();
                                                        info.PartsBindingCorrectlyCount++;
                                                    }
                                                }
                                                else
                                                {
                                                    info.SupplierInfoNotFoundCount++;
                                                }


                                            }
                                            else
                                            {
                                                info.NotFoundPartsCount++;
                                                notFoundParts.Add(row.Cell(8).Value.ToString());
                                            }

                                        }
                                    }

                                   

                                }
                            }
                        }

                        


                    }
                }
                //si hay partes que no se encontraron las agregamos al response
                if (notFoundParts.Count > 0)
                {
                    info.NotFoundParts = notFoundParts;
                }
                response.Data = info;
                response.Success = true;
                response.Message = "Users updated successfully";

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = $"Error updating users: {ex.Message + ex.InnerException}";
                response.Success = false;
                return Ok(response);
            }
        }
        protected async Task<bool> UsersTypeAsignationsPartialInfo(PartMaster partMasterV, Models.Users Column,UploadResumeDto info)
        {
            //buscamos si existe un usertype ligado al supplier de la parte de no existir lo agregamos
            var usertype = await context.UserTypes.FirstOrDefaultAsync(p => p.Position == 4 && p.RelationID == partMasterV.SupplierInfo.SupplierID);

            //si el usertype existe checamos si el usuario ya tiene ese usertype asignado tanto en su principal como en sus alternativos
            if (usertype != null)
            {
                if (Column.UserTypeID == 0 || Column.UserTypeID == null)
                {
                    Column.UserType = usertype;
                    context.Update(Column);
                    await context.SaveChangesAsync();
                }
                else
                {
                    var relation = await context.RelationUsersUsersTypes.FirstOrDefaultAsync(p => p.UserID == Column.UserID && p.UserTypeID == usertype.UserTypeID);
                    if (relation == null && Column.UserTypeID!=usertype.UserTypeID)
                    {
                        var newRelationUsersUsersType = new RelationUsersUsersType
                        {
                            UserID = Column.UserID,
                            UserTypeID = usertype.UserTypeID
                        };
                        await context.RelationUsersUsersTypes.AddAsync(newRelationUsersUsersType);
                        await context.SaveChangesAsync();
                    }
                }

            }
            else //en caso de que no exista el usertype hay que crearlo
            {
                //creamos los permisos para el usertype
                var pirPermits = new Permits
                {
                    View = true,
                    Create = false,
                    Update = false,
                    Deactivate = false,
                    Delete = false,
                };

                var ochoDPermits = new Permits
                {
                    View = true,
                    Create = true,
                    Update = true,
                    Deactivate = false,
                    Delete = false,
                };
                await context.Permits.AddAsync(pirPermits);
                await context.Permits.AddAsync(ochoDPermits);
                await context.SaveChangesAsync();


                var newUserType = new UserType
                {
                    Position = 4,
                    Description = $"{partMasterV.SupplierInfo.SupplierName} Staff",
                    RelationID = partMasterV.SupplierInfo.SupplierID,
                    WhenCanPirsBeSeen = 3,
                    isPermited = true,
                    IsActive = true,
                    PirPermits = pirPermits,
                    _8DPermits = ochoDPermits,
                    PirExtras = new PirExtraPermits
                    {
                        CanSendToStaff = false,
                        CanAnalyzeStaff = false,
                        CanUpdateTally = false,
                        CanAnalyzeSupplier = true,
                        CanUploadPartDocumentation = false,
                        CanMarkAsSendParts = false,
                        CanMarkAsPirComplete = false,
                        CanMarkAsEscalation = false,
                        CanAnalyze8DFiles = false,
                        CanReviewDocumentation = false,
                        CanChangeStaff = false,
                        CanReviewStaffRejection = false
                    }
                };

                await context.UserTypes.AddAsync(newUserType);
                await context.SaveChangesAsync();

                //en caso de que el usuario aun no tenga un usertype principal asignado lo asignamos
                if (Column.UserTypeID == 0 || Column.UserTypeID == null)
                {
                    Column.UserType = newUserType;
                    context.Update(Column);
                    await context.SaveChangesAsync();
                }
                else
                {
                    //si ya tiene un usertype asignado simplemente agregamos la relacion
                    var newRelationUsersUsersType = new RelationUsersUsersType
                    {
                        UserID = Column.UserID,
                        UserTypeID = newUserType.UserTypeID
                    };
                    await context.RelationUsersUsersTypes.AddAsync(newRelationUsersUsersType);
                    await context.SaveChangesAsync();
                }
                info.NewUsersTypeCount++;
            }



            return true;
        }

        [HttpDelete("DeleteTempVideos")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<ServiceResponse<bool>> DeleteTemporalVideos()
        {
            var response = new ServiceResponse<bool>();
            try
            {
                var tempPath = "D:\\DigitalPIR_Files_Temp";
                if (Directory.Exists(tempPath))
                {
                    var files = Directory.GetFiles(tempPath);
                    foreach (var file in files)
                    {
                        System.IO.File.Delete(file);
                    }
                }
                response.Data = true;
                response.Success = true;
                response.Message = "Temporary files deleted successfully.";
                return Ok(response);

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + ex.InnerException;
                return StatusCode(500, response);

            }
        }
    }
   

  
    public class DbbContentDto
    {
        public int ID { get; set; }
        public string Text { get; set; }
    }

    public class PostDataDto
    {
        public IFormFile Files { get; set; }
        public int CompanyId { get; set; }
    }

    public class Post8D
    {
        public IFormFile Files { get; set; }
        public int? pirId { get; set; }
        public bool ChangeState { get; set; } = true;
    }

    public class excellFormat
    {
        public int PartNumber_Col { get; set; }
        public int MotherCopmanyPartNumber_Col { get; set; }
        public int Staff_Col { get; set; }
        public int MotherCompanyStaff_Col { get; set; }
        public int Model_Col { get; set; }
        public int ItemDescription_Col { get; set; }
        public int SupplierNumber_Col { get; set; }
        public int SupplierName_Col { get; set; }
        public int SupplierCountryCode_Col { get; set; }
        public int Plant_Col { get; set; }
        public int Shop_Col { get; set; }
        public int SupplierStaff_Col { get; set; }
    }
}
