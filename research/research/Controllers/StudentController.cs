using Microsoft.AspNetCore.Mvc;
using research.Models;
using ClosedXML.Excel;
using OfficeOpenXml;

namespace research.Controllers
{
    public class StudentController : Controller
    {
        private List<Student> GetStudents() // Static Data Function
        {
            return new List<Student>
            {
                new Student { Id = 1, Name = "Dara", Email = "dara@gmail.com" },
                new Student { Id = 2, Name = "Sok", Email = "sok@gmail.com" },
                new Student { Id = 3, Name = "Lina", Email = "lina@gmail.com" }
            };
        }
        public IActionResult Index()// Point to View
        {
            var students = GetStudents();
            return View(students);
        }
        public IActionResult ExportToExcel() // Export Excel
        {
            var students = GetStudents();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Students");

                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Name";
                ws.Cell(1, 3).Value = "Email";

                for (int i = 0; i < students.Count; i++)
                {
                    ws.Cell(i + 2, 1).Value = students[i].Id;
                    ws.Cell(i + 2, 2).Value = students[i].Name;
                    ws.Cell(i + 2, 3).Value = students[i].Email;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Students.xlsx"
                    );
                }
            }
        }
    }
}
