using FirstControllersPr.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstControllersPr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<Item> _items = new()
    {
        new Item { Id = 1, Name = "Item1" },
        new Item { Id = 2, Name = "Item2" },
        new Item { Id = 3, Name = "Item3" }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_items);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null)
        {
            return NotFound("Item not found");
        }
        return Ok(item);
    }

    [HttpGet("search")]
    public IActionResult GetSearch([FromQuery] string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest("Name is required");
        }
        var items = _items.Where(x => x.Name.ToLower().Contains(name.ToLower()));
        return Ok(items);
    }

    [HttpPost]
    public IActionResult PostItem([FromBody] Item? item)
    {
        if (item?.Name == null)
        {
            return BadRequest("Name is required");
        }
        item.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;
        _items.Add(item);
        return Created($"/api/items/{item.Id}", item);
    }

    [HttpPut("{id:int}")]
    public IActionResult PutItem(int id, [FromBody] Item item)
    {
        var changedItem = _items.FirstOrDefault(i => i.Id == id);
        if (changedItem == null)
        {
            return NotFound("Item not found");
        }
        changedItem.Name = item.Name;
        return Ok(changedItem);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteItem(int id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            return NotFound("Item not found");
        }
        _items.Remove(item);
        return NoContent();
    }
    
}