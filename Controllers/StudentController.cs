using Microsoft.AspNetCore.Mvc;
using School.Data;
using School.DTOs;
using AutoMapper;
using School.Models;

namespace School.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class StudentController : Controller
{
    public readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public StudentController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }


    // [HttpGet]
    public IActionResult Index()
    {
        var all = _context.students.ToList();
        return Ok(all);
    }

    [HttpGet("{id}")]
    public IActionResult getById(int id)
    {
        var find = _context.students.FirstOrDefault(s => id == s.id);

        if (find == null)
        {
            return NotFound();
        }

        return Ok(find);

    }

    [HttpGet("bydepartment")]
    public IActionResult getByDept([FromQuery] string dept)
    {
        var find = _context.students
            .Where(s => s.dept == dept)
            .ToList();

        if (find == null)
        {
            return NotFound();
        }

        return Ok(find);
    }

    [HttpPost("{createdto}")]

    public IActionResult CreateStudentDTO([FromBody] StudentDTO stdo)
    {
        //if (ModelState.IsValid)
        // {
        //     var newstd = new Student
        //     {
        //         name = stdo.name,
        //         dept = stdo.dept
        //     };
        var newstd = _mapper.Map<Student>(stdo);
        _context.students.Add(newstd);
        _context.SaveChanges();
        return Ok();
    }
    
    [HttpPut("{id}")]
    public IActionResult update(int id,[FromBody] StudentDTO stdo)
    {
        if (!ModelState.IsValid) return BadRequest();
        
        var std = _context.students.Find(id);
        if (std == null) return NotFound();

        _mapper.Map(stdo, std);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult delete(int id)
    {
        var find = _context.students.Find(id);
        
        if (find == null) return NotFound();

        _context.students.Remove(find);
        _context.SaveChanges();
        return Ok();

    }   
}

