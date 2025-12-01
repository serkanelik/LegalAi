using Microsoft.AspNetCore.Mvc;
using LegalAi.Infrastructure.Data;
using LegalAi.Domain.Models;

[ApiController]
[Route("api/[controller]")]
public class TemplatesController : ControllerBase
{
    private readonly AppDbContext _db;
    public TemplatesController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAll() => Ok(_db.DocumentTemplates.ToList());

    [HttpGet("{id}")]
    public IActionResult Get(Guid id)
    {
        var t = _db.DocumentTemplates.Find(id);
        if (t == null) return NotFound();
        return Ok(t);
    }

    [HttpPost]
    public IActionResult Create([FromBody] DocumentTemplate model)
    {
        model.Id = Guid.NewGuid();
        model.CreatedAt = DateTimeOffset.UtcNow;
        _db.DocumentTemplates.Add(model);
        _db.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
    }
}
