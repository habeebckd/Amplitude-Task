using Amplitude_task.Data;
using Amplitude_task.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Amplitude_task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetStudentsWithDetails")]
        public async Task<IActionResult> GetStudentsWithDetails()
        {
            var result = from student in _context.studentMast
                         join detail in _context.studentDet_ on student.STD_ID equals detail.STD_ID
                         group detail by new
                         {
                             student.Name,
                             student.ACD_Year,
                             student.Standard,
                             detail.Subject
                         } into g
                         select new
                         {
                             g.Key.Name,
                             g.Key.ACD_Year,
                             g.Key.Standard,
                             g.Key.Subject,
                             AvarageMark = g.Average(d => d.Marks),
                             TotalMarks = g.Sum(d => d.Marks),
                             MarksOutOf = g.Sum(d => d.MarksOutOf)
                         };
            return Ok(await Task.FromResult(result.ToList()));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<StudentJoinnedDto>>>GetStudentById(long id)
        {
            var result = await(from student in _context.studentMast
                         join detail in _context.studentDet_ on student.STD_ID equals detail.STD_ID
                         where student.STD_ID == id
                         group detail by new
                         {
                             student.Name,
                             student.ACD_Year,
                             student.Standard,
                             detail.Subject
                         } into g
                         select new StudentJoinnedDto
                         {
                             Name = g.Key.Name,
                             ACD_Year = g.Key.ACD_Year,
                             Standard = g.Key.Standard,
                             Subject = g.Key.Subject,
                             AvarageMark = (double)g.Average(d => d.Marks),
                             TotalMarks = g.Sum(d => d.Marks),
                             MarksOutOf = g.Sum(d => d.MarksOutOf)
                         }).ToListAsync();

            if(!result.Any())
            {
                return NotFound("student Not foud ");
            }
            return Ok(result);
        }
    }
}
