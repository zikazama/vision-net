using Microsoft.AspNetCore.Mvc;
using RestApiDemo.Models.Requests;
using RestApiDemo.Models.Responses;
using RestApiDemo.Services;

namespace RestApiDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _itemService.GetAllAsync();
        return Ok(ApiResponse<object>.Ok(items, "Items retrieved successfully"));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _itemService.GetByIdAsync(id);

        if (item is null)
            return NotFound(ApiResponse.Error($"Item with ID {id} not found"));

        return Ok(ApiResponse<object>.Ok(item, "Item retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateItemRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Error("Invalid request data"));

        var item = await _itemService.CreateAsync(request.Name, request.Description);

        return CreatedAtAction(
            nameof(GetById),
            new { id = item.Id },
            ApiResponse<object>.Ok(item, "Item created successfully")
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateItemRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Error("Invalid request data"));

        var item = await _itemService.UpdateAsync(id, request.Name, request.Description);

        if (item is null)
            return NotFound(ApiResponse.Error($"Item with ID {id} not found"));

        return Ok(ApiResponse<object>.Ok(item, "Item updated successfully"));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _itemService.DeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse.Error($"Item with ID {id} not found"));

        return Ok(ApiResponse.Ok("Item deleted successfully"));
    }
}
