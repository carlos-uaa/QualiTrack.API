
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.DTOs;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using QRCoder;
using System.Drawing.Imaging;
using System.Drawing;
using Azure.Core;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Users = DigitalPIR.Server.Models.Users;
using NuGet.Protocol.Events;
using System.Net.Http.Headers;
using MimeKit;
using System.Net;
using Azure;
using System.Linq.Expressions;
using Org.BouncyCastle.Utilities;
using DigitalPIR.Server.Services.Extensions;
using NuGet.Packaging;
using Org.BouncyCastle.Ocsp;
using System.Text;
using PuppeteerSharp;
using Microsoft.Extensions.Options;
using DigitalPIR.Server.Configurations;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using static System.Net.WebRequestMethods;
using DocumentFormat.OpenXml.InkML;
using Humanizer;
using DigitalPIR.Server.Services.BackgroundServices;
using System.Net.Http;
using System.Text.Json;
using DigitalPIR.Server.DTOs.PIRs;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PIRsController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IMapper mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly AppSettings _appSettings;
        private readonly HttpClient http;
        private readonly HttpClient _externalFilesClient;
        private readonly WebSocketTriggerService _webSocketTriggerService;

        public PIRsController(DatabaseContext context, IMapper mapper, IWebHostEnvironment environment, IOptions<AppSettings> appSettings, IHttpClientFactory httpClientFactory, WebSocketTriggerService webSocketTriggerService)
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            _context = context;
            this.mapper = mapper;
            _environment = environment;
            _appSettings = appSettings.Value;
            http = httpClientFactory.CreateClient("COMPASAPI");
            _webSocketTriggerService = webSocketTriggerService;
            _externalFilesClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://10.91.49.59:10204/"),
                //BaseAddress = new Uri("https://localhost:7226/"),
            };
        }

        // GET: PIRs

        [HttpGet("CreatePDF")]
        public async Task<byte[]> CreatePDF(string htmlContent)
        {

            try
            {
                byte[] pdfBytes;
                var pdfOptions = new PdfOptions
                {
                    Format = PuppeteerSharp.Media.PaperFormat.A4,
                    PrintBackground = true
                };

                using (var browser = await Puppeteer.LaunchAsync(new LaunchOptions
                {
                    Headless = true,
                    //Prod
                    ExecutablePath = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                    
                    //Dev
                    //ExecutablePath = @".\cache\Chrome\Win64-121.0.6167.85\chrome-win64\chrome.exe",

                    Args = new[]
                    {
                        "--disable-gpu",
                        "--no-sandbox",
                        "--disable-dev-shm-usage",
                        "--disable-setuid-sandbox",
                        "--disable-extensions",
                        "--disable-software-rasterizer",
                        "--no-first-run",
                        "--no-zygote"
                    }
                }))
                {
                    using (var page = await browser.NewPageAsync())
                    {
                        await page.SetContentAsync(htmlContent);
                        pdfBytes = await page.PdfDataAsync(pdfOptions);
                        await page.CloseAsync();
                    }
                }

                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} {(ex.InnerException != null ? ex.InnerException.Message : "")}");
            }
        }

        [HttpGet("PDFGeneratorInfiniti/{idPIR}")]

        public async Task<ActionResult> GeneteratePDF(int idPIR)
        {
            try
            {
                PIR pir = await _context.PIR.Where(p => p.PIRID == idPIR).Include(p => p.Parts).ThenInclude(p => p.PartInfo).Include(p => p.Company).Include(p => p.MadeBy).ThenInclude(u => u.UserType).Include(p => p.Staff).ThenInclude(u => u.UserType)
                    .Include(p => p.Supplier).Include(p => p.Model).Include(p => p.TotalTally).FirstOrDefaultAsync();

                var imgsPir = await _context.ResourceUris.Where(p => p.PIRID == idPIR && p.type != "vdo").ToListAsync();

                if (pir == null )
                {
                    return NotFound($"Not found PIR GenerateInfinity with id {idPIR}");
                }

                RevisionDates revisionDate = await _context.RevisionDates.Where(r => r.CompanyID == pir.Company.CompanyID).OrderByDescending(r => r.RevisionDateID).LastOrDefaultAsync();

                if (revisionDate == null)
                    return BadRequest("No Revision Date for this Company");

                ResourceUri logoimg = await _context.ResourceUris.FirstOrDefaultAsync(R => R.Uri.Contains("Imgs"));
                string logoImageb64 = "";
                string logoFormat = "";
                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    var response = await GetImageFromExternal(logoimg.Uri);
                    logoimg.Uri = $"data:{response.contentType};base64,{response.base64Data}";
                    logoFormat = response.contentType;
                    logoImageb64 = response.base64Data;
                }
                else
                {
                    logoimg.Uri = logoimg.Uri.Replace("\\", "/");

                    using (Image image = Image.FromFile(logoimg.Uri))
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            image.Save(memoryStream, image.RawFormat);
                            byte[] imageBytes = memoryStream.ToArray();
                            string base64String = Convert.ToBase64String(imageBytes);
                            logoImageb64 = base64String;
                        }
                        logoFormat = image.RawFormat.ToString().ToLower();
                    }
                }

                // PdfPage page = data.AddPage();
                string htmlContent = "<!DOCTYPE html>";
                htmlContent += "<html lang='en'>";
                htmlContent += "  <head>";
                htmlContent += "    <meta charset='UTF-8' />";
                htmlContent += "    <meta name='viewport' content='width=device-width, initial-scale=1.0' />";
                htmlContent += "    <title>Document</title>";
                htmlContent += "  </head>";
                htmlContent += "";
                htmlContent += "  <style>";
                htmlContent += "    * {";
                htmlContent += "      margin: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    body {";
                htmlContent += "      margin-top: 50px;";
                htmlContent += "      margin-left: 20px;";
                htmlContent += "      font-family: Calibri, sans-serif;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      display: flex;";
                htmlContent += "      position: relative;";
                htmlContent += "      max-width: 750px;";
                htmlContent += "      max-height: 1047px;";
                htmlContent += "      width: 750px;";
                htmlContent += "      height: 1047px;";
                htmlContent += "      font-size: 12px;";
                htmlContent += "      border: 2px solid black;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    h1 {";
                htmlContent += "      font-size: 18px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    h2 {";
                htmlContent += "      font-size: 11px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report {";
                htmlContent += "      background: transparent;";
                htmlContent += "      width: 100%;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__header {";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      align-items: center;";
                htmlContent += "      position: relative;";
                htmlContent += "      border-bottom: 2px solid black;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__logo {";
                htmlContent += "      position: absolute;";
                htmlContent += "      left: 0px;";
                htmlContent += "      top: 6px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__logo img {";
                htmlContent += "      width: 180px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__title {";
                htmlContent += "      margin: 23px 0;";
                htmlContent += "      font-weight: 800;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* Table body */";
                htmlContent += "    .report__table-body {";
                htmlContent += "      display: grid;";
                htmlContent += "      grid-template-columns: 12% 12% 12% 16% 14% 14% 10% 10%;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row {";
                htmlContent += "      border-bottom: 1px solid black;";
                htmlContent += "      border-right: 1px solid black;";
                htmlContent += "      display: grid;";
                htmlContent += "      width: 100%;";
                htmlContent += "      text-align: center;";
                htmlContent += "      white-space: nowrap;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row-title {";
                htmlContent += "      display: flex;";
                htmlContent += "      align-items: center;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      padding: 3px 2px;";
                htmlContent += "      border-bottom: 1px solid black;";
                htmlContent += "      height: 15px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__subtitle {";
                htmlContent += "      font-weight: 600;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__separator {";
                htmlContent += "      background: #1f4e78;";
                htmlContent += "      height: 20px;";
                htmlContent += "      grid-column: span 8;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__separator.report__separator--black {";
                htmlContent += "      background: #000000;";
                htmlContent += "      height: 5px;";
                htmlContent += "      grid-column: span 8;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__separator.report__separator--text {";
                htmlContent += "      height: 22px;";
                htmlContent += "      text-align: center;";
                htmlContent += "      font-weight: 600;";
                htmlContent += "      color: #ffffff;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--control-number {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--date {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--compas {";
                htmlContent += "      grid-column: span 4;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--proveedor {";
                htmlContent += "      grid-column: span 4;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--name {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--inspeccion-time {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--part-name {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--total {";
                htmlContent += "      grid-column: span 4;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--number-part .report__row-title {";
                htmlContent += "      font-size: 12px;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--name-part .report__row-title {";
                htmlContent += "      font-size: 12px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--total .report__row-title {";
                htmlContent += "      height: 12px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--count {";
                htmlContent += "      grid-row: span 2;";
                htmlContent += "      display: flex;";
                htmlContent += "      align-items: center;";
                htmlContent += "      justify-content: center;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--description-defect {";
                htmlContent += "      grid-column: span 6;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      align-items: center;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--area-detected {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__information {";
                htmlContent += "        font-size: 9px !important;";
                htmlContent += "        overflow: hidden;";
                htmlContent += "        text-overflow: ellipsis;";
                htmlContent += "        white-space: nowrap;";
                htmlContent += "        padding: 3px 0px;";
                htmlContent += "    }";
                htmlContent += "  </style>";
                htmlContent += "  <body>";
                htmlContent += "    <section class='report'>";
                htmlContent += "      <div class='report__header'>";
                htmlContent += "        <div class='report__logo'>";
                htmlContent += $"          <img src='data:image/{logoFormat};base64,{logoImageb64}' alt='Company Logo'/>";
                htmlContent += "        </div>";
                htmlContent += "        <h1 class='report__title'>PARTS QUALITY DEFECT REPORT</h1>";
                htmlContent += "        <table border='2' style='position: absolute; right: -0.1rem; width: 28%; border-collapse: collapse;'>";
                htmlContent += "          <tr>";
                htmlContent += $"            <th colspan='2' style='font-size: 1.2em; text-align: center;'>Rev {revisionDate.RevisionNumber}</th>";
                htmlContent += "          </tr>";
                htmlContent += "          <tr>";
                htmlContent += "            <td style='width: 50%; padding: 4.7px 0px; text-align: center; border-bottom: 2px #000000;'>";
                htmlContent += "              <div style='border-bottom: 1px solid #000; padding-bottom: 4px; margin-bottom: 4px;'>";
                htmlContent += "                <h4><b>Última Revisión:</b></h4>";
                htmlContent += "              </div>";
                htmlContent += "              <h4><b>Proxima Revisión:</b></h4>";
                htmlContent += "            </td>";
                htmlContent += "            <td style='width: 50%; padding: 3.2px 0px; text-align: center; border-bottom: 2px #000000;'>";
                htmlContent += "              <div style='border-bottom: 1px solid #000; padding-bottom: 4px; margin-bottom: 4px;'>";
                htmlContent += $"                <h5 class='report__information'>{revisionDate.LastRevision.ToString("MMMM yyyy")}</h5>";
                htmlContent += "              </div>";
                htmlContent += $"              <h5 class='report__information'>{revisionDate.NextRevision.ToString("MMMM yyyy")}</h5>";
                htmlContent += "            </td>";
                htmlContent += "          </tr>";
                htmlContent += "        </table>";
                htmlContent += "      </div>";
                htmlContent += "      <div class='report__table-body'>";
                htmlContent += "        <div class='report__row report__row--control-number'>";
                htmlContent += "          <h2 class='report__row-title'>CONTROL NUMBER</h2>";
                htmlContent += $"          <div class='report__information'>{pir.ControlNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--model'>";
                htmlContent += "          <h2 class='report__row-title'>MODEL</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Model?.Code}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--status-pir'>";
                htmlContent += "          <div class='report__arrow'></div>";
                htmlContent += "          <div class='report__row-title' style='padding: 12px 0px;'>";
                htmlContent += $"            <input type='checkbox' name='status' id='status-new' {(pir.Status == 0 ? "checked" : "")}/>&nbsp;<b>NUEVO</b>";
                htmlContent += "          </div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--continue'>";
                htmlContent += "          <h2 class='report__row-title'>";
                htmlContent += $"            <input type='checkbox' name='continue' id='continue-checkbox' {(pir.Status == 1 ? "checked" : "")}/>";
                htmlContent += "            CONTINUACION";
                htmlContent += "          </h2>";
                                        if(pir.Status == 1)
                                        {
                htmlContent += $"            <div class='report__information'>{pir.PreviousPIR}</div>";
                                        }
                                        else
                                        {
                htmlContent += "            <div class='report__information'></div>";
                                        }
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--recurrent'>";
                htmlContent += "          <h2 class='report__row-title'>";
                htmlContent += $"            <input type='checkbox' name='recurrent' id='recurrent-checkbox' {(pir.Status == 2 ? "checked" : "")}/>";
                htmlContent += "            RECURRENT";
                htmlContent += "          </h2>";
                                        if (pir.Status == 2)
                                        {
                htmlContent += $"            <div class='report__information'>{pir.PreviousPIR}</div>";
                                        }
                                        else
                                        {
                htmlContent += "            <div class='report__information'></div>";
                                        }
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--date'>";
                htmlContent += "          <h2 class='report__row-title'>FECHA</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Date.ToString("dd/MM/yyyy")}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- COMPAS PROVEEDOR -->";
                htmlContent += "        <div class='report__row report__row--compas'>";
                htmlContent += "          <h2 class='report__row-title'>COMPAS</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--proveedor'>";
                htmlContent += "          <h2 class='report__row-title'>PROVEEDOR</h2>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- ELABORATED, BOOTH, GROUP, STAFF -->";
                htmlContent += "        <div class='report__row report__row--elaborated'>";
                htmlContent += "          <h2 class='report__row-title'>ELABORO</h2>";
                htmlContent += $"          <div class='report__information'>{pir.MadeBy?.DisplayName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--booth'>";
                htmlContent += "          <h2 class='report__row-title'>PUESTO</h2>";
                htmlContent += $"          <div class='report__information'>{pir.MadeBy?.JobTitle}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--group'>";
                htmlContent += "          <h2 class='report__row-title'>GRUPO</h2>";
                htmlContent += "          <div class='report__information'>1</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--staff'>";
                htmlContent += "          <h2 class='report__row-title'>STAFF</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Staff?.DisplayName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--name'>";
                htmlContent += "          <h2 class='report__row-title'>NOMBRE</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Supplier?.SupplierName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--code'>";
                htmlContent += "          <h2 class='report__row-title'>CODIGO</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Supplier?.SupplierNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--origin'>";
                htmlContent += "          <h2 class='report__row-title'>ORIGEN</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Supplier?.CountryCode}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR -->";
                htmlContent += "        <div class='report__separator'></div>";
                htmlContent += "";
                htmlContent += "        <!-- PARTS NUMBER, PART NAME, PDSN/RAN, VIN/TRIM -->";
                htmlContent += "        <div class='report__row report__row--number-part'>";
                htmlContent += "          <h2 class='report__row-title'>Numero de parte</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--part-name report__row--name-part'>";
                htmlContent += "          <h2 class='report__row-title'>Nombre de parte</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--pdsn'>";
                htmlContent += "          <h2 class='report__row-title'>PDSN/RAN/VIN/TRIM</h2>";
                htmlContent += "        </div>";
                //htmlContent += "        <div class='report__row report__row--vin'>";
                //htmlContent += "          <h2 class='report__row-title'>VIN/TRIM</h2>";
                //htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--inspection'>";
                htmlContent += "          <h2 class='report__row-title'>Inspeccionadas</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--lowered'>";
                htmlContent += "          <h2 class='report__row-title'>Retrabajadas</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--rejected'>";
                htmlContent += "          <h2 class='report__row-title'>Rechazadas</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--accepted'>";
                htmlContent += "          <h2 class='report__row-title'>Aceptadas</h2>";
                htmlContent += "        </div>";
                htmlContent += "";
                                        foreach(var part in pir.Parts)
                                        {
                htmlContent += "            <!-- EMPTY DATA -->";
                htmlContent += "            <div class='report__row'>";
                htmlContent += $"              <div class='report__information'>{part.PartInfo.PartNumber}</div>";
                htmlContent += "            </div>";
                htmlContent += "            <div class='report__row report__row--part-name'>";
                htmlContent += $"              <div class='report__information'>{part.PartInfo.PartDescription}</div>";
                htmlContent += "            </div>";
                htmlContent += "            <div class='report__row'>";
                htmlContent += $"              <div class='report__information'>{part.PDSN_RAN_VIN_TRIM}</div>";
                htmlContent += "            </div>";
                //htmlContent += "            <div class='report__row'>";
                //htmlContent += $"              <div class='report__information'>{part.VIN_TRIM}</div>";
                //htmlContent += "            </div>";
                htmlContent += "            <div class='report__row'>";
                htmlContent += $"              <div class='report__information'>{part.Tally.Inspected}</div>";
                htmlContent += "            </div>";
                htmlContent += "            <div class='report__row'>";
                htmlContent += $"              <div class='report__information'>{part.Tally.Reworked_Scraped}</div>";
                htmlContent += "            </div>";
                htmlContent += "            <div class='report__row'>";
                htmlContent += $"              <div class='report__information'>{part.Tally.Rejected}</div>";
                htmlContent += "            </div>";
                htmlContent += "            <div class='report__row'>";
                htmlContent += $"              <div class='report__information'>{part.Tally.Accepted}</div>";
                htmlContent += "            </div>";
                                        }
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR BLACK -->";
                htmlContent += "        <div class='report__separator report__separator--black'></div>";
                htmlContent += "";
                htmlContent += "        <!-- FOOTER -->";
                htmlContent += "        <div class='report__row report__row--inspeccion-time'>";
                htmlContent += "          <div class='report__subtitle'>Tiempo de inspeccion</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row'>";
                htmlContent += $"          <div class='report__information'>{pir.InspectionTime}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--minute'>";
                htmlContent += "          <div class='report__subtitle'>Minutos</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--total'>";
                htmlContent += "          <h2 class='report__row-title'>TOTAL</h2>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- X -->";
                htmlContent += "        <div class='report__row report__row--inspeccion-time'>";
                htmlContent += "          <div class='report__subtitle'>Tiempo de re-trabajo</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row'>";
                htmlContent += $"          <div class='report__information'>{pir.ReworkTime}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--minute'>";
                htmlContent += "          <div class='report__subtitle'>Minutos</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row report__row--count'>";
                htmlContent += $"          <div class='report__subtitle'>{pir.TotalTally?.Inspected}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--count'>";
                htmlContent += $"          <div class='report__subtitle'>{pir.TotalTally?.Reworked_Scraped}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--count'>";
                htmlContent += $"          <div class='report__subtitle'>{pir.TotalTally?.Rejected}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--count'>";
                htmlContent += $"          <div class='report__subtitle'>{pir.TotalTally?.Accepted}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- X -->";
                htmlContent += "        <div class='report__row report__row--inspeccion-time'>";
                htmlContent += "          <div class='report__subtitle'>Paro de linea</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row'>";
                htmlContent += $"          <div class='report__information'>{pir.ProductionShutdown}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--minute'>";
                htmlContent += "          <div class='report__subtitle'>Minutos</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR DESCRIPTION -->";
                htmlContent += "        <div class='report__separator report__separator--text'>";
                htmlContent += "          DESCRIPCION DEL DEFECTO";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row report__row--description-defect'>";
                htmlContent += $"          <div class='report__information'>{pir.DefectDescription}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--area-detected'>";
                htmlContent += "          <h2 class='report__row-title'>AREA QUE DETECTA</h2>";
                htmlContent += $"          <div class='report__information' style='padding: 6px 0px'>{pir.Area}</div>";
                htmlContent += "        </div>";
                htmlContent += "      </div>";

                htmlContent += "<div style='width: 100%; height: 450px;'>";
                htmlContent += "<div style='width: 100%; height: 100%; text-align: center; padding: 10px 0px;'>";

                if(imgsPir == null || imgsPir.Count == 0)
                {
                    htmlContent += $"<div style='width: 100%; height: 100%; object-fit: contain;' />";
                }
                else
                {
                    var img = imgsPir.FirstOrDefault();
                    string imageb64 = "";
                    string format = "";
                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        var response = await GetImageFromExternal(img.Uri);
                        img.Uri = $"data:{response.contentType};base64,{response.base64Data}";
                        format = response.contentType;
                        imageb64 = response.base64Data;
                    }
                    else
                    {
                        img.Uri = img.Uri.Replace("\\", "/");

                        using (Image image = Image.FromFile(img.Uri))
                        {
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                image.Save(memoryStream, image.RawFormat);
                                byte[] imageBytes = memoryStream.ToArray();
                                string base64String = Convert.ToBase64String(imageBytes);
                                imageb64 = base64String;
                            }
                            format = image.RawFormat.ToString().ToLower();
                        }
                    }

                    htmlContent += $"<img src='data:image/{format};base64,{imageb64}' style='width: 100%; height: 100%; object-fit: contain;' />";
                }

                htmlContent += "</div>";
                htmlContent += "</div>";

                htmlContent += "    </section>";
                htmlContent += "  </body>";
                htmlContent += "</html>";

                byte[] pdfBytes = await CreatePDF(htmlContent);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return BadRequest("Error al generar el PDF.");
                }

                return File(pdfBytes, "application/pdf", $"{pir.ControlNumber}{DateTime.Now:dd-MM-yyyy}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }        

        [HttpGet("PDFGeneratorMercedes/{idPIR}")]
        public async Task<ActionResult> GeneteratePDFMercedes(int idPIR)
        {
            try
            {
                PIR pir = await _context.PIR.Where(p => p.PIRID == idPIR)
                       .Include(p => p.Parts).ThenInclude(p => p.PartInfo)
                       .Include(p => p.Company)
                       .Include(p => p.MadeBy).ThenInclude(u => u.UserType)
                       .Include(p => p.Staff).ThenInclude(u => u.UserType)
                       .Include(p => p.Supplier)
                       .Include(p => p.Model)
                       .Include(p => p.CompanyStaff)
                       .Include(p => p.TotalTally)
                       .FirstOrDefaultAsync();

                var imgsPir = await _context.ResourceUris.Where(p => p.PIRID == idPIR && p.type != "vdo").ToListAsync();

                if (pir == null)
                    return NotFound($"Not found PIR Mercedes with id {idPIR}");
                if (pir.Company == null)
                    return BadRequest("La compañía no está asignada.");

                if (pir.MadeBy == null)
                    return BadRequest("El usuario MadeBy no está asignado.");

                if (pir.Staff == null)
                    return BadRequest("El usuario Staff no está asignado.");

                if (pir.Supplier == null)
                    return BadRequest("El proveedor no está asignado.");

                //if (pir.CompanyStaff == null)
                //    return BadRequest("El usuario CompanyStaff no está asignado.");

                if (pir.Model == null)
                    return BadRequest("El modelo no está asignado.");

                RevisionDates revisionDate = await _context.RevisionDates
                    .Where(r => r.CompanyID == pir.Company.CompanyID)
                    .OrderByDescending(r => r.RevisionDateID)
                    .LastOrDefaultAsync();

                if (revisionDate == null)
                    return BadRequest("No Revision Date for this Company");

                ResourceUri logoimg = await _context.ResourceUris.FirstOrDefaultAsync(R => R.Uri.Contains("Imgs"));
                string logoImageb64 = "";
                string logoFormat = "";
                if (logoimg == null || string.IsNullOrEmpty(logoimg.Uri))
                    return BadRequest("No company logo found.");

                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    var response = await GetImageFromExternal(logoimg.Uri);
                    logoimg.Uri = $"data:{response.contentType};base64,{response.base64Data}";
                    logoFormat = response.contentType;
                    logoImageb64 = response.base64Data;
                }
                else
                {
                    logoimg.Uri = logoimg.Uri.Replace("\\", "/");

                    using (Image image = Image.FromFile(logoimg.Uri))
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            image.Save(memoryStream, image.RawFormat);
                            byte[] imageBytes = memoryStream.ToArray();
                            string base64String = Convert.ToBase64String(imageBytes);
                            logoImageb64 = base64String;
                        }
                        logoFormat = image.RawFormat.ToString().ToLower();
                    }
                }

                string htmlContent = "<!DOCTYPE html>";
                htmlContent += "<html lang='en'>";
                htmlContent += "  <head>";
                htmlContent += "    <meta charset='UTF-8' />";
                htmlContent += "    <meta name='viewport' content='width=device-width, initial-scale=1.0' />";
                htmlContent += "    <title>Document</title>";
                htmlContent += "  </head>";
                htmlContent += "";
                htmlContent += "  <style>";
                htmlContent += "    * {";
                htmlContent += "      margin: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    body {";
                htmlContent += "      margin-top: 25px;";
                htmlContent += "      margin-left: 9px;";
                htmlContent += "      margin-bottom: 50px;";
                htmlContent += "      font-family: Calibri, sans-serif;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      display: flex;";
                htmlContent += "      position: relative;";
                htmlContent += "      max-width: 845px;";
                htmlContent += "      max-height: 1247px;";
                htmlContent += "      width: 830px;";
                htmlContent += "      height: 1157px;";
                htmlContent += "      font-size: 12px;";
                htmlContent += "      border: 2px solid black;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    h1 {";
                htmlContent += "      font-size: 18px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    h2 {";
                htmlContent += "      font-size: 12px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report {";
                htmlContent += "      background: transparent;";
                htmlContent += "      width: 100%;";
                htmlContent += "      height: 100%;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* Table body */";
                htmlContent += "    .report__table-body {";
                htmlContent += "      display: grid;";
                htmlContent += "      grid-template-columns: 10% 8% 8% 8% 8% 8% 8% 8% 8% 10% 8% 8%;";
                htmlContent += "      position: relative;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row {";
                htmlContent += "      border-bottom: 1px solid black;";
                htmlContent += "      border-right: 1px solid black;";
                htmlContent += "      display: grid;";
                htmlContent += "      width: 100%;";
                htmlContent += "      text-align: center;";
                htmlContent += "      align-items: center;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row-title {";
                htmlContent += "      display: flex;";
                htmlContent += "      align-items: center;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      padding: 3px 2px;";
                htmlContent += "      border-bottom: 1px solid black;";
                htmlContent += "      height: 10px;";
                htmlContent += "      white-space: nowrap;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__subtitle {";
                htmlContent += "      font-weight: 600;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__separator {";
                htmlContent += "      background: #1f4e78;";
                htmlContent += "      height: 20px;";
                htmlContent += "      grid-column: span 12;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* HEADER */";
                htmlContent += "    .report__row.report__row--header {";
                htmlContent += "      grid-column: span 9;";
                htmlContent += "      grid-row: span 3;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      align-items: center;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--header .report__title--header {";
                htmlContent += "      margin-left: 20%;";
                htmlContent += "      font-size: 21px;";
                htmlContent += "      margin-top: 16px;";
                htmlContent += "      margin-bottom: 16px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row .report__logo {";
                htmlContent += "      position: absolute;";
                htmlContent += "      left: 0px;";
                htmlContent += "      top: 5px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row .report__logo img {";
                htmlContent += "      width: 185px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--revision {";
                htmlContent += "      grid-column: span 3;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--last-revision {";
                htmlContent += "      justify-content: left;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--next-revision {";
                htmlContent += "      justify-content: left;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--date-string {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* CONTROL NUMBER, STATUS, CONTINUATION, DATE */";
                htmlContent += "    .report__row.report__row--coperation {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--coperation h2 {";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "      font-size: 12px;";
                htmlContent += "      white-space: normal;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--control-number {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--status {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      gap: 4px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--continuacion {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      gap: 4px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--recurrent {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      gap: 4px;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--date {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* COMPAS SUPPLIER */";
                htmlContent += "    .report__row.report__row--compas {";
                htmlContent += "      grid-column: span 5;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--supplier {";
                htmlContent += "      grid-column: span 7;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* NAME, POSITION, KEY, COUNTRY */";
                htmlContent += "    .report__row.report__row--created-by {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "      font-weight: 600;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--name {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--position {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--name-left {";
                htmlContent += "      grid-column: span 4;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--key {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--country {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* SQE STAFF, COMPAS STAFF, INSPECTED, REPAIR  */";
                htmlContent += "    .report__row.report__row--sqe-staff {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--sqe-staff .report__row-title {";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--empty {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--empty .report__row-title {";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--compas-staff {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--compas-staff .report__row-title {";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "      white-space: normal;";
                htmlContent += "      height: auto;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--name-user {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--inspection-detail {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "      font-size: 11px;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--total {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--total .report__information {";
                htmlContent += "      font-weight: 600;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--concern {";
                htmlContent += "      grid-column: span 8;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--area-detected {";
                htmlContent += "      grid-column: span 4;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--concern .report__information {";
                htmlContent += "      min-height: 40px;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      align-items: center;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--area-detected .report__information {";
                htmlContent += "      min-height: 40px;";
                htmlContent += "      display: flex;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      align-items: center;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--evidence {";
                htmlContent += "      grid-column: span 12;";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--evidence .report__row-title {";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row-evidence-img {";
                htmlContent += "      grid-column: span 12;";
                htmlContent += "      row-gap: 1rem;";
                htmlContent += "      border-right: 0;";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "      padding-bottom: 5px;";
                htmlContent += "    }";
                htmlContent += "";
                //htmlContent += "    .report__row.report__row-evidence-img img {";
                //htmlContent += "      max-height: 150px;";
                //htmlContent += "      max-width: 350px;";
                //htmlContent += "      margin: auto;";
                //htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    /* DAIMLER PART NUMBER, COMPAS PART, PART NAME */";
                htmlContent += "";
                htmlContent += "    .report__row.bottom .report__row-title {";
                htmlContent += "      font-size: 12px;";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--daimler {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--daimler .report__row-title {";
                htmlContent += "      height: 100%;";
                htmlContent += "      white-space: normal;";
                htmlContent += "      font-size: 10px;";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--compas-part {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--compas-part .report__row-title {";
                htmlContent += "      height: 100%;";
                htmlContent += "      white-space: normal;";
                htmlContent += "      font-size: 10px;";
                htmlContent += "      border-bottom: 0;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--part-name {";
                htmlContent += "      grid-column: span 3;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--pdsn {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--order {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--inspected-b {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--repair-b {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--scrap-b {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--accepted-b {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.report__row--concept {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "     border-left: 1px solid black;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--quantity {";
                htmlContent += "      grid-column: span 3;";
                htmlContent += "    }";
                htmlContent += "    .report__row.report__row--part-disposition {";
                htmlContent += "      grid-column: span 7;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__row.bottom.report__row--concept-count {";
                htmlContent += "      grid-column: span 1;";
                htmlContent += "    }";
                htmlContent += "    .report__row.bottom.report__row--minutes {";
                htmlContent += "      grid-column: span 2;";
                htmlContent += "    }";
                htmlContent += "    .report__row.bottom.report__row--data-boxes {";
                htmlContent += "      grid-column: span 4;";
                htmlContent += "      grid-row: span 6;";
                htmlContent += "      display: grid;";
                htmlContent += "      grid-template-columns: 48% 48%;";
                htmlContent += "      justify-content: center;";
                htmlContent += "      text-align: left;";
                htmlContent += "    }";
                htmlContent += "    .report__row.bottom.report__row--data-information {";
                htmlContent += "      grid-column: span 3;";
                htmlContent += "      grid-row: span 6;";
                htmlContent += "      display: grid;";
                htmlContent += "      align-items: normal;";
                htmlContent += "      text-align: left;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .report__information {";
                htmlContent += "        font-size: 9px !important;";
                htmlContent += "        overflow: hidden;";
                htmlContent += "        text-overflow: ellipsis;";
                htmlContent += "        white-space: wrap;";
                htmlContent += "        padding: 3px 0px";
                htmlContent += "    }";
                htmlContent += "  </style>";
                htmlContent += "  <body>";
                htmlContent += "    <section class='report'>";
                htmlContent += "      <div class='report__table-body'>";
                htmlContent += "        <div class='report__row report__row--header'>";
                htmlContent += "          <div class='report__logo'>";
                htmlContent += $"            <img src='data:image/{logoFormat};base64,{logoImageb64}' alt='Company Logo' />";
                htmlContent += "          </div>";
                htmlContent += "          <h1 class='report__title report__title--header'>";
                htmlContent += "            PARTS INSPECTION REPORT (PIR) MBMI";
                htmlContent += "          </h1>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--revision'>";
                htmlContent += $"          <div class='report__information'>Rev. {revisionDate.RevisionNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--last-revision'>";
                htmlContent += "          <div class='report__information' style='margin-left: 10px'>Ultima revision</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--date-string'>";
                htmlContent += $"          <div class='report__information'>{revisionDate.LastRevision.ToString("MMMM yyyy")}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--next-revision'>";
                htmlContent += "          <div class='report__information' style='margin-left: 10px'>Proxima revision</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--date-string'>";
                htmlContent += $"          <div class='report__information'>{revisionDate.NextRevision.ToString("MMMM yyyy")}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- CONTROL NUMBER, STATUS, CONTINUATION, DATE -->";
                htmlContent += "        <div class='report__row report__row--coperation'>";
                htmlContent += "          <h2 class='report__row-title'>";
                htmlContent += "            Cooperation Manufacturing Plant Aguascalientes";
                htmlContent += "          </h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--control-number'>";
                htmlContent += "          <h2 class='report__row-title'>CONTROL NUMBER</h2>";
                htmlContent += $"          <div class='report__information'>{pir.ControlNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--status-img'>Status of PIR</div>";
                htmlContent += "        <div class='report__row report__row--status'>";
                htmlContent += $"          <input type='checkbox' name='continue' id='continue-checkbox' {(pir.Status == 0 ? "checked" : "")}/>";
                htmlContent += "          NEW";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--control-number'>";
                htmlContent += "            <div class='report__row report__row--continuacion'>";
                htmlContent += $"                <input type='checkbox' name='continue' id='continue-checkbox' {(pir.Status == 1 ? "checked" : "")}/>";
                htmlContent += "                CONTINUATION OF PIR";
                htmlContent += "                </div>";
                                        if(pir.Status == 1)
                                        {
                htmlContent += $"            <div class='report__information'>{pir.PreviousPIR}</div>";
                                        }
                                        else
                                        {
                htmlContent += "            <div class='report__information'></div>";

                                        }
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--control-number'>";
                htmlContent += "            <div class='report__row report__row--recurrent'>";
                htmlContent += $"                <input type='checkbox' name='continue' id='continue-checkbox' {(pir.Status == 2 ? "checked" : "")}/>";
                htmlContent += "                RECURRENT OF PIR";
                htmlContent += "                </div>";
                                        if(pir.Status == 2)
                                        {
                htmlContent += $"            <div class='report__information'>{pir.PreviousPIR}</div>";
                                        }
                                        else
                                        {
                htmlContent += "            <div class='report__information'></div>";

                                        }
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--date'>";
                htmlContent += "          <h2 class='report__row-title'>DATE</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Date.ToString("dd/MM/yyyy")}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR -->";
                htmlContent += "        <div class='report__separator'></div>";
                htmlContent += "";
                htmlContent += "        <!-- COMPAS SUPPLIER -->";
                htmlContent += "        <div class='report__row report__row--compas'>";
                htmlContent += "          <h2 class='report__row-title'>COMPAS</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--supplier'>";
                htmlContent += "          <h2 class='report__row-title'>SUPPLIER</h2>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- NAME, POSITION, KEY, COUNTRY -->";
                htmlContent += "        <div class='report__row report__row--created-by'>";
                htmlContent += "          <h2 class='report__row-title'></h2>";
                htmlContent += "          <div class='report__information'>CREATED BY</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--name'>";
                htmlContent += "          <h2 class='report__row-title'>NAME</h2>";
                htmlContent += $"          <div class='report__information'>{pir.MadeBy?.DisplayName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--position'>";
                htmlContent += "          <h2 class='report__row-title'>POSITION</h2>";
                htmlContent += $"          <div class='report__information'>{pir.MadeBy?.JobTitle}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--name-left'>";
                htmlContent += "          <h2 class='report__row-title'>NAME</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Supplier?.SupplierName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--key'>";
                htmlContent += "          <h2 class='report__row-title'>KEY</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Supplier?.SupplierNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--country'>";
                htmlContent += "          <h2 class='report__row-title'>COUNTRY</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Supplier?.CountryCode}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR -->";
                htmlContent += "        <div class='report__separator'></div>";
                htmlContent += "";
                htmlContent += "        <!-- SQE STAFF, COMPAS STAFF, INSPECTED, REPAIR -->";
                htmlContent += "        <div class='report__row report__row--sqe-staff'>";
                htmlContent += "          <h2 class='report__row-title'>SQE STAFF</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--empty'>";
                htmlContent += $"          <div class='report__information'>{pir.CompanyStaff?.DisplayName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--compas-staff'>";
                htmlContent += "          <h2 class='report__row-title'>COMPAS STAFF</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--name-user'>";
                htmlContent += $"          <div class='report__information'>{pir.Staff?.DisplayName}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--inspection-detail'>";
                htmlContent += "          <div class='report__information'>";
                htmlContent += "            Inspection Detail at Table Below";
                htmlContent += "          </div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--total'>";
                htmlContent += "          <h2 class='report__row-title'></h2>";
                htmlContent += "          <div class='report__information'>Total:</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--inspected'>";
                htmlContent += "          <h2 class='report__row-title'>INSPECTED</h2>";
                htmlContent += $"          <div class='report__information'>{pir.TotalTally?.Inspected}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--repair'>";
                htmlContent += "          <h2 class='report__row-title'>REPAIR</h2>";
                htmlContent += $"          <div class='report__information'>{pir.TotalTally?.Reworked_Scraped}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--scrap'>";
                htmlContent += "          <h2 class='report__row-title'>SCRAP</h2>";
                htmlContent += $"          <div class='report__information'>{pir.TotalTally?.Rejected}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--accepted'>";
                htmlContent += "          <h2 class='report__row-title'>ACCEPTED</h2>";
                htmlContent += $"          <div class='report__information'>{pir.TotalTally?.Accepted}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR -->";
                htmlContent += "        <div class='report__separator'></div>";
                htmlContent += "";
                htmlContent += "        <!-- CONCERN, AREA DETECTED-->";
                htmlContent += "        <div class='report__row report__row--concern'>";
                htmlContent += "          <h2 class='report__row-title'>CONCERN</h2>";
                htmlContent += $"          <div class='report__information'>{pir.DefectDescription}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--area-detected'>";
                htmlContent += "          <h2 class='report__row-title'>AREA DETECTED</h2>";
                htmlContent += $"          <div class='report__information'>{pir.Area}</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- SEPARATOR -->";
                htmlContent += "        <div class='report__separator'></div>";
                htmlContent += "";
                htmlContent += "        <!-- EVIDENCE -->";
                htmlContent += "        <div class='report__row report__row--evidence'>";
                htmlContent += "          <h2 class='report__row-title'>EVIDENCE OF TECHNICAL ANALYSIS</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row-evidence-img' style='width: 840px; height: 380px; margin-right: 15px; text-align: center; display: flex; justify-content: center; align-items: center; flex-direction: column;>";
                htmlContent += " '>";

                if (imgsPir == null || imgsPir.Count == 0)
                {
                    htmlContent += $"<div style='width: 100%; height: 100%; object-fit: contain;' />";
                }
                else
                {
                    var img = imgsPir.FirstOrDefault();
                    string imageb64 = "";
                    string format = "";

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        var response = await GetImageFromExternal(img.Uri);
                        img.Uri = $"data:{response.contentType};base64,{response.base64Data}";
                        format = response.contentType;
                        imageb64 = response.base64Data;
                    }
                    else
                    {
                        img.Uri = img.Uri.Replace("\\", "/");

                        using (Image image = Image.FromFile(img.Uri))
                        {
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                image.Save(memoryStream, image.RawFormat);
                                byte[] imageBytes = memoryStream.ToArray();
                                string base64String = Convert.ToBase64String(imageBytes);
                                imageb64 = base64String;
                            }
                            format = image.RawFormat.ToString().ToLower();
                        }
                    }

                    htmlContent += $"<img src='data:image/{format};base64,{imageb64}' style='width: 97%; height: 100%; object-fit: contain;' />";
                }

                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div style='border-top: 2px solid black; grid-column: span 12;'></div>";
                htmlContent += "";
                htmlContent += "        <!-- DAIMLER PART NUMBER, COMPAS PART, PART NAME -->";
                htmlContent += "        <div class='report__row bottom report__row--daimler'>";
                htmlContent += "          <h2 class='report__row-title'>MBMI PART NUMBER</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--compas-part'>";
                htmlContent += "          <h2 class='report__row-title'>COMPAS PART NUMBER</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--part-name'>";
                htmlContent += "          <h2 class='report__row-title'>PART NAME</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--pdsn'>";
                htmlContent += "          <h2 class='report__row-title'>PDSN / RAN / VIN / TRIM</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--order'>";
                htmlContent += "          <h2 class='report__row-title'>ORDER</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--inspected-b'>";
                htmlContent += "          <h2 class='report__row-title'>INSPECTED</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--repair-b'>";
                htmlContent += "          <h2 class='report__row-title'>REPAIR</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--scrap-b'>";
                htmlContent += "          <h2 class='report__row-title'>SCRAP</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--accepted-b'>";
                htmlContent += "          <h2 class='report__row-title'>ACCEPTED</h2>";
                htmlContent += "        </div>";
                htmlContent += "";
                                        foreach(var part in pir.Parts)
                                        {
                htmlContent += "        <!-- DATA -->";
                htmlContent += "        <div class='report__row bottom report__row--daimler'>";
                htmlContent += $"          <div class='report__information'>{part.PartInfo?.AditionalPartNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--compas-part'>";
                htmlContent += $"          <div class='report__information'>{part.PartInfo?.PartNumber}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--part-name'>";
                htmlContent += $"          <div class='report__information'>{part.PartInfo?.PartDescription}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--pdsn'>";
                htmlContent += $"          <div class='report__information'>{part.PDSN_RAN_VIN_TRIM}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--order'>";
                htmlContent += $"          <div class='report__information'>{part.Order}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--inspected-b'>";
                htmlContent += $"          <div class='report__information'>{part.Tally?.Inspected}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--repair-b'>";
                htmlContent += $"          <div class='report__information'>{part.Tally?.Reworked_Scraped}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--scrap-b'>";
                htmlContent += $"          <div class='report__information'>{part.Tally?.Rejected}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--accepted-b'>";
                htmlContent += $"          <div class='report__information'>{part.Tally?.Accepted}</div>";
                htmlContent += "        </div>";
                                        }
                htmlContent += "";
                htmlContent += "        <!-- CONCEPT, QUANTITY , PARTS DISPOSITION-->";
                htmlContent += "        <div class='report__row report__row--concept'>";
                htmlContent += "          <h2 class='report__row-title'>CONCEPT</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--quantity'>";
                htmlContent += "          <h2 class='report__row-title'>QUANTITY</h2>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row report__row--part-disposition'>";
                htmlContent += "          <h2 class='report__row-title'>PARTS DISPOSITION</h2>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <!-- DATA CONCEPT -->";
                htmlContent += "        <div class='report__row bottom report__row--concept'>";
                htmlContent += "          <div class='report__information'>Inspection Time</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--concept-count'>";
                htmlContent += $"          <div class='report__information'>{pir.InspectionTime}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--minutes' style='padding: 3px 0px;'>";
                htmlContent += "          <div class='report__information'>Minutes</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row bottom report__row--data-boxes'>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 3 ? "checked" : "")}/> Return by truck";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 6 ? "checked" : "")}/> Return by container (Overseas suppliers only)";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 4 ? "checked" : "")}/> Pick up by supplier";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 7 ? "checked" : "")}/> Scrap at COMPAS (Overseas suppliers only)";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 5 ? "checked" : "")}/> Shipping account";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 8 ? "checked" : "")}/> By dollies <br/> (Vesta Park Only)";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__box'>";
                htmlContent += $"            <input type='checkbox' name=' id=' {(pir.ScrapAt == 9 ? "checked" : "")}/> By airfreight";
                htmlContent += "          </div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--data-information'>";
                htmlContent += "          <div class='report__information report__information--name'>";
                htmlContent += "            <b style='margin-left: 7px'>Name:</b> ";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__information report__information--date'>";
                htmlContent += "            <b style='margin-left: 7px'>Date:</b> ";
                htmlContent += "          </div>";
                htmlContent += "          <div class='report__information report__information--signature'>";
                htmlContent += "            <b style='margin-left: 7px'>Signature:</b> ";
                htmlContent += "          </div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row bottom report__row--concept'>";
                htmlContent += "          <div class='report__information'>Rework Time</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--concept-count'>";
                htmlContent += $"          <div class='report__information'>{pir.ReworkTime}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--minutes' style='padding: 2px 0px;'>";
                htmlContent += "          <div class='report__information'>Minutes</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row bottom report__row--concept'>";
                htmlContent += "          <div class='report__information'>Production Shutdown</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--concept-count'>";
                htmlContent += $"          <div class='report__information'>{pir.ProductionShutdown}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--minutes' style='padding: 2px 0px;'>";
                htmlContent += "          <div class='report__information'>Minutes</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row bottom report__row--concept'>";
                htmlContent += "          <div class='report__information'>Administrative Charge</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--concept-count'>";
                htmlContent += $"          <div class='report__information'>{pir.AdministrativeCharge}</div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--minutes' style='padding: 2px 0px;'>";
                htmlContent += "          <div class='report__information'>Minutes</div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "        <div class='report__row bottom report__row--concept'>";
                htmlContent += "          <div class='report__information'></div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--concept-count'>";
                htmlContent += "          <div class='report__information'></div>";
                htmlContent += "        </div>";
                htmlContent += "        <div class='report__row bottom report__row--minutes' style='padding-bottom: 10px'>";
                htmlContent += "          <div class='report__information'></div>";
                htmlContent += "        </div>";
                htmlContent += "";
                htmlContent += "      </div>";
                htmlContent += "    </section>";
                htmlContent += "  </body>";
                htmlContent += "</html>";


                byte[] pdfBytes = await CreatePDF(htmlContent);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return BadRequest("Error al generar el PDF.");
                }

                return File(pdfBytes, "application/pdf", $"{pir.ControlNumber}{DateTime.Now:dd-MM-yyyy}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + ex.InnerException);
            }
        }

        [HttpGet("GetQRLabel/{PIRID}")]
        public async Task<ActionResult> GetQRLabel(int PIRID)
        {
            try
            {
                if (PIRID == 0)
                    return BadRequest();

                PIR pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == PIRID);

                if (pir == null)
                    return NotFound();

                ActionResult<string> result = await GenerateQRCode(PIRID);
                string imageSRC = result.Value;

                if (imageSRC == null)
                    return BadRequest();

                string htmlContent = "<!DOCTYPE html>";
                htmlContent += "<html lang='en'>";
                htmlContent += "<head>";
                htmlContent += "    <meta charset='UTF-8'>";
                htmlContent += "    <meta name='viewport' content='width=device-width, initial-scale=1.0'>";
                htmlContent += "    <title>Document</title>";
                htmlContent += "</head>";
                htmlContent += "<style>";
                htmlContent += "    body{";
                htmlContent += "        font-family: Calibri, sans-serif;";
                htmlContent += "    }";
                htmlContent += "";
                htmlContent += "    .container {";
                htmlContent += "        width: 57mm;";
                htmlContent += "        height: 80mm;";
                htmlContent += "        border: 1px solid black;";
                htmlContent += "        display: flex;";
                htmlContent += "        flex-direction: column;";
                htmlContent += "        align-items: center;";
                htmlContent += "        justify-content: center;";
                htmlContent += "    }";
                htmlContent += "</style>";
                htmlContent += "<body>";
                htmlContent += "    <div class='container'>";
                htmlContent += "        <div class='qr'>";
                htmlContent += $"            <img src='{imageSRC}' height='210mm' width='210mm' alt='Qr-Source'>";
                htmlContent += "        </div>";
                htmlContent += $"        <div class='ControlNumber'><h2>{pir.ControlNumber}</h2></div>";
                htmlContent += "    </div>";
                htmlContent += "</body>";
                htmlContent += "</html>";

                byte[] pdfBytes = await CreatePDFofQR(htmlContent);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return BadRequest("Error al generar el PDF.");
                }

                return File(pdfBytes, "application/pdf", $"QRLabel{pir.ControlNumber}{DateTime.Now:dd-MM-yyyy}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("CreateQRLabel")]
        public async Task<byte[]> CreatePDFofQR(string htmlContent)
        {

            try
            {
                byte[] pdfBytes;
                var pdfOptions = new PdfOptions
                {
                    Width = "60mm",
                    Height = "86mm",
                    PrintBackground = true
                };

                using (var browser = await Puppeteer.LaunchAsync(new LaunchOptions
                {
                    Headless = true,
                    //Prod
                    ExecutablePath = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",

                    //Dev
                    //ExecutablePath = @".\cache\Chrome\Win64-121.0.6167.85\chrome-win64\chrome.exe",

                    Args = new[]
                    {
                        "--disable-gpu",
                        "--no-sandbox",
                        "--disable-dev-shm-usage",
                        "--disable-setuid-sandbox",
                        "--disable-extensions",
                        "--disable-software-rasterizer",
                        "--no-first-run",
                        "--no-zygote"
                    }
                }))
                {
                    using (var page = await browser.NewPageAsync())
                    {
                        await page.SetContentAsync(htmlContent);
                        pdfBytes = await page.PdfDataAsync(pdfOptions);
                        await page.CloseAsync();
                    }
                }

                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw (ex);
                Console.WriteLine(ex.ToString() + ex.InnerException);
                byte[] pdfBytes = new byte[0];
                return pdfBytes;
            }
        }

        [HttpGet]
        public async Task<ActionResult<PirPaginationDto>> Get(int page, double entries, int StsFilter, int? FollowSts, int? sortO, string? sortL, string? filter, DateTime? start, DateTime? end)
        {

            Expression<Func<PIR, object>>? keySelectorExp = BuildKeySelector<PIR>(sortL);
            sortO ??= 2;


            List<PirRespDto> pirs = new List<PirRespDto>();
            int Total = await _context.PIR.Where(p=>p.IsActive).Where(p => start == null || (p.Date >= start))
                .Where(p => end == null || (p.Date <= end))
                .Where(p => StsFilter == 4 || StsFilter == p.Status)
                .Where(p => filter == null
                || p.ControlNumber.IndexOf(filter) > -1
                || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)
                )
                .Where(p => FollowSts == null || p.FollowUpStatus == FollowSts).CountAsync();
            pirs = await _context.PIR
                        .Where(p => p.IsActive == true)
                        .Where(p => start == null || (p.Date >= start))
                        .Where(p => end == null || (p.Date <= end))
                        .Where(p => StsFilter == 4 || StsFilter == p.Status)
                        .Where(p => filter == null
                        || p.ControlNumber.IndexOf(filter) > -1
                        || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)
                        )
                        .Where(p => FollowSts == null || p.FollowUpStatus == FollowSts)
                        .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p=>p.PIRID)
                        .Skip((page - 1) * (int)entries)
                        .Take((int)entries)
                        .Select(s => new PirRespDto
                        {
                            PIRID = s.PIRID,
                            ControlNumber = s.ControlNumber,
                            Company = new CompanyPirResp { CompanyID = s.Company.CompanyID, Flags = new CompanyFlagsResp { AlertID = s.Company.Flags.AlertID.Value, DocumentationName = s.Company.Flags.DocumentationName } },
                            Status = s.Status,
                            ScrapAt = s.ScrapAt,
                            Supplier = new SuppPirResp { SupplierID = s.Supplier.SupplierID, CountryCode = s.Supplier.CountryCode, SupplierNumber = s.Supplier.SupplierNumber, SupplierName = s.Supplier.SupplierName },
                            FollowUpStatus = s.FollowUpStatus,
                            CloseType = s.CloseType,
                            MadeBy = new UsrPirResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName },
                            Staff = new UsrPirResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName },
                            Date = s.Date,
                            LimitDate = s.LimitDate,
                            LastMoveDate = s.LastMoveDate,
                            Ticket = s.Ticket,
                            Model = s.Model,
                            _3rdLevelEscalation = s._3rdLevelEscalation,
                            _3rdLevelEscalationDate = s._3rdLevelEscalationDate,
                            LocalizationType = s.LocalizationType
                        }).ToListAsync();
            
            return Ok(new PirPaginationDto
            {
                Pirs = pirs,
                TotalCount = Total
            });
        }

        [HttpGet("ControlNumbers/{cpID}")]
        public async Task<ActionResult<List<string?>>> GetForRelate(int cpID, string? filter, bool includeTicket = false)
        {
            var query = _context.PIR.Include(p => p.Company).Where(a => a.IsActive)
                .Where(p => p.Company.CompanyID == cpID)
                .Where(s => s.Status != 3);
            if (includeTicket)
            {
                query.Include(p => p.Ticket);
            }
            if (string.IsNullOrEmpty(filter))
            {
                query.Where(e => e.ControlNumber.IndexOf(filter) > -1);
            }
            return await query.Take(15).Select(p=>p.ControlNumber).ToListAsync();
        }

        [HttpGet("ToUser/{id}", Name = "GetByUser")]
        public async Task<ActionResult<PirPaginationDto>> GetByUser(int id, int page, double entries, int StsFilter, int? sortO, string? sortL, int? FollowSts, int? supId, string? filter, DateTime? start, DateTime? end)
        {
            var usr = await _context.Users.Include(p => p.UserType).ThenInclude(p => p.PirPermits).FirstOrDefaultAsync(p=>p.UserID == id);

            Expression<Func<PirRespDto, object>> keySelectorExp = BuildKeySelector<PirRespDto>(sortL);
            sortO ??= 2;

            int Total = 0;

            List<PirRespDto> templist = new List<PirRespDto>();

            if (usr.UserType.PirPermits.Create)
            {
                var temp = await _context.PIR.Where(p => p.IsActive == true).Where(p => p.MadeBy.UserID == id)
                        .Where(p => start == null || (p.Date >= start))
                        .Where(p => end == null || (p.Date <= end))
                        .Where(p => StsFilter == 4 || StsFilter == p.Status)
                        .Where(p => FollowSts == null || p.FollowUpStatus == FollowSts)
                        .Where(p => filter == null
                        || p.ControlNumber.IndexOf(filter) > -1
                        || p.Staff.DisplayName.IndexOf(filter) > -1
                        )
                    .Select(s => new PirRespDto
                    {
                        PIRID = s.PIRID,
                        ControlNumber = s.ControlNumber,
                        Company = new CompanyPirResp { CompanyID = s.Company.CompanyID, Flags = new CompanyFlagsResp { AlertID = s.Company.Flags.AlertID.Value, DocumentationName = s.Company.Flags.DocumentationName } },
                        Status = s.Status,
                        ScrapAt = s.ScrapAt,
                        Supplier = new SuppPirResp { SupplierID = s.Supplier.SupplierID, CountryCode = s.Supplier.CountryCode, SupplierNumber = s.Supplier.SupplierNumber, SupplierName = s.Supplier.SupplierName },
                        FollowUpStatus = s.FollowUpStatus,
                        CloseType = s.CloseType,
                        MadeBy = new UsrPirResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName },
                        Staff = new UsrPirResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName },
                        Date = s.Date,
                        LimitDate = s.LimitDate,
                        LastMoveDate = s.LastMoveDate,
                        Ticket = s.Ticket,
                        _3rdLevelEscalation = s._3rdLevelEscalation,
                        _3rdLevelEscalationDate = s._3rdLevelEscalationDate,
                        LocalizationType = s.LocalizationType
                    })
                    .ToListAsync();
                Total += temp.Count;

                var itemsToAdd = temp.Where(t => !templist.Any(tl => tl.PIRID == t.PIRID)).ToList();
                templist.AddRange(itemsToAdd);
            }

            int? WCPBS = usr.UserType.WhenCanPirsBeSeen;

            switch (usr.UserType.Position)
            {
                case 3:
                    //Total = _context.PIR.Where(p => p.IsActive == true).Where(p => FollowSts == null || p.FollowUpStatus == FollowSts).Where(p => StsFilter == 4 || StsFilter == p.Status).Where(p => p.FollowUpStatus >= 3).Where(p => start == null || (p.Date >= start)).Where(p => end == null || (p.Date <= end)).Where(p => p.CompanyStaff.UserID == id).Where(p => filter == null || p.ControlNumber.IndexOf(filter) > -1 || p.MadeBy.DisplayName.IndexOf(filter) > -1).Where(p => (usr.UserType.PirPermits.Create && p.MadeBy.UserID == id) || !usr.UserType.PirPermits.Create).Count();
                    var temp2 = await _context.PIR
                        .Where(p => p.IsActive == true)
                        .Where(p => start == null || (p.Date >= start))
                        .Where(p => end == null || (p.Date <= end))
                        .Where(p => p.CompanyStaff.UserID == id)
                        .Where(p => StsFilter == 4 || StsFilter == p.Status)
                        .Where(p => FollowSts == null || p.FollowUpStatus == FollowSts)
                        .Where(p =>
                            (WCPBS == 0)
                            || (WCPBS == 1 && p.FollowUpStatus >= 1)
                            || (WCPBS == 3 && ((p.FollowUpStatus >= 3 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7) || p.FollowUpStatus == 2))
                            || (WCPBS == 2 && ((p.FollowUpStatus > 3 && p.FollowUpStatus != 9 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7) || p.FollowUpStatus == 2))
                            || (WCPBS == 10 && (p.FollowUpStatus >= 4 && p.FollowUpStatus != 9 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7))
                            || (WCPBS == 4 && p.FollowUpStatus >= 4 && p.FollowUpStatus <= 6)
                            || (WCPBS == 5 && p.FollowUpStatus >= 5 && p.FollowUpStatus <= 6)
                            || (WCPBS == 6 && p.FollowUpStatus == 6)
                         )
                        .Where(p => filter == null
                        || p.ControlNumber.IndexOf(filter) > -1
                        || p.MadeBy.DisplayName.IndexOf(filter) > -1
                        )
                        .Select(s => new PirRespDto
                        {
                            PIRID = s.PIRID,
                            ControlNumber = s.ControlNumber,
                            Company = new CompanyPirResp { CompanyID = s.Company.CompanyID, Flags = new CompanyFlagsResp { AlertID = s.Company.Flags.AlertID.Value, DocumentationName = s.Company.Flags.DocumentationName } },
                            Status = s.Status,
                            ScrapAt = s.ScrapAt,
                            Supplier = new SuppPirResp { SupplierID = s.Supplier.SupplierID, CountryCode = s.Supplier.CountryCode, SupplierNumber = s.Supplier.SupplierNumber, SupplierName = s.Supplier.SupplierName },
                            FollowUpStatus = s.FollowUpStatus,
                            CloseType = s.CloseType,
                            MadeBy = new UsrPirResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName },
                            Staff = new UsrPirResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName },
                            Date = s.Date,
                            LimitDate = s.LimitDate,
                            LastMoveDate = s.LastMoveDate,
                            Ticket = s.Ticket,
                            _3rdLevelEscalation = s._3rdLevelEscalation,
                            _3rdLevelEscalationDate = s._3rdLevelEscalationDate,
                            LocalizationType = s.LocalizationType
                        }).ToListAsync();

                    Total += temp2.Count;

                    var itemsToAdd = temp2.Where(t => !templist.Any(tl => tl.PIRID == t.PIRID)).ToList();
                    templist.AddRange(itemsToAdd);
                    break;
                case 4:
                    //Total = _context.PIR.Where(p => p.IsActive == true).Where(p => FollowSts == null || p.FollowUpStatus == FollowSts).Where(p => StsFilter == 4 || StsFilter == p.Status).Where(p => p.FollowUpStatus >= 3).Where(p => start == null || (p.Date >= start)).Where(p => end == null || (p.Date <= end)).Where(p => p.Supplier.SupplierID == usr.UserType.RelationID).Where(p => filter == null || p.ControlNumber.IndexOf(filter) > -1 || p.MadeBy.DisplayName.IndexOf(filter) > -1 ).Where(p => (usr.UserType.PirPermits.Create && p.MadeBy.UserID == id) || !usr.UserType.PirPermits.Create).Count();
                    var temp3 = await _context.PIR.Include(p=>p.Supplier)
                        .Where(p => p.IsActive == true)
                        .Where(p => start == null || (p.Date >= start))
                        .Where(p => end == null || (p.Date <= end))
                        .Where(p => p.Supplier.SupplierID == usr.UserType.RelationID)
                        .Where(p => StsFilter == 4 || StsFilter == p.Status)
                        .Where(p => FollowSts == null || p.FollowUpStatus == FollowSts)
                        .Where(p =>
                            (WCPBS == 0)
                            || (WCPBS == 1 && p.FollowUpStatus >= 1)
                            || (WCPBS == 3 && ((p.FollowUpStatus >= 3 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7) || p.FollowUpStatus == 2))
                            || (WCPBS == 2 && ((p.FollowUpStatus > 3 && p.FollowUpStatus != 9 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7) || p.FollowUpStatus == 2))
                            || (WCPBS == 10 && (p.FollowUpStatus >= 4 && p.FollowUpStatus != 9 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7))
                            || (WCPBS == 4 && p.FollowUpStatus >= 4 && p.FollowUpStatus <= 6)
                            || (WCPBS == 5 && p.FollowUpStatus >= 5 && p.FollowUpStatus <= 6)
                            || (WCPBS == 6 && p.FollowUpStatus == 6)
                         )
                        .Where(p => filter == null
                        || p.ControlNumber.IndexOf(filter) > -1
                        || p.Staff.DisplayName.IndexOf(filter) > -1
                        )
                        .Select(s => new PirRespDto
                        {
                            PIRID = s.PIRID,
                            ControlNumber = s.ControlNumber,
                            Company = new CompanyPirResp { CompanyID = s.Company.CompanyID, Flags = new CompanyFlagsResp { AlertID = s.Company.Flags.AlertID.Value, DocumentationName = s.Company.Flags.DocumentationName } },
                            Status = s.Status,
                            ScrapAt = s.ScrapAt,
                            Supplier = new SuppPirResp { SupplierID = s.Supplier.SupplierID, CountryCode = s.Supplier.CountryCode, SupplierNumber = s.Supplier.SupplierNumber, SupplierName = s.Supplier.SupplierName },
                            FollowUpStatus = s.FollowUpStatus,
                            CloseType = s.CloseType,
                            MadeBy = new UsrPirResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName },
                            Staff = new UsrPirResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName },
                            Date = s.Date,
                            LimitDate = s.LimitDate,
                            LastMoveDate = s.LastMoveDate,
                            Ticket = s.Ticket,
                            _3rdLevelEscalation = s._3rdLevelEscalation,
                            _3rdLevelEscalationDate = s._3rdLevelEscalationDate,
                            LocalizationType = s.LocalizationType
                        }).ToListAsync();

                    Total += temp3.Count;

                    var itemsToAdd2 = temp3.Where(t => !templist.Any(tl => tl.PIRID == t.PIRID)).ToList();
                    templist.AddRange(itemsToAdd2);
                    break;
                default:
                    if (usr.UserType.Position != 2)
                    {
                        var query = _context.PIR
                            .Where(p => p.IsActive == true)
                            .Where(p => start == null || (p.Date >= start))
                            .Where(p => end == null || (p.Date <= end))
                            .Where(p => (usr.UserType.PirExtras.CanAnalyzeStaff && p.Staff.UserID == id) || !usr.UserType.PirExtras.CanAnalyzeStaff)
                            .Where(p => StsFilter == 4 || StsFilter == p.Status)
                            .Where(p => FollowSts == null || p.FollowUpStatus == FollowSts)
                            .Where(p =>
                                (WCPBS == 0)
                                || (WCPBS == 1 && p.FollowUpStatus >= 1)
                                || (WCPBS == 3 && ((p.FollowUpStatus >= 3 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7) || p.FollowUpStatus == 2))
                                || (WCPBS == 2 && ((p.FollowUpStatus > 3 && p.FollowUpStatus != 9 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7) || p.FollowUpStatus == 2))
                                || (WCPBS == 10 && (p.FollowUpStatus >= 4 && p.FollowUpStatus != 9 && p.FollowUpStatus != 8 && p.FollowUpStatus != 7))
                                || (WCPBS == 4 && p.FollowUpStatus >= 4 && p.FollowUpStatus <= 6)
                                || (WCPBS == 5 && p.FollowUpStatus >= 5 && p.FollowUpStatus <= 6)
                                || (WCPBS == 6 && p.FollowUpStatus == 6)
                             )
                            .Where(p => filter == null
                            || p.ControlNumber.IndexOf(filter) > -1
                            || p.Staff.DisplayName.IndexOf(filter) > -1
                            );

                        switch (usr.UserType.Position)
                        {
                            case 10: //Receiving
                                query = query.Where(p=>p.ScrapAt != 7);
                                break;
                            case 12: //DMC
                                query = query.Where(p => p.ScrapAt == 7);
                                break;
                        }

                        var temp1 = await query
                            .Select(s => new PirRespDto
                            {
                                PIRID = s.PIRID,
                                ControlNumber = s.ControlNumber,
                                Company = new CompanyPirResp { CompanyID = s.Company.CompanyID, Flags = new CompanyFlagsResp { AlertID = s.Company.Flags.AlertID.Value, DocumentationName = s.Company.Flags.DocumentationName } },
                                Status = s.Status,
                                ScrapAt = s.ScrapAt,
                                Supplier = new SuppPirResp { SupplierID = s.Supplier.SupplierID, CountryCode = s.Supplier.CountryCode, SupplierNumber = s.Supplier.SupplierNumber, SupplierName = s.Supplier.SupplierName },
                                FollowUpStatus = s.FollowUpStatus,
                                CloseType = s.CloseType,
                                MadeBy = new UsrPirResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName },
                                Staff = new UsrPirResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName },
                                Date = s.Date,
                                LimitDate = s.LimitDate,
                                LastMoveDate = s.LastMoveDate,
                                Ticket = s.Ticket,
                                _3rdLevelEscalation = s._3rdLevelEscalation,
                                _3rdLevelEscalationDate = s._3rdLevelEscalationDate,
                                LocalizationType = s.LocalizationType
                            }).ToListAsync();

                        Total += temp1.Count;

                        var itemsToAdd3 = temp1.Where(t => !templist.Any(tl => tl.PIRID == t.PIRID)).ToList();
                        templist.AddRange(itemsToAdd3);
                    }
                    break;
            }

            templist = templist.AsQueryable().OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.PIRID).Skip((page - 1) * (int)entries).Take((int)entries).ToList();

            return Ok(new PirPaginationDto
            {
                Pirs = templist,
                TotalCount = Total
            });
        }

        [HttpGet("Inactives")]
        public async Task<ActionResult<PirPaginationDto>> GetInactives(int page, double entries, int StsFilter, int? sortO, string? sortL, int? supId, string? filter, DateTime? start, DateTime? end)
        {
            Expression<Func<PIR, object>>? keySelectorExp = BuildKeySelector<PIR>(sortL);
            sortO ??= 2;
            List<PirRespDto> templist = new List<PirRespDto>();

            int  Total = _context.PIR.Where(p => p.IsActive == false).Where(p => start == null || (p.Date >= start)).Where(p => end == null || (p.Date <= end)).Where(p => filter == null || p.ControlNumber.IndexOf(filter) > -1 || p.MadeBy.DisplayName.IndexOf(filter) > -1).Where(p => StsFilter == 4 || StsFilter == p.Status).Count();

            templist = await _context.PIR
                        .Where(p => p.IsActive == false)
                        .Where(p => start == null || (p.Date >= start))
                        .Where(p => end == null || (p.Date <= end))
                        .Where(p => StsFilter == 4 || StsFilter == p.Status)
                        .Where(p => filter == null
                        || p.ControlNumber.IndexOf(filter) > -1
                        || p.Staff.DisplayName.IndexOf(filter) > -1
                        )
                        .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.PIRID)
                        .Skip((page - 1) * (int)entries)
                        .Take((int)entries)
                        .Select(s => new PirRespDto
                        {
                            PIRID = s.PIRID,
                            ControlNumber = s.ControlNumber,
                            Company = new CompanyPirResp { CompanyID = s.Company.CompanyID, Flags = new CompanyFlagsResp { AlertID = s.Company.Flags.AlertID.Value, DocumentationName = s.Company.Flags.DocumentationName } },
                            Status = s.Status,
                            ScrapAt = s.ScrapAt,
                            Supplier = new SuppPirResp { SupplierID = s.Supplier.SupplierID, CountryCode = s.Supplier.CountryCode, SupplierNumber = s.Supplier.SupplierNumber, SupplierName = s.Supplier.SupplierName },
                            FollowUpStatus = s.FollowUpStatus,
                            CloseType = s.CloseType,
                            MadeBy = new UsrPirResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName },
                            Staff = new UsrPirResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName },
                            Date = s.Date,
                            LimitDate = s.LimitDate,
                            LastMoveDate = s.LastMoveDate,
                            Ticket = s.Ticket,
                            _3rdLevelEscalation = s._3rdLevelEscalation,
                            _3rdLevelEscalationDate = s._3rdLevelEscalationDate,
                            LocalizationType = s.LocalizationType
                        }).ToListAsync();

            return Ok(new PirPaginationDto
            {
                Pirs = templist,
                TotalCount = Total
            });
        }

        // GET: PIRs/Details/5
        [HttpGet("{id}", Name = "getPIR")]
        public async Task<ActionResult<PIR>> Details(int? id)
        {
            if (id == null || _context.PIR == null)
            {
                return NotFound();
            }

            var pIR = await _context.PIR
                .Include(e => e.Category)
                .Include(e => e.Company)
                .Include(e => e.Company.Flags)
                .Include(e => e.CompanyStaff)  
                .Include(e => e.Staff)
                .Include(e => e.MadeBy)
                .Include(e => e.Model)
                .Include(e => e.Resources)
                .Include(e => e.ShippingInformation)
                .Include(e => e.Supplier)
                .Include(e => e.Resources)
                .Include(e => e.Attachments)
                .Include(e => e.Documentation)
                .Include(e => e.RejectDocumentation)
                .Include(e => e.RANWarranty)
                .Include(e => e.Q3)
                .Include(e => e.Plan)
                .ThenInclude(e => e.InitialFile)
                .Include(e => e.FollowUpLogs)
                .Include(e => e.HistoryGroup)
                .Include(e => e.Ticket)
                .Include(e => e.Ticket.Attachments)
                .Include(e => e.Ticket.Evidence)
                .Include(e => e.Ticket.File4M)
                .Include(e => e.Transport)
                .Include(e => e.Supplier.Contacts)
                .Include(e => e.Parts)
                .ThenInclude(e => e.PartInfo)
                .Include(e => e.ColateralDamages)
                .ThenInclude(e => e.Part)
                .Include(e=>e.SupplierStaff)

                .FirstOrDefaultAsync(m => m.PIRID == id);
            if (pIR == null)
            {
                return NotFound();
            }

            return pIR;
        }
        
        [HttpGet("ControlNumber/{cnumber}")]
        public async Task<ActionResult<PIR>> GetByControlNumber(string? cnumber)
        {
            if (cnumber == null || _context.PIR == null)
            {
                return NotFound();
            }

            var pIR = await _context.PIR
                .Include(e => e.Category)
                .Include(e => e.Company)
                .Include(e => e.Company.Flags)
                .Include(e => e.CompanyStaff)  
                .Include(e => e.Staff)
                .Include(e => e.MadeBy)
                .Include(e => e.Model)
                .Include(e => e.Resources)
                .Include(e => e.ShippingInformation)
                .Include(e => e.Supplier)
                .Include(e => e.Resources)
                .Include(e => e.Attachments)
                .Include(e => e.Documentation)
                .Include(e => e.RejectDocumentation)
                .Include(e => e.RANWarranty)
                .Include(e => e.Q3)
                .Include(e => e.Plan)
                .ThenInclude(e => e.InitialFile)
                .Include(e => e.FollowUpLogs)
                .Include(e => e.HistoryGroup)
                .Include(e => e.Ticket)
                .Include(e => e.Transport)
                .Include(e => e.Supplier.Contacts)
                .Include(e => e.Parts)
                .ThenInclude(e => e.PartInfo)
                .Include(e => e.ColateralDamages)
                .ThenInclude(e => e.Part)
                .Include(e => e.SupplierStaff)
                .FirstOrDefaultAsync(m => m.ControlNumber == cnumber);
            if (pIR == null)
            {
                return NotFound();
            }

            return pIR;
        }

        [HttpGet("QR/{id}")]
        public async Task<ActionResult<string>> GenerateQRCode(int id)
        {
            var pir = await _context.PIR.Include(m => m.MadeBy).Include(e => e.Staff).Include(e => e.Supplier).Include(p=>p.Parts).ThenInclude(p=>p.PartInfo)
                .Include(m => m.Model).Include(d => d.Category).FirstOrDefaultAsync(p => p.PIRID == id);

            string PIRID = pir.PIRID != null ? pir.PIRID.ToString() : string.Empty;
            string date = pir.Date != null ? pir.Date.ToString("dd/MM/yyyy") : string.Empty;
            string madeby = pir.MadeBy != null ? pir.MadeBy.DisplayName : string.Empty;
            string staff = pir.Staff != null && pir.Staff.UserPrincipalName != null ? pir.Staff.DisplayName : string.Empty;
            string controlnumber = pir.ControlNumber != null ? pir.ControlNumber : string.Empty;
            string suppname = pir.Supplier != null ? pir.Supplier.SupplierName : string.Empty;
            string pnumber = (pir.Parts != null && pir.Parts.Count > 0) ? pir.Parts.FirstOrDefault().PartInfo.PartNumber : string.Empty;
            string pname = (pir.Parts != null && pir.Parts.Count > 0) ? pir.Parts.FirstOrDefault().PartInfo.PartDescription : string.Empty;
            string model = pir.Model != null ? pir.Model.Code : string.Empty;
            string defect = pir.Category != null ? pir.Category.Code : string.Empty;
            string NGparts = (pir.Parts != null && pir.Parts.Count > 0) ? pir.Parts.FirstOrDefault().Tally.Rejected.ToString() : string.Empty;
            string area = pir.Area != null ? pir.Area : string.Empty;

            string data = $"{{\"PIR ID\": \"{PIRID}\", \"Date\": \"{date}\", \"PIR_Created_By\": \"{madeby}\", \"Staff\": \"{staff}\", \"PIR_Number\": \"{controlnumber}\", \"Supplier_Name\": \"{suppname}\", \"Part_Number\": \"{pnumber}\", \"Part_Name\": \"{pname}\", \"Model\": \"{model}\", \"Defect\": \"{defect}\", \"Initial_Reject_Count\": \"{NGparts}\", \"Location\": \"{area}\"}}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20); // Ajusta el tamaño

            using (MemoryStream stream = new MemoryStream())
            {
                qrCodeImage.Save(stream, ImageFormat.Png);

                string  result = $"data:image/png;base64,{Convert.ToBase64String(stream.ToArray())}";
                return result;
            }
        }

        [HttpGet("TimingStatus")]
        public async Task<ActionResult<int>> GetTimingStatus(int pirId)
        {
            PIR pir = await _context.PIR.Include(e => e.FollowUpLogs).Include(e => e.Supplier).Include(p => p.Company).ThenInclude(p => p.Flags).FirstOrDefaultAsync(p => p.PIRID ==  pirId);
            AlertTimeLimit times = new AlertTimeLimit();
            int timingStatus = 0;

            switch (pir.FollowUpStatus)
            {
                case 0: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1); break;
                case 1: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 2: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == pir.Company.Flags.AlertID); break;
                case 3: 
                    if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                        times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 3);
                    else
                        times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 4); 
                    break;
                case 4:
                    switch (pir.ScrapAt)
                    {
                        case 3: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 16); break;
                        case 4: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 17); break;
                        case 5: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 18); break;
                        case 6: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 19); break;
                        case 7: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 20); break;
                        case 8: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 21); break;
                        case 9: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 22); break;
                    }
                    break;
                case 5: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 23); break;
                case 6: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 25); break;
                case 7: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 8: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1); break;
                case 10: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 24); break;
            }

            if ((DateTime.Now - pir.LastMoveDate).TotalHours <= times.OnTime) 
            {
                timingStatus = 1;
            }
            else if((DateTime.Now - pir.LastMoveDate).TotalHours > times.OnTime && (DateTime.Now - pir.LastMoveDate).TotalHours <= times.Overdue)
            {
                timingStatus = 2;
            }
            else
            {
                timingStatus = 3;
            }

            return timingStatus;
        }

        [HttpGet("PIR_History/{id}")]
        public async Task<ActionResult<List<PIR_ActionHistory>>> GetHistory(int id)
        {
            return await _context.PIR_ActionHistories.OrderByDescending(h => h.HistoryID).Where(a => a.Pir.PIRID == id).Include(a => a.Pir).Include(a => a.EditedBy).ThenInclude(t => t.UserType).ToListAsync();
        }

        [HttpGet("PIR_HistoryForSuppliers/{id}")]
        public async Task<ActionResult<List<PIR_ActionHistory>>> GetSuppliersPIR_History(int id)
        {
            List<PIR_ActionHistory> HistoryTenp = new List<PIR_ActionHistory>();
            List<PIR_ActionHistory> FinalHistory = new List<PIR_ActionHistory>();

            HistoryTenp = await _context.PIR_ActionHistories.Where(a => a.Pir.PIRID == id).Include(a => a.Pir).Include(a => a.EditedBy).ThenInclude(t => t.UserType).ToListAsync();

            foreach (PIR_ActionHistory history in HistoryTenp)
            {
                if (history.ActionType != 0 && history.ActionType != 1 && history.ActionType != 2 && history.ActionType != 9)
                {
                    FinalHistory.Add(history);
                }
            }

            return FinalHistory;
        }

        [HttpGet("ActionHistory/{id}", Name = "getAction")]
        public async Task<ActionResult<PIR_ActionHistory>> SingleAction(int? id)
        {
            if (id == null || _context.PIR_ActionHistories == null)
            {
                return NotFound();
            }

            var action = await _context.PIR_ActionHistories.FirstOrDefaultAsync(a => a.HistoryID == id);

            if (action == null)
            {
                return NotFound();
            }

            return action;
        }

        [HttpGet("LocalizationInformation/{pirid}", Name = "getLocInfo")]
        public async Task<ActionResult<LocalizationInformation>> GetLocalizationData(int pirid)
        {
            LocalizationInformation locinfo = await _context.LocalizationInformation.Where(l => l.IsActive == true).FirstOrDefaultAsync(l => l.PIRID == pirid);

            if (locinfo == null)
                return null;

            return locinfo;
        }

        [HttpPost("CreateLocalizationInformation")]
        public async Task<ActionResult> CreateLocalizationInformation(LocalizationInformation locinfo)
        {
            if (locinfo == null)
                return BadRequest();

            LocalizationInformation info = new LocalizationInformation {
                PIRID = locinfo.PIRID,
                Floor = locinfo.Floor,
                Shelf = locinfo.Shelf,
                Level = locinfo.Level,
                Box = locinfo.Box,
                TRP = locinfo.TRP
            };

            _context.Add(info);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("ActionHistory")]
        public async Task<ActionResult> CreateActionHistory(ActionHistoryDto Action)
        {
            PIR_ActionHistory _action = mapper.Map<PIR_ActionHistory>(Action);

            Users EditBy = new Users();
            PIR pir = new PIR();

            EditBy = await _context.Users.FirstOrDefaultAsync(u => u.UserID == Action.EditedByID);
            pir = await _context.PIR.FirstOrDefaultAsync(u => u.PIRID == Action.PirID);

            if (EditBy == null)
                return NotFound();

            _action = new PIR_ActionHistory
            {
                Pir = pir,
                EditedBy = EditBy,
                Type = Action.Type,
                ActionType = Action.ActionType,
                Message = Action.Message,
                Date = Action.Date
            };

            _context.Add(_action);
            await _context.SaveChangesAsync();
            return new CreatedAtRouteResult("getAction", new { id = _action.HistoryID }, _action);
        }

        [HttpPost]
        //[RequestFormLimits(ValueCountLimit = 2000)]
        //[Consumes("application/x-www-form-urlencoded")]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult<PIRCreatedDTO>> Create([FromForm] PostPirDataDto request)
        {

             string year;
             string consecutive = "";
             string LastCN = "";
             string LastCNyear = "";
             int LastCNInt = 0;

            List<ReviewedPartsDto> revieweds = System.Text.Json.JsonSerializer.Deserialize<List<ReviewedPartsDto>>(request.pir.PartsString);
            List<ColateralDamagesDto>? colateralDamages = new List<ColateralDamagesDto>();
            if (string.IsNullOrEmpty(request.pir.ColateralDamageString))
                colateralDamages = null;
            else
                colateralDamages = System.Text.Json.JsonSerializer.Deserialize<List<ColateralDamagesDto>>(request.pir.ColateralDamageString);
            List<FileUpload>? TicketAttachments = null;
            ResourceUri? TicketEvidence = null;
            
            AlertTimeLimit times = new AlertTimeLimit();
            times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1);

            PIR _pir = mapper.Map<PIR>(request.pir);

            _pir.Company = await _context.Companies.Include(c => c.Flags).FirstOrDefaultAsync(c => c.CompanyID == request.pir.CompanyID);
            _pir.CompanyStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.CompanyStaffUserID);
            _pir.SupplierStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.SupplierStaffUserID);
            _pir.MadeBy = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.MadeByUserID);
            _pir.Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            _pir.Model = await _context.VehicleModels.FirstOrDefaultAsync(m => m.ModelID == request.pir.ModelID);
            _pir.Category = await _context.DefectsCategories.FirstOrDefaultAsync(d => d.DefectID == request.pir.CategoryID);
            _pir.Supplier = await _context.Suppliers.FirstOrDefaultAsync(d => d.SupplierID == request.pir.SupplierID);
            _pir.LastMoveDate = DateTime.Now;
            _pir.LimitDate = _pir.LastMoveDate.AddHours(3);
            _pir.OutOfLimitNotified = false;
            _pir.FollowUpStatus = 0;

            _pir.Ticket = null;

            if (request.pir.TicketID != null)
            {
                _pir.Ticket = await _context.NGTickets.FirstOrDefaultAsync(p=>p.TicketID == request.pir.TicketID);
                if (request.pir.TicketAttachments != null)
                {
                    TicketAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FileUpload>?>(request.pir.TicketAttachments);
                }
                if (request.pir.TicketEvidence != null)
                {
                    TicketEvidence = Newtonsoft.Json.JsonConvert.DeserializeObject<ResourceUri?>(request.pir.TicketEvidence);
                }
            }

            if (request.pir.ScrapAt != 1)
            {
                _pir.ShippingInformation = null;
            }

            year = request.pir.Date.ToString("yy");

            if (request.pir.Status != 3) {
                if (_context.PIR.Include(p=>p.Company).Where(p => p.Status != 3 && p.ControlNumber.Substring(2, 2).Contains(year) && p.IsActive == true).Count() != 0)
                {
                    LastCN = LastCN + _context.PIR.Where(p => p.ControlNumber.Length > 6 && p.ControlNumber.Substring(2, 2).Contains(year) && p.Status != 3 && p.IsActive==true).OrderBy(p => p.ControlNumber.Substring(7, 4)).Last().ControlNumber;

                    if (LastCN != "")
                    {
                        string[] LastConsecutive = LastCN.Split("-");
                        //LastConsecutive = LastCN.Substring(6, 9);
                        LastCNInt = Int32.Parse(LastConsecutive[1]);
                        LastCNInt++;
                        consecutive = "-" + LastCNInt.ToString().PadLeft(4, '0');
                    }
                    else
                    {
                        consecutive = "-0001";
                    }
                }
                else
                {
                    consecutive = "-0001";
                }
            }
            else
            {
                if (_context.PIR.Where(p => p.Status == 3 && p.IsActive == true).Any())
                {
                    string lastConsecutive = _context.PIR.OrderBy(p => p.ControlNumber).LastOrDefault(p => p.Status == 3 && p.IsActive==true).ControlNumber.Split("_Draft")[1];
                    int lsCn = Int32.Parse(lastConsecutive);
                    lsCn++;
                    consecutive = "_Draft" + (lsCn);
                }
                else
                {
                    consecutive = "_Draft1";
                }
            }

            _pir.ControlNumber = request.pir.ControlNumber + consecutive;

            string dbPath = "";
            string basePath = "";

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                string directory = System.IO.Path.Combine("Resources", _pir.ControlNumber);
                dbPath = $"{http.BaseAddress.OriginalString}Resources/{_pir.ControlNumber}";
                basePath = Path.Combine("wwwroot", directory);
            }
            else
            {
                string path = Path.Combine(_appSettings.FilePath, "Resources");
                string directory = Path.Combine(path, _pir.ControlNumber);
                string host = Request.Host.ToString();
                string protocol = Request.IsHttps ? "https://" : "http://";
                dbPath = $"{path}/{_pir.ControlNumber}";
                basePath = Path.Combine(path, _pir.ControlNumber);
            }

            #region Local
            //string path = Path.Combine(_appSettings.FilePath, "Resources");
            //string directory = Path.Combine(path, _pir.ControlNumber);
            //string host = Request.Host.ToString();
            //string protocol = Request.IsHttps ? "https://" : "http://";
            //string dbPath = $"{path}/{_pir.ControlNumber}";
            //string basePath = Path.Combine(path, _pir.ControlNumber);
            #endregion
            #region remote
            //string directory = System.IO.Path.Combine("Resources", _pir.ControlNumber);
            //string dbPath = $"{http.BaseAddress.OriginalString}Resources/{_pir.ControlNumber}";
            //string basePath = Path.Combine("wwwroot", directory);
            #endregion

            foreach (var item in revieweds)
            {
                var part = new ReviewedParts();
                part = mapper.Map<ReviewedParts>(item);
                part.PartInfo = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                _pir.Parts.Add(part);
            }

            if (colateralDamages != null && colateralDamages.Count > 0)
                foreach (var item in colateralDamages)
                {
                    var damaged = new ColateralDamage();
                    damaged = mapper.Map<ColateralDamage>(item);
                    damaged.Part = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                    _pir.ColateralDamages.Add(damaged);
                }

            if (!_appSettings.Enviroment.IsSuppliersTarget) 
            {
                try
                {
                    if (!Directory.Exists(basePath))
                        Directory.CreateDirectory(basePath);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                    // handle them here
                }
            }

            #region local
            //try
            //{
            //    if (!Directory.Exists(basePath))
            //        Directory.CreateDirectory(basePath);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
            //    // handle them here
            //}
            #endregion

            if (request.Files != null)
            {
                foreach (var file in request.Files)
                {
                    string dbFilePath = System.IO.Path.Combine(dbPath, file.FileName);

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        using var content = new MultipartFormDataContent();
                        var fileContent = new StreamContent(file.OpenReadStream());
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                        content.Add(content: new StringContent(basePath), name: "dir");
                        content.Add(
                            content: fileContent,
                            name: "file",
                            fileName: file.FileName
                        );

                        var response = await http.PostAsync("ServerFiles/Save", content);
                        if (!response.IsSuccessStatusCode)
                        {
                            return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading files");
                        }
                    }
                    else
                    {
                        string filePath = System.IO.Path.Combine(basePath, file.FileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(fileStream);
                        }
                    }

                    #region local
                    //string filePath = System.IO.Path.Combine(basePath, file.FileName);
                    //using (var fileStream = new FileStream(filePath, FileMode.Create))
                    //{
                    //    file.CopyTo(fileStream);
                    //}
                    #endregion

                    #region remote
                    //using var content = new MultipartFormDataContent();
                    //var fileContent = new StreamContent(file.OpenReadStream());
                    //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    //content.Add(content: new StringContent(basePath), name: "dir");
                    //content.Add(
                    //    content: fileContent,
                    //    name: "file",
                    //    fileName: file.FileName
                    //);

                    //var response = await http.PostAsync("ServerFiles/Save", content);
                    //if (!response.IsSuccessStatusCode)
                    //{
                    //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading files");
                    //}
                    #endregion

                    string contentType = "";
                    if (file.ContentType.StartsWith("image/"))
                    {
                        contentType = "img";
                    }
                    else if (file.ContentType.StartsWith("video/"))
                    {
                        contentType = "vdo";
                    }
                    _pir.Resources.Add(new ResourceUri { Uri = dbFilePath, type = contentType, Name = file.FileName });
                }
            }

            if(request.Azurefiles != null)
            {
                foreach (var file in request.Azurefiles)
                {
                    _pir.Resources.Add(new ResourceUri { type = "vdo", Name = file });
                }
            }
            if (TicketEvidence != null)
            {
                var Evid = _context.ResourceUris.FirstOrDefault(p=>p.Id == TicketEvidence.Id);
                _pir.Resources.Add(Evid);
            }

            if (TicketAttachments != null && TicketAttachments.Any())
            {
                var Att = _context.FileUpload.Where(p=> TicketAttachments.Contains(p)).ToList();
                _pir.Attachments.AddRange(Att);
            }

            _pir.FollowUpLogs = new List<PIRFollowUpLogs>();

            PIRFollowUpLogs newLog = new PIRFollowUpLogs
            {
                FollowUpStatus = _pir.FollowUpStatus,
                InitialDate = _pir.LastMoveDate,
                EndDate = null,
                TimeStatus = 1
            };
            _pir.FollowUpLogs.Add(newLog);


            _context.PIR.Add(_pir);
            

            _context.Add(new PIR_ActionHistory
            {
                Pir = _pir,
                EditedBy = _pir.MadeBy,
                Type = 0,
                ActionType = 0,
                Message = "",
                Date = _pir.Date
            });

            await _context.SaveChangesAsync();



            var createdPIRResponse = new PIRCreatedDTO
            {
                PIRID = _pir.PIRID,
                ControlNumber = _pir.ControlNumber
            };
            return createdPIRResponse;
        }

        [HttpPut("UpdateAzureFilesReferences")]
        public async Task<ActionResult<bool>> UpdateAzureFilesReferences([FromBody] AzureFilesRelationDTO relation)
        {
            PIR pir = await _context.PIR.Include(p => p.Resources).FirstOrDefaultAsync(p => p.PIRID == relation.pirId);

            if (pir == null)
                return NotFound("PIR not found");

            foreach (var file in relation.azureFiles)
            {
                pir.Resources.Add(new ResourceUri { type = "vdo", Name = file });
            }

            await _context.SaveChangesAsync();
            return Ok(true);
        }

        [HttpPut]
        //[RequestFormLimits(ValueCountLimit = 2000, Order = 1)]
        //[Consumes("application/x-www-form-urlencoded")]
        public async Task<ActionResult> Put([FromForm] PostPirDataDto request)
        {
            List<ReviewedPartsDto> revieweds = System.Text.Json.JsonSerializer.Deserialize<List<ReviewedPartsDto>>(request.pir.PartsString);

            PIR pir = await _context.PIR.Include(p => p.Resources)
                                        .Include(p => p.Parts).ThenInclude(p => p.PartInfo)
                                        .Include(p => p.ColateralDamages).ThenInclude(p => p.Part)
                                        .FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            List<ColateralDamagesDto>? colateralDamages = new List<ColateralDamagesDto>();
            if (request.pir.ColateralDamageString == "null")
                pir.ColateralDamages = null;
            else
                if (string.IsNullOrEmpty(request.pir.ColateralDamageString))
                    colateralDamages = null;
                else
                    colateralDamages = System.Text.Json.JsonSerializer.Deserialize<List<ColateralDamagesDto>>(request.pir.ColateralDamageString);
          
            pir.PreviousPIR = request.pir.PreviousPIR;
            pir.TotalTally = mapper.Map<PartsTally>(request.pir.TotalTally);
            pir.InspectionTime = request.pir.InspectionTime;
            pir.ReworkTime = request.pir.ReworkTime;
            pir.ProductionShutdown = request.pir.ProductionShutdown;
            pir.AdministrativeCharge = request.pir.AdministrativeCharge;
            pir.DefectDescription = request.pir.DefectDescription;
            pir.Area = request.pir.Area;
            pir.ScrapAt = request.pir.ScrapAt;
            pir.Judgement = request.pir.Judgement;
            pir.LastMoveDate = DateTime.Now;

            string oldDir = string.Empty;

            if (request.pir.Status != 3 && request.pir.ControlNumber.IndexOf("_Draft") > -1)
            {
                string year;
                string consecutive = "";
                string LastCN = "";
                string LastCNyear = "";
                int LastCNInt = 0;

                year = request.pir.Date.ToString("yy");

                if (request.pir.Status != 3) 
                {
                    if (_context.PIR.Where(p => p.Status != 3 && p.ControlNumber.Substring(2, 2).Contains(year) && p.IsActive == true).Count() != 0)
                    {
                        var tempPIR = _context.PIR.Where(p => p.ControlNumber.Length > 6 && p.ControlNumber.Substring(2, 2).Contains(year) && p.Status != 3 && p.IsActive==true).OrderBy(p => p.ControlNumber.Substring(7, 4)).Last();
                        LastCN = LastCN + tempPIR.ControlNumber;
                        if (LastCN != "")
                        {
                            string[] LastConsecutive = LastCN.Split("-");
                            //LastConsecutive = LastCN.Substring(6, 9);
                            LastCNInt = Int32.Parse(LastConsecutive[1]);
                            LastCNInt++;
                            consecutive = "-" + LastCNInt.ToString().PadLeft(4, '0');
                        }
                        else
                        {
                            consecutive = "-0001";
                        }
                    }
                    else
                    {
                        consecutive = "-0001";
                    }
                }

                oldDir = Path.Combine(_appSettings.FilePath, "Resources",pir.ControlNumber);

                pir.Status = request.pir.Status;
                pir.ControlNumber = request.pir.ControlNumber.Split("_")[0] + consecutive;

            }
            else
            {
                pir.Status = request.pir.Status;
            }

            //var tp = pir.Parts;
            //var tr = pir.Resources;
            //var tid = pir.PIRID;

            //pir = mapper.Map<PIR>(request.pir);

            //pir.Parts = tp; pir.Resources = tr; pir.PIRID = tid;

            string dbPath = "";
            string basePath = "";

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                string directory = System.IO.Path.Combine("Resources", pir.ControlNumber);
                dbPath = $"{http.BaseAddress.OriginalString}Resources/{pir.ControlNumber}";
                basePath = Path.Combine("wwwroot", directory);
                if (!string.IsNullOrEmpty(oldDir))
                {
                    var content = new MultipartFormDataContent();
                    content.Add(content: new StringContent(oldDir), name: "old");
                    content.Add(content: new StringContent(basePath), name: "nw");
                    foreach (var item in pir.Resources)
                    {
                        pir.Resources.Where(p => p.Id == item.Id).FirstOrDefault().Uri = Path.Combine(dbPath, item.Name);
                        content.Add(content: new StringContent(item.Name), name: "names");
                    }

                    var response = await http.PostAsync("ServerFiles/Move", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem moving existing files");
                    }
                }
            }
            else
            {
                string path = System.IO.Path.Combine(_appSettings.FilePath, "Resources");
                string directory = System.IO.Path.Combine(path, pir.ControlNumber);
                string host = Request.Host.ToString();
                string protocol = Request.IsHttps ? "https://" : "http://";
                dbPath = $"{path}/{pir.ControlNumber}";
                basePath = System.IO.Path.Combine(path, pir.ControlNumber);
                if (!string.IsNullOrEmpty(oldDir))
                {
                    //oldDir = Path.Combine(_environment.ContentRootPath, oldDir);
                    try
                    {
                        if (!Directory.Exists(basePath))
                            Directory.CreateDirectory(basePath);
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, ex);
                        // handle them here
                    }
                    foreach (var item in pir.Resources)
                    {
                        if(item.type != "vdo")
                            System.IO.File.Move(Path.Combine(oldDir, item.Name), Path.Combine(basePath, item.Name));
                    }
                    Directory.Delete(oldDir);
                }
            }

            #region Local
            //string path = System.IO.Path.Combine(_appSettings.FilePath, "Resources");
            //string directory = System.IO.Path.Combine(path, pir.ControlNumber);
            //string host = Request.Host.ToString();
            //string protocol = Request.IsHttps ? "https://" : "http://";
            //string dbPath = $"{path}/{pir.ControlNumber}";
            //string basePath = System.IO.Path.Combine(path, pir.ControlNumber);
            //if (!string.IsNullOrEmpty(oldDir))
            //{
            //    //oldDir = Path.Combine(_environment.ContentRootPath, oldDir);
            //    try
            //    {
            //        if (!Directory.Exists(basePath))
            //            Directory.CreateDirectory(basePath);
            //    }
            //    catch (Exception ex)
            //    {
            //        return StatusCode(StatusCodes.Status500InternalServerError, ex);
            //        // handle them here
            //    }
            //    foreach (var item in pir.Resources)
            //    {
            //        System.IO.File.Move(Path.Combine(oldDir, item.Name), Path.Combine(basePath, item.Name));
            //    }
            //    Directory.Delete(oldDir);
            //}
            #endregion
            #region remote
            //string directory = System.IO.Path.Combine("Resources", pir.ControlNumber);
            //string dbPath = $"{http.BaseAddress.OriginalString}Resources/{pir.ControlNumber}";
            //string basePath = Path.Combine("wwwroot", directory);
            //if (!string.IsNullOrEmpty(oldDir))
            //{
            //    var content = new MultipartFormDataContent();
            //    content.Add(content: new StringContent(oldDir), name: "old");
            //    content.Add(content: new StringContent(basePath), name: "nw");
            //    foreach (var item in pir.Resources)
            //    {
            //        pir.Resources.Where(p => p.Id == item.Id).FirstOrDefault().Uri = Path.Combine(dbPath, item.Name);
            //        content.Add(content: new StringContent(item.Name), name: "names");
            //    }

            //    var response = await http.PostAsync("ServerFiles/Move", content);
            //    if (!response.IsSuccessStatusCode)
            //    {
            //        return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem moving existing files");
            //    }
            //}
            #endregion

            pir.Company = await _context.Companies.Include(c => c.Flags).FirstOrDefaultAsync(c => c.CompanyID == request.pir.CompanyID);
            pir.CompanyStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.CompanyStaffUserID);
            pir.SupplierStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.SupplierStaffUserID);
            pir.MadeBy = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.MadeByUserID);
            pir.Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            pir.Model = await _context.VehicleModels.FirstOrDefaultAsync(m => m.ModelID == request.pir.ModelID);
            pir.Category = await _context.DefectsCategories.FirstOrDefaultAsync(d => d.DefectID == request.pir.CategoryID);
            if (request.pir.ScrapAt != 1)
            {
                //in the future if the option is changed from scrap at supplier to scrap at compas 
                //Add the necessary steps to remove the relation
                pir.ShippingInformation = null;
            }
            else
            {
                pir.ShippingInformation = mapper.Map<OverseasSupplierInformation>(request.pir.ShippingInformation);
            }

            if (revieweds != null)
            {
                _context.ReviewedParts.RemoveRange(pir.Parts);
                pir.Parts.Clear();
                await _context.SaveChangesAsync();

                foreach (var item in revieweds)
                {
                    var part = mapper.Map<ReviewedParts>(item);
                    part.PartInfo = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                    pir.Parts.Add(part);
                }

                foreach (var item in pir.Parts)
                {
                    if (revieweds.FirstOrDefault(p => p.PartID == item.PartInfo.PartID) == null)
                    {
                        pir.Parts.Remove(item);
                    }
                }

                await _context.SaveChangesAsync();
            }

            if(pir.ColateralDamages != null)
                foreach (var part in pir.ColateralDamages)
                {
                    ColateralDamage tempDamage = await _context.ColateralDamages.FirstOrDefaultAsync(p => p.ColateralDamageID == part.ColateralDamageID);
                    if (tempDamage != null)
                        _context.ColateralDamages.Remove(tempDamage);
                }

            pir.ColateralDamages = new List<ColateralDamage>();

            if (colateralDamages != null && colateralDamages.Count > 0)
                foreach (var item in colateralDamages)
                {
                    var damaged = new ColateralDamage();
                    damaged = mapper.Map<ColateralDamage>(item);
                    damaged.Part = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                    
                    pir.ColateralDamages.Add(damaged);
                }

            List<int>? OldFiles = new List<int>();

            if (string.IsNullOrEmpty(request.pir.OldFileIDs))
            {
                pir.Resources.Clear();
            }
            else
            {
                OldFiles = request.pir.OldFileIDs.Split(',').Select(int.Parse).ToList();
                List<ResourceUri> listCopy = pir.Resources.ToList();
                foreach (var item in listCopy)
                {
                    if (!OldFiles.Contains(item.Id))
                    {
                        pir.Resources.Remove(item);
                    }
                }
            }

            if (pir.Resources != null)
                foreach(var file in pir.Resources)
                {
                    file.Uri = System.IO.Path.Combine(dbPath, file.Name);
                }

            if (request.Azurefiles != null)
            {
                foreach (var file in request.Azurefiles)
                {
                    if (!pir.Resources.Any(r => r.Name == file))
                    {
                        pir.Resources.Add(new ResourceUri { type = "vdo", Name = file });
                    }
                }
            }
            if (request.Files != null)
            {
                if (!_appSettings.Enviroment.IsSuppliersTarget)
                {
                    try
                    {
                        if (!Directory.Exists(basePath))
                            Directory.CreateDirectory(basePath);
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, ex);
                        // handle them here
                    }
                }

                #region local
                //try
                //{
                //    if (!Directory.Exists(basePath))
                //        Directory.CreateDirectory(basePath);
                //}
                //catch (Exception ex)
                //{
                //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                //    // handle them here
                //}
                #endregion

                foreach (var file in request.Files)
                {
                    string dbFilePath = System.IO.Path.Combine(dbPath, file.FileName);

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        using var content = new MultipartFormDataContent();
                        var fileContent = new StreamContent(file.OpenReadStream());
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                        content.Add(content: new StringContent(basePath), name: "dir");
                        content.Add(
                            content: fileContent,
                            name: "file",
                            fileName: file.FileName
                        );

                        var response = await http.PostAsync("ServerFiles/Save", content);
                        if (!response.IsSuccessStatusCode)
                        {
                            return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading files");
                        }
                    }
                    else
                    {
                        string filePath = System.IO.Path.Combine(basePath, file.FileName);
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(fileStream);
                        }
                    }

                    #region local
                    //string filePath = System.IO.Path.Combine(basePath, file.FileName);
                    //using (var fileStream = new FileStream(filePath, FileMode.Create))
                    //{
                    //    file.CopyTo(fileStream);
                    //}
                    #endregion

                    #region remote
                    //using var content = new MultipartFormDataContent();
                    //var fileContent = new StreamContent(file.OpenReadStream());
                    //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    //content.Add(content: new StringContent(basePath), name: "dir");
                    //content.Add(
                    //    content: fileContent,
                    //    name: "file",
                    //    fileName: file.FileName
                    //);

                    //var response = await http.PostAsync("ServerFiles/Save", content);
                    //if (!response.IsSuccessStatusCode)
                    //{
                    //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading files");
                    //}
                    #endregion

                    string contentType = "";
                    if (file.ContentType.StartsWith("image/"))
                    {
                        contentType = "img";
                    }
                    else if (file.ContentType.StartsWith("video/"))
                    {
                        contentType = "vdo";
                    }
                    pir.Resources.Add(new ResourceUri { Uri = dbFilePath, type = contentType, Name = file.FileName });
                }
            }

            //PIR_EditionHistory historyEntry = new PIR_EditionHistory { Pir = pir, EditedBy };
            //if(pir.FollowUpStatus != 3)
            //{
            //    _context.Add(new PIR_ActionHistory
            //    {
            //        Pir = pir,
            //        EditedBy = pir.MadeBy,
            //        Type = 0,
            //        ActionType = 1,
            //        Message = "",
            //        Date = DateTime.Now
            //    });
            //}

            _context.PIR.Entry(pir).State = EntityState.Modified;
            //_context.Update(pir);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("UpdateLocalizationInformation")]
        public async Task<ActionResult> UpdateLocalizationInformation(LocalizationInformation locinfo)
        {
            if (locinfo == null)
                return BadRequest();

            LocalizationInformation info = new LocalizationInformation
            {
                ID = locinfo.ID,
                PIRID = locinfo.PIRID,
                Floor = locinfo.Floor,
                Shelf = locinfo.Shelf,
                Level = locinfo.Level,
                Box = locinfo.Box,
                TRP = locinfo.TRP
            };

            _context.Entry(info).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [EnableCors]
        [HttpPatch]
        public async Task<ActionResult> ChangeState(PatchPirState request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            pir.Status = request.state;
            if ((request.state == 1 || request.state == 2) && !string.IsNullOrEmpty(request.CtrlNmbr))
            {
                pir.PreviousPIR = request.CtrlNmbr;
            }

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch("AddPIRDocumentationComments")]
        public async Task<ActionResult> AddPIRDocumentationComments([FromQuery] string comment, [FromQuery] int PIRID)
        {
            try
            {
                if (PIRID <= 0)
                {
                    return BadRequest("PIRID is invalid");
                }

                var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == PIRID);

                if (pir == null)
                {
                    return NotFound("PIR not found");
                }

                if (string.IsNullOrEmpty(comment))
                {
                    return BadRequest("Comment is empty");
                }

                pir.DocumentationComments = comment;

                _context.Entry(pir).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPatch("AddPIRTransportistPartsSendComments")]
        public async Task<ActionResult> AddPIRTransportistPartsSendComments([FromQuery] string comment, [FromQuery] int PIRID)
        {
            try
            {
                if (PIRID <= 0)
                {
                    return BadRequest("PIRID is invalid");
                }

                var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == PIRID);

                if (pir == null)
                {
                    return NotFound("PIR not found");
                }

                if (string.IsNullOrEmpty(comment))
                {
                    return BadRequest("Comment is empty");
                }

                pir.Transport.AdditionalComments = comment;

                _context.Entry(pir).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [EnableCors]
        [HttpPatch("SetLocalizationType")]
        public async Task<ActionResult> SetLocalizationType(int PIRID, int locType)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == PIRID);

            if(pir == null) 
                return NotFound();

            pir.LocalizationType = locType;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [EnableCors]
        [HttpPatch("ShippingInfo")]
        public async Task<ActionResult> AddShippingInformation(OverseasSupplierInformationDto request)
        {
            var pir = await _context.PIR.Include(p => p.ShippingInformation).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            if(pir.ShippingInformation == null) 
            {
                pir.ShippingInformation = new OverseasSupplierInformation();
            }

            pir.ShippingInformation.SupplierName = request.SupplierName;
            pir.ShippingInformation.TaxID = request.TaxID;
            pir.ShippingInformation.Adress = request.Adress;
            pir.ShippingInformation.FedexAccount = request.FedexAccount;
            pir.ShippingInformation.NameOfResponsible = request.NameOfResponsible;
            pir.ShippingInformation.Email = request.Email;
            pir.ShippingInformation.Phone = request.Phone;
            pir.ShippingInformation.PackInstructions = request.PackInstructions;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch("AddColateralDamages")]
        public async Task<ActionResult> AddColateralDammages(ColateralDamageDto request)
        {
            var pir = await _context.PIR.Include(p => p.ColateralDamages).ThenInclude(c => c.Part).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            if (pir.ColateralDamages == null)
            {
                pir.ColateralDamages = new List<ColateralDamage>();
            }

            foreach(var damage in request.ColateralDamages)
            {
                pir.ColateralDamages.Add(damage);
            }

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch("UpdateColateralDamage")]
        public async Task<ActionResult> UpdateColateralDammage(ColateralDamageDto request)
        {
            var pir = await _context.PIR.Include(p => p.ColateralDamages).ThenInclude(c => c.Part).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            if (pir.ColateralDamages == null)
            {
                return BadRequest();
            }

            List<ColateralDamage> damagesNew = new List<ColateralDamage>();

            foreach (var damage in request.ColateralDamages)
            {
                damagesNew.Add(damage);
            }

            pir.ColateralDamages = damagesNew;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [EnableCors]
        [HttpPatch("TransportInfo")]
        public async Task<ActionResult> AddTransportInformation(TransporInfoDto request)
        {
            var pir = await _context.PIR.Include(p => p.Transport).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            if (pir.Transport == null)
            {
                pir.Transport = new Transport();
            }

            pir.Transport.TransportNumber = request.TransportNumber;
            pir.Transport.TransportistName = request.TransportistName;
            pir.Transport.ContainerNumber = request.ContainerNumber;
            pir.Transport.TransportistLine = request.TransportistLine;
            pir.Transport.AdditionalComments = request.AdditionalComments;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch("RelatePIR")]
        public async Task<ActionResult> MakeRelation(AddRelation request)
        {
            var pir = await _context.PIR.Include(p => p.Ticket).FirstOrDefaultAsync(p => p.PIRID == request.PirID);
            var ticket = await _context.NGTickets.Include(p => p.PIR).FirstOrDefaultAsync(p => p.TicketID == request.TicketID);
            if (pir.Ticket == null)
            {
                pir.Ticket = new NGTicket();
            }
            if(ticket.PIR == null)
            {
                ticket.PIR = new PIR();
            }
            pir.Ticket = ticket; 
            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            ticket.PIR = pir;
            _context.Entry(ticket).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch("UpdateScrapType")]
        public async Task<ActionResult> UpdateScrapType(PatchScrapType request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            if (pir == null)
                return NotFound();

            pir.ScrapAt = request.Scrap;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [EnableCors]
        [HttpPatch("FollowUpStatus")]
        public async Task<ActionResult> ChangeFollowUpStatus(PatchPirState request)
        {
            PIR pir = await _context.PIR.Include(p => p.FollowUpLogs).Include(p => p.HistoryGroup).Include(p => p.Supplier).Include(p => p.Company).ThenInclude(c => c.Flags).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            if (pir.FollowUpStatus != request.actualStatus)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "The PIR process had already change.",
                    CurrentStatus = pir.FollowUpStatus
                });
            };

            PIRFollowUpLogs? log = null;

            if (pir.FollowUpLogs != null)
            {
                log = pir.FollowUpLogs.LastOrDefault(f => f.FollowUpStatus == pir.FollowUpStatus);
            }
            else
            {
                pir.FollowUpLogs = new List<PIRFollowUpLogs>();
            }

            if (log != null)
            {
                log.EndDate = DateTime.Now;
            }
            else
            {
                log = new PIRFollowUpLogs
                {
                    FollowUpStatus = pir.FollowUpStatus,
                    InitialDate = pir.LastMoveDate,
                    EndDate = DateTime.Now
                };
                pir.FollowUpLogs.Add(log);
            }
            ActionResult<int> actionResult = await GetTimingStatus(pir.PIRID);
            log.TimeStatus = actionResult.Value;

            pir.FollowUpStatus = request.state;

            if(pir.FollowUpStatus == 11)
                pir.CloseType = request.closeType;

            if (pir.HistoryGroup == null)
            {
                pir.HistoryGroup = new List<Users>();
            }
            pir.HistoryGroup.Add(await _context.Users.Where(u => u.UserID == request.UserID).FirstOrDefaultAsync());
            pir.LastMoveDate = DateTime.Now;

            PIRFollowUpLogs newLog = new PIRFollowUpLogs
            {
                FollowUpStatus = pir.FollowUpStatus,
                InitialDate = pir.LastMoveDate,
                EndDate = null,
                TimeStatus = 1
            };
            pir.FollowUpLogs.Add(newLog);

            AlertTimeLimit? times = null;

            switch (pir.FollowUpStatus)
            {
                case 0: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1); break;
                case 1: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 2: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == pir.Company.Flags.AlertID); break;
                case 3:
                    if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                        times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 3);
                    else
                        times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 4);
                    break;
                case 4:
                    switch (pir.ScrapAt)
                    {
                        case 3: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 16); break;
                        case 4: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 17); break;
                        case 5: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 18); break;
                        case 6: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 19); break;
                        case 7: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 20); break;
                        case 8: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 21); break;
                        case 9: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 22); break;
                    }
                    break;
                case 5: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 23); break;
                case 6: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 25); break;
                case 7: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 8: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1); break;
                case 10: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 24); break;
            }
            if(times != null)
            {
                pir.LimitDate = pir.LastMoveDate.AddHours((double)times.OnTime);
                pir.OutOfLimitNotified = false;
            }
            else
            {
                pir.OutOfLimitNotified = true;
            }
            pir.OutOfLimitNotified = false;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            if(pir.FollowUpStatus == 3)
            {
                //Lamar al Task sin await para que retorne una respuesta en paralelo a la ejecucuon del webSocket
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _webSocketTriggerService.TriggerAsync(pir.ControlNumber);
                    }
                    catch (Exception ex)
                    {
                        // Log de errores
                        Console.WriteLine(ex);
                    }
                });

                // El cliente recibe la respuesta inmediatamente
                return Ok(new { message = "Proceso disparado en segundo plano" });
            }
            
            return Ok();
        }

        [EnableCors]
        [HttpPatch("LimitDate")]
        public async Task<ActionResult> ChangeLimitDate(PatchLimitDate request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            DateTime newDate = DateTime.Today;
            pir.LimitDate = newDate.AddDays(request.addDays);
            pir.OutOfLimitNotified = false;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch("LimitDate/Notified")]
        [EnableCors]
        public async Task<ActionResult> Notified(PatchIfNotified request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);

            pir.OutOfLimitNotified = request.state;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch("3rdLevelEscalation")]
        [EnableCors]
        public async Task<ActionResult> Set3rdLevelEscalation(Patch3rdLevelEscalation request)
        {
            var _pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            var usr = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.UserID);

            _pir._3rdLevelEscalation = request.state;
            _pir._3rdLevelEscalationDate = DateTime.Now;

            _context.Entry(_pir).State = EntityState.Modified;

            _context.Add(new PIR_ActionHistory
            {
                Pir = _pir,
                EditedBy = usr,
                Type = 12,
                ActionType = 0,
                Message = "The PIR was set in 3rd Level Escalation",
                Date = _pir._3rdLevelEscalationDate
            }) ;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch("ChangeStaff")]
        [EnableCors]
        public async Task<ActionResult> ChangeStaff(ChangeStaffDto request)
        {
            var _pir = await _context.PIR.Include(u => u.Staff).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            var prevUser = await _context.Users.FirstOrDefaultAsync(u => u.UserID == _pir.Staff.UserID);
            var usr = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.UserID);
            var author = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.Author);

            _pir.Staff = usr;

            _context.Entry(_pir).State = EntityState.Modified;

            //Creae a History action
            _context.Add(new PIR_ActionHistory
            {
                Pir = _pir,
                EditedBy = author,
                Type = 0,
                ActionType = 14,
                Message = $"The staff {prevUser.DisplayName} was changed to {usr.DisplayName}",
                Date = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch("ChangeSupplierStaff")]
        [EnableCors]
        public async Task<ActionResult> ChangeSupplierStaff(ChangeStaffDto request)
        {
            var _pir = await _context.PIR.Include(u => u.SupplierStaff).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            if (_pir.SupplierStaff == null)
                _pir.SupplierStaff = new Users();
            var prevUser = await _context.Users.FirstOrDefaultAsync(u => u.UserID == _pir.SupplierStaff.UserID);
            var usr = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.UserID);
            var author = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.Author);

            _pir.SupplierStaff = usr;

            string message = "";
            if (prevUser == null || prevUser.UserID == 0)
                message = "The supplier staff was changed to " + usr.DisplayName;
            else
                message = $"The staff {prevUser.DisplayName} was changed to {usr.DisplayName}";

            _context.Entry(_pir).State = EntityState.Modified;

            //Creae a History action
            _context.Add(new PIR_ActionHistory
            {
                Pir = _pir,
                EditedBy = author,
                Type = 0,
                ActionType = 14,
                Message = message,
                Date = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok();
        }

        [EnableCors]
        [HttpPatch("PartsReturn")]
        public async Task<ActionResult> PartsReturn(PatchPartsReturn request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            pir.ScrapAt = request.state;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok();
        }

        //// GET: PIRs/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null || _context.PIR == null)
        //    {
        //        return NotFound();
        //    }

        //    var pIR = await _context.PIR.FindAsync(id);
        //    if (pIR == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(pIR);
        //}

        [HttpPost("{pirId}/evidence/remove")]
        public async Task<ActionResult<int>> RemoveEvidence(int pirId, [FromBody] int fileUploadId)
        {

            PIR pir = await _context.PIR.Where(p => p.PIRID == pirId).FirstOrDefaultAsync();
            FileUpload file = await _context.FileUpload.Where(f => f.FileUploadId == fileUploadId).FirstOrDefaultAsync();

            if (pir == null)
            {
                return NotFound("No PIR Exists");
            }

            pir.Attachments.Remove(file);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("{pirId}/documentation/remove")]
        public async Task<ActionResult<int>> RemoveDocumentation(int pirId, [FromBody] int fileUploadId)
        {

            PIR pir = await _context.PIR.Where(p => p.PIRID == pirId).FirstOrDefaultAsync();
            FileUpload file = await _context.FileUpload.Where(f => f.FileUploadId == fileUploadId).FirstOrDefaultAsync();

            if (pir == null)
            {
                return NotFound("No PIR Exists");
            }

            pir.Documentation.Remove(file);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("{pirId}/supplierdocumentation/remove/{type}")]
        public async Task<ActionResult<int>> RemoveSupplierDocumentation(int pirId, int type, [FromBody] int fileUploadId)
        {

            PIR pir = await _context.PIR.Where(p => p.PIRID == pirId).FirstOrDefaultAsync();
            FileUpload file = await _context.FileUpload.Where(f => f.FileUploadId == fileUploadId).FirstOrDefaultAsync();

            if (pir == null)
            {
                return NotFound("No PIR Exists");
            }

            switch (type)
            {
                case 1:
                    pir.RANWarranty.Remove(file); break;
                case 2:
                    pir.Q3.Remove(file); break;
                case 3:
                    pir.Plan.InitialFile = new FileUpload(); break;
            }
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == id);

            pir.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("Restore/{id}")]
        public async Task<ActionResult> Restore(int id)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == id);

            pir.IsActive = true;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("ActionHistory/{id}")]
        [EnableCors]
        public async Task<ActionResult> DeleteActionHistory(int id)
        {
            var actionHistory = new PIR_ActionHistory { HistoryID = id };
            _context.Remove(actionHistory);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var pir = await _context.PIR.Include(e => e.Resources).FirstOrDefaultAsync(p => p.PIRID == id);

            if (_appSettings.Enviroment.    IsSuppliersTarget)
            {
                var basePath = System.IO.Path.Combine("wwwroot", "Resources", pir.ControlNumber);

                var response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={basePath}");
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
                }
            }
            else
            {
                var basePath = System.IO.Path.Combine(_appSettings.FilePath, "/Resources", pir.ControlNumber);

                if (Directory.Exists(basePath))
                {
                    var files = Directory.GetFiles(basePath);
                    foreach (var file in files)
                    {
                        if (System.IO.File.Exists(file))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                    Directory.Delete(basePath);
                }
            }

            #region local
            //var basePath = System.IO.Path.Combine(_appSettings.FilePath, "/Resources", pir.ControlNumber);
            #endregion
            #region remote
            //var basePath = System.IO.Path.Combine("wwwroot", "Resources", pir.ControlNumber);
            #endregion

            #region local
            //if (Directory.Exists(basePath))
            //{
            //    var files = Directory.GetFiles(basePath);
            //    foreach (var file in files)
            //    {
            //        if (System.IO.File.Exists(file))
            //        {
            //            System.IO.File.Delete(file);
            //        }
            //    }
            //    Directory.Delete(basePath);
            //}
            #endregion

            #region remote
            //var response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={basePath}");
            //if (!response.IsSuccessStatusCode)
            //{
            //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
            //}
            #endregion

            await _context.PIR_ActionHistories.Where(a => a.Pir.PIRID == id).ExecuteDeleteAsync();
            //var actions = await _context.PIR_ActionHistories.Where(a => a.Pir.PIRID == id).ToListAsync();

            //foreach (var action in actions)
            //{
            //    _context.Remove(action);
            //}

            foreach (var rscrs in pir.Resources)
            {
                _context.Remove(rscrs);
            }

            _context.Remove(pir);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("DeleteColateralDamage")]
        public async Task<ActionResult> DeleteColateralDammage(int PIRID, int ColateralDamageID)
        {
            var pir = await _context.PIR.Include(p => p.ColateralDamages).ThenInclude(c => c.Part).FirstOrDefaultAsync(p => p.PIRID == PIRID);

            if (pir.ColateralDamages == null)
                return BadRequest();

            ColateralDamage oldDamage = pir.ColateralDamages.FirstOrDefault(c => c.ColateralDamageID == ColateralDamageID);

            if (oldDamage == null)
                return NotFound();

            pir.ColateralDamages.Remove(oldDamage);

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("DeleteLocalizationInfo/{id}")]
        public async Task<ActionResult> DeleteLocalizationInfo(int pirid)
        {
            LocalizationInformation locinfo = await _context.LocalizationInformation.FirstOrDefaultAsync(p => p.PIRID == pirid);

            _context.Remove(locinfo);
            return Ok();
        }

        [HttpGet("8D/{id}", Name = "getPIR8Ds")]
        public async Task<ActionResult> Details8D(int? id)
        {
            if (id == null || _context.PIR == null)
            {
                return NotFound();
            }

            var pIR = await _context.PIR
                .Include(p=>p.Plan.InitialFile)
                .Include(p=>p.Plan.FinalFile)
                .Select(s => new
                    {
                        PIRID = s.PIRID,
                        Plan = s.Plan,
                        FollowUpStatus = s.FollowUpStatus
                })
                .FirstOrDefaultAsync(m => m.PIRID == id);
            if (pIR == null)
            {
                return NotFound();
            }

            return Ok(pIR);
        }

        [HttpDelete("Remove8DFiles")]
        public async Task<ActionResult> Remove8DFiles ([FromForm]removeDto remove)
        {
            var pir = await _context.PIR
                .Include(p=>p.Plan.InitialFile)
                .Include(p=>p.Plan.FinalFile)
                .FirstOrDefaultAsync(m=>m.PIRID == remove.PIRID);

            /*Fully removes 8d File from db and fisical file in server*/
            //var path = Path.Combine(_environment.ContentRootPath, $"uploads\\8Dattachments\\{remove.PIRID}");
            //var file = await _context.FileUpload.FirstOrDefaultAsync(p => p.FileUploadId == remove.Files);
            //_context.Remove(file);

            //if (Directory.Exists(path))
            //{
            //    var FFpath = Path.Combine(path, file.StorageFileName);
            //    if (System.IO.File.Exists(FFpath))
            //    {
            //        System.IO.File.Delete(FFpath);
            //    }
            //    if(Directory.GetFiles(path).Length == 0)
            //        Directory.Delete(path);
            //}

            switch (remove.status)
            {
                case 0: pir.Plan.InitialFile = null; break;
                case 1: pir.Plan.FinalFile = null; break;
            }

            _context.Update(pir.Plan);

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("GetRevisionDates")]
        public async Task<ActionResult<List<RevisionDates>>> GetRevisionDates()
        {
            List<RevisionDates> revisionDates = await _context.RevisionDates.ToListAsync();

            if (revisionDates == null || revisionDates.Count == 0)
                revisionDates = new List<RevisionDates>();

            return revisionDates;
        }

        [HttpGet("GetRevisionDateByID/{id}")]
        public async Task<ActionResult<RevisionDates>> GetRevisionDateByID(int id)
        {
            RevisionDates revisionDate = await _context.RevisionDates.FirstOrDefaultAsync(r => r.RevisionDateID == id);

            if (revisionDate == null)
                return NotFound();

            return revisionDate;
        }

        [HttpGet("GetRevisionDateByCompanyID/{id}")]
        public async Task<ActionResult<RevisionDates>> GetRevisionDateByCompanyID(int id)
        {
            RevisionDates revisionDate = await _context.RevisionDates.FirstOrDefaultAsync(r => r.CompanyID == id);

            if (revisionDate == null)
                return new RevisionDates();

            return revisionDate;
        }

        [HttpPost("CreateRevisionDate")]
        public async Task<ActionResult> CreateRevisionDate(RevisionDates request)
        {
            try
            {
                RevisionDates revisioDate = new RevisionDates
                {
                    RevisionDateID = 0,
                    RevisionNumber = request.RevisionNumber,
                    LastRevision = request.LastRevision,
                    NextRevision = request.NextRevision,
                    CompanyID = request.CompanyID
                };

                _context.Add(revisioDate);
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateRevisionDate")]
        public async Task<ActionResult> UpdateRevisionDate(RevisionDates request)
        {
            try
            {
                RevisionDates revisioDate = new RevisionDates
                {
                    RevisionDateID = request.RevisionDateID,
                    RevisionNumber = request.RevisionNumber,
                    LastRevision = request.LastRevision,
                    NextRevision = request.NextRevision,
                    CompanyID = request.CompanyID
                };

                _context.Entry(revisioDate).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteRevisionDate/{id}")]
        public async Task<ActionResult> DeleteRevisionDate(int id)
        {
            RevisionDates revisionDate = await _context.RevisionDates.FirstOrDefaultAsync(r => r.RevisionDateID == id);

            if (revisionDate == null)
                return NotFound();

            _context.Remove(revisionDate);
            await _context.SaveChangesAsync();

            return Ok();
        }

        protected static Expression<Func<T, object>>? BuildKeySelector<T>(string? label)
        {
            var paramExp = Expression.Parameter(typeof(T));

            MemberExpression? propExp;
            UnaryExpression? convertedExp;
            Expression<Func<T, object>>? keySelectorExp = null;

            switch (label)
            {
                case "cn_field":
                    propExp = Expression.PropertyOrField(paramExp, "ControlNumber");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "st_field":
                    propExp = Expression.PropertyOrField(paramExp, "Status");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "mb_field":
                    propExp = Expression.PropertyOrField(paramExp, "Staff");
                    var innerPropExp = Expression.PropertyOrField(propExp, "DisplayName");
                    convertedExp = Expression.Convert(innerPropExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "dt_field":
                    propExp = Expression.PropertyOrField(paramExp, "Date");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "fu_field":
                    propExp = Expression.PropertyOrField(paramExp, "FollowUpStatus");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "cd_field":
                    propExp = Expression.PropertyOrField(paramExp, "Date");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "ad_field":
                    propExp = Expression.PropertyOrField(paramExp, "LastMoveDate");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                default:
                    propExp = Expression.PropertyOrField(paramExp, "PIRID");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
            }
            return keySelectorExp;
        }

        [HttpPost("GetImageFromExternal")]
        public async Task<ImageBase64Response> GetImageFromExternal([FromForm] string uri)
        {
            try
            {
                var formData = new MultipartFormDataContent
                {
                    { new StringContent(uri), "uri" }
                };

                var response = await _externalFilesClient.PostAsync("ServerFiles/GetImageBase64", formData);

                if (!response.IsSuccessStatusCode)
                    throw new Exception("No se pudo obtener la imagen desde la API externa.");

                var json = await response.Content.ReadAsStringAsync();
                var imageResponse = JsonSerializer.Deserialize<ImageBase64Response>(json);

                if (imageResponse == null || string.IsNullOrEmpty(imageResponse.base64Data))
                    throw new Exception("La respuesta de la API externa no contiene datos válidos.");

                return imageResponse;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error si lo deseas
                return new ImageBase64Response
                {
                    contentType = "image/png",
                    base64Data = $"{ex.Message} \n {ex.InnerException}" // o una imagen por defecto codificada en base64
                };
            }

        }
    }

    public class ImageBase64Response
    {
        public string contentType { get; set; }
        public string base64Data { get; set; }
    }


    public class PostPirDataDto
    {
        public List<IFormFile>? Files { get; set; }
        public int? PIRID { get; set; }
        public PirDto pir { get; set; }
        public List<string>? Azurefiles { get; set; }
    }

    public class removeDto
    {
        public int Files { get; set; }
        public int? PIRID { get; set; }
        public int status { get; set; }
    }

    public class PatchPirState
    {
        public int PIRID { get; set; }
        public int state { get; set; }
        public int UserID { get; set; }
        public int actualStatus { get; set; }
        public int closeType { get; set; }
        public string? CtrlNmbr { get; set; }
    }

    public class PatchScrapType
    {
        public int PIRID { get; set; }
        public int Scrap { get; set; }
        public int UserID { get; set; }
    }

    public class PatchLimitDate
    {
        public int PIRID { get; set; }
        public int addDays { get; set; }
    }
    public class PatchIfNotified
    {
        public int PIRID { get; set; }
        public bool state { get; set; }
    }

    public class Patch3rdLevelEscalation
    {
        public int PIRID { get; set; }
        public bool state { get; set; }
        public int UserID { get; set; }
    }

    public class ChangeStaffDto
    {
        public int PIRID { get; set; }
        public int UserID { get; set; }
        public int Author { get; set; }
    }

    public class PatchPartsReturn
    {
        public int PIRID { get; set; }
        public int state { get; set; }
    }
    
    public class AddRelation
    {
        public int PirID { get; set; }
        public int TicketID { get; set; }
    }

    public class PirPaginationDto
    {
        public List<PirRespDto> Pirs { get; set; }
        public int TotalCount { get; set; }
    }
}
