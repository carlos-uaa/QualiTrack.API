using AutoMapper;
using ClosedXML.Excel;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Drawing;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using static DigitalPIR.Server.Controllers.PIRsController;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        private readonly IWebHostEnvironment _env;

        private excellFormat format_cols = new excellFormat();
        private Models.Company company;

        public FilesController(DatabaseContext context, IMapper mapper, IWebHostEnvironment env)
        {
            this.context = context;
            this.mapper = mapper;
            _env = env;
        }

        [HttpPost]
        public async Task<ActionResult<string[]>> UploadFiles([FromForm]PostDataDto request)
        {
            company = await context.Companies.Include(e=>e.Flags).FirstOrDefaultAsync(p=>p.CompanyID==request.CompanyId);
            string[] uploadedFiles = new string[request.Files.Count];
            List<PartsDto> dtTable;

            foreach (var file in request.Files) 
            {
                dtTable = await GetDataTableFromExcel(file);

                foreach(var row in dtTable)
                {
                    PartMaster _part = new PartMaster();
                    _part = mapper.Map<PartMaster>(row);

                    _part.Company = company;
                    _part.CompasStaff = context.Users.FirstOrDefault(u => u.UserID == row.StaffUserID);
                    if (row.MotherCompanyStaffUserID != null && company.Flags.UsesMotherCompanyStaff)
                    {
                        _part.MotherCompanyStaff = context.Users.FirstOrDefault(u => u.UserID == row.MotherCompanyStaffUserID);
                    }
                    _part.Model = context.VehicleModels.FirstOrDefault(m => m.ModelID == row.ModelID);
                    if (row.PlantID != null)
                    {
                        _part.Plant = context.Plants.FirstOrDefault(p => p.PlantID == row.PlantID);
                    }
                    _part.SupplierInfo = context.Suppliers.FirstOrDefault(s => s.SupplierID == row.SupplierInfoID);

                    context.Add(_part);
                    
                }
                await context.SaveChangesAsync();
            }

            return Ok(uploadedFiles); 
        }

        [HttpPost("UploadEvidences")]
        public async Task<ActionResult<FileUpload>> UploadEvidences(int pirId, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            trustedFileNameForStorage = Path.GetRandomFileName();
            var path = Path.Combine(_env.ContentRootPath, "uploads\\attachents", trustedFileNameForStorage);

            await using FileStream fs = new(path, FileMode.Create);
            await file.CopyToAsync(fs);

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
            if(pir != null)
            {
                if(pir.Attachments != null)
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

        [HttpPost("UploadDocumentation")]
        public async Task<ActionResult<FileUpload>> UploadDocumentation(int pirId, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            trustedFileNameForStorage = Path.GetRandomFileName();
            var path = Path.Combine(_env.ContentRootPath, "uploads\\documentation", trustedFileNameForStorage);

            await using FileStream fs = new(path, FileMode.Create);
            await file.CopyToAsync(fs);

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

            PIR pir = await context.PIR.Where(p => p.PIRID == pirId).FirstOrDefaultAsync();
            if (pir != null)
            {
                if (pir.Documentation != null)
                {
                    pir.Documentation.Add(uploadResult);
                }
                else
                {
                    pir.Documentation = new List<FileUpload>();
                    pir.Documentation.Add(uploadResult);
                }
            }
            await context.SaveChangesAsync();

            return Ok(uploadResult);

        }


        [HttpPost("supplier")]
        public async Task<ActionResult> UploadedSupplier(IFormFile file)
        {
            List<SupplierDto> dtTable;
            if(file != null)
            {
                dtTable = await GetDataFromSupplierExcel(file);

                foreach (var row in dtTable)
                {
                    Supplier supplier = new Supplier();
                    supplier = mapper.Map<Supplier>(row);

                    supplier.Contacts = new ContactGroup();
                    supplier.Contacts.Description = row.Contacts.Description;

                    supplier.Contacts.Contacts = new List<Users>();
                    foreach(var user in row.Contacts.Contacts)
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

        [HttpPost("Upload8D")]
        public async Task<ActionResult<_8D>> Upload8Ds([FromForm] Post8D _8d)
        {
            var pir = await context.PIR
                .Select(s => new PIR
                    {
                        PIRID = s.PIRID,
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
            var path = Path.Combine(_env.ContentRootPath, $"uploads\\8Dattachments\\{_8d.pirId}");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var finalpath = Path.Combine(path, trustedFileNameForStorage);

            await using FileStream fs = new(finalpath, FileMode.Create);
            await _8d.Files.CopyToAsync(fs);

            uploadResult.FileName = unstrustedFileName;
            uploadResult.StorageFileName = trustedFileNameForStorage;
            uploadResult.ContentType = _8d.Files.ContentType;
            uploadResult.UploadDate = DateTime.Now;

            /*Delete the file and replace the old one   (Unused in current vertion)*/
            //if (pir.Plan.File == null)
            //{
            //    pir.Plan.File = uploadResult;
            //}
            //else
            //{
            //    var FFpath = Path.Combine(path, pir.Plan.File.StorageFileName);

            //    pir.Plan.File.FileName = uploadResult.FileName;
            //    pir.Plan.File.StorageFileName = uploadResult.StorageFileName;
            //    pir.Plan.File.ContentType = uploadResult.ContentType;
            //    pir.Plan.File.UploadDate = uploadResult.UploadDate;

                

            //    if (Directory.Exists(path))
            //    {
                    
            //        if (System.IO.File.Exists(FFpath))
            //        {
            //            System.IO.File.Delete(FFpath);
            //        }
            //        if (Directory.GetFiles(path).Length == 0)
            //            Directory.Delete(path);
            //    }
            //}

            if (_8d.ChangeState)
            {
                switch (pir.Plan.status)
                {
                    case 0:
                        pir.Plan.InitialFile = uploadResult;
                        pir.Plan.status = 1;
                        break;
                    case 1:
                        pir.Plan.FinalFile = uploadResult;
                        pir.Plan.status = 2;
                        break;
                }
            }
            else
            {
                string FFpath = string.Empty;
                switch (pir.Plan.status-1)
                {
                    case 0:
                        FFpath = Path.Combine(path, pir.Plan.InitialFile.StorageFileName);

                        pir.Plan.InitialFile.FileName = uploadResult.FileName;
                        pir.Plan.InitialFile.StorageFileName = uploadResult.StorageFileName;
                        pir.Plan.InitialFile.ContentType = uploadResult.ContentType;
                        pir.Plan.InitialFile.UploadDate = uploadResult.UploadDate;
                        break;
                    case 1:
                        FFpath = Path.Combine(path, pir.Plan.FinalFile.StorageFileName);

                        pir.Plan.FinalFile.FileName = uploadResult.FileName;
                        pir.Plan.FinalFile.StorageFileName = uploadResult.StorageFileName;
                        pir.Plan.FinalFile.ContentType = uploadResult.ContentType;
                        pir.Plan.FinalFile.UploadDate = uploadResult.UploadDate;
                        break;
                }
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

            context.PIR.Entry(pir).Reference(x=>x.Plan).IsModified = true;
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
        public async Task<IActionResult> DownloadEvidence(int fileid, int? type, int? id)
        {
            FileUpload FileInfo = await context.FileUpload.Where(f => f.FileUploadId == fileid).FirstOrDefaultAsync();

            if (FileInfo is not null)
            {
                var dir = "attachents";
                if(type != null)
                {
                    if(id != null)
                    {
                        dir = $"8Dattachments\\{id}";
                    }
                }
                var path = Path.Combine(_env.ContentRootPath, $"uploads\\{dir}", FileInfo.StorageFileName);

                var memory = new MemoryStream();
                using (var stream = new FileStream(path, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;
                return File(memory, FileInfo.ContentType, Path.GetFileName(path));


            }
            return NotFound("Error File download");
        }

        [EnableCors]
        [HttpGet("Documentation/{fileid}")]
        public async Task<IActionResult> DownloadDocumentation(int fileid, int? type, int? id)
        {
            FileUpload FileInfo = await context.FileUpload.Where(f => f.FileUploadId == fileid).FirstOrDefaultAsync();

            if (FileInfo is not null)
            {
                var dir = "documentation";              
                var path = Path.Combine(_env.ContentRootPath, $"uploads\\{dir}", FileInfo.StorageFileName);

                var memory = new MemoryStream();
                using (var stream = new FileStream(path, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;
                return File(memory, FileInfo.ContentType, Path.GetFileName(path));


            }
            return NotFound("Error File download");
        }

        protected async Task<List<PartsDto>> GetDataTableFromExcel(IFormFile file)
        {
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

                    foreach (IXLRow row in workSheet.Rows())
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
                                    case "Supplier Number":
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

                                Columns.PartNumber = row.Cell(format_cols.PartNumber_Col).Value.ToString();
                                //Columns.MotherCompanyStaffUserID = context.Users.Where(e => e.UserPrincipalName == row.Cell(format_cols.MotherCompanyStaff_Col).ToString()).Select(p => p.UserID).FirstOrDefault();
                                Columns.StaffUserID = context.Users.Where(e => e.UserPrincipalName == row.Cell(format_cols.Staff_Col).Value.ToString()).Select(p => p.UserID).FirstOrDefault();
                                Columns.PartDescription = row.Cell(format_cols.ItemDescription_Col).Value.ToString();

                                if(company.Flags.UsesMotherCompanyStaff)
                                    Columns.MotherCompanyStaffUserID = context.Users.FirstOrDefault(p => p.UserPrincipalName == row.Cell(format_cols.MotherCompanyStaff_Col).Value.ToString()).UserID;
                                if (company.Flags.UsesAditionalPartNumber)
                                    Columns.AditionalPartNumber = row.Cell(format_cols.MotherCopmanyPartNumber_Col).Value.ToString();
                                if (company.Flags.UsesShop)
                                    Columns.Shop = row.Cell(format_cols.Shop_Col).Value.ToString();

                                VehicleModel model = await context.VehicleModels.FirstOrDefaultAsync(e => e.Code == row.Cell(format_cols.Model_Col).Value.ToString());
                                if(model == null)
                                {
                                    model = new VehicleModel {
                                        Code = row.Cell(format_cols.Model_Col).Value.ToString(),
                                        Company = company,
                                        Description = "New Model Description Pending",
                                        IsActive = true
                                    };

                                    context.Add(model);
                                    await context.SaveChangesAsync();
                                    Columns.ModelID = model.ModelID;
                                }
                                else
                                {
                                    Columns.ModelID = model.ModelID;
                                }

                                Plants plant = await context.Plants.FirstOrDefaultAsync(p=>p.Code == row.Cell(format_cols.Plant_Col).Value.ToString());
                                if (plant == null)
                                {
                                    plant = new Plants
                                    {
                                        Code = row.Cell(format_cols.Model_Col).Value.ToString(),
                                        Description = "New Plant Description Pending",
                                        IsActive = true
                                    };

                                    context.Add(plant);
                                    await context.SaveChangesAsync();
                                    Columns.PlantID = plant.PlantID;
                                }
                                else
                                {
                                    Columns.PlantID = plant.PlantID;
                                }

                                Supplier supplier = await context.Suppliers.FirstOrDefaultAsync(p => p.SupplierNumber == row.Cell(format_cols.SupplierNumber_Col).Value.ToString());
                                if (supplier == null)
                                {
                                    supplier = new Supplier
                                    {
                                        SupplierNumber = row.Cell(format_cols.SupplierNumber_Col).Value.ToString(),
                                        CountryCode = row.Cell(format_cols.SupplierCountryCode_Col).Value.ToString(),
                                        SupplierName = row.Cell(format_cols.SupplierName_Col).Value.ToString()
                                    };

                                    context.Add(supplier);
                                    await context.SaveChangesAsync();
                                    Columns.SupplierInfoID = supplier.SupplierID;
                                }
                                else
                                {
                                    Columns.SupplierInfoID = supplier.SupplierID;
                                }
                                dtTable.Add(Columns);
                                
                            }
                        }
                    }
                }
            }
            return dtTable;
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
    }

    public class PostDataDto
    {
        public List<IFormFile> Files { get; set; }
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
    }
}
