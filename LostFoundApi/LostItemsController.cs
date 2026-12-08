using LostFoundApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]              
[Route("api/[controller]")]  
public class LostItemsController : ControllerBase
{
    private static readonly List<LostItem> items = new()
    {
        new() { Id = 1, Name = "Ключи", Place = "Аудитория 205" },
        new() { Id = 2, Name = "Флешка", Place = "Библиотека" },
        new() { Id = 3, Name = "Наушники", Place = "Столовая" },
        new() { Id = 4, Name = "Студенческий билет", Place = "Холл" }
    };

    [HttpGet]          
    public IActionResult GetAll()
    {
        return Ok(items);   
    }

    [HttpPost]            
    public IActionResult Add([FromBody] LostItem item)
    {
        item.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
        items.Add(item);     
        return StatusCode(201, item);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var item = items.FirstOrDefault(x => x.Id == id);
        if (item == null)
        {
            return NotFound(); 
        }

        return Ok(item);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = items.FirstOrDefault(x => x.Id == id);
        if (item == null)
        {
            return NotFound(); 
        }

        items.Remove(item);
        return NoContent(); 
    }
}
