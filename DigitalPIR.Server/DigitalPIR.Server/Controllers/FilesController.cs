using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly DatabaseContext context;

        public FilesController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public async Task<ActionResult<string[]>> UploadFiles(List<IFormFile> Files)
        {
            string[] uploadedFiles = new string[Files.Count];
            List<string[]> dtTable;

            foreach (var file in Files) 
            {
                dtTable = await GetDataTableFromExcel(file);

                foreach(var row in dtTable)
                {
                    foreach(var col in row)
                    {
                        
                    }
                }
            }

            return Ok(uploadedFiles); 
        }

        protected async Task<List<string[]>> GetDataTableFromExcel(IFormFile file)
        {
            List<string[]> dtTable = new List<string[]>();
            List<string> Columns = new List<string>();


            using (Stream memStream = new MemoryStream())
            {
                await file.OpenReadStream().CopyToAsync(memStream);
                using (XLWorkbook workBook = new XLWorkbook(memStream))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);

                    //Loop through the Worksheet rows.
                    bool firstRow = true;
                    bool SecondRow = true;
                    foreach (IXLRow row in workSheet.Rows())
                    {
                        //Use the first row to add columns to DataTable.
                        if (firstRow && SecondRow)
                        {
                            Columns.Clear();
                            //foreach (IXLCell cell in row.Cells())
                            //{
                            //    Columns.Add(cell.Value.ToString());
                            //}
                            //dtTable.Add(Columns.ToArray());
                            firstRow = false;
                        }
                        else if (SecondRow && !firstRow)
                        {
                            SecondRow = false;
                        }
                        else
                        {
                            //Verificamos que no es columna vacia
                            if (!row.IsEmpty())
                            {
                                Columns.Clear();
                                foreach (IXLCell cell in row.Cells())
                                {
                                    Columns.Add(cell.Value.ToString());
                                }
                                dtTable.Add(Columns.ToArray());
                            }
                        }
                    }
                }
            }

            return dtTable;
        }
    }
}
