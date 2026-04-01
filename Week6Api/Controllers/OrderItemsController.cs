using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Week6Api.Data;
using Week6Api.Models;

namespace Week6Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderItem>>> GetAll()
    {
        var items = await context.OrderItems.Include(oi => oi.Order).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderItem>> GetById(int id)
    {
        var item = await context.OrderItems.Include(oi => oi.Order).FirstOrDefaultAsync(oi => oi.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<IEnumerable<OrderItem>>> GetByOrderId(int orderId)
    {
        var items = await context.OrderItems.Where(oi => oi.OrderId == orderId).ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<OrderItem>> Create(OrderItem item)
    {
        if (!await context.Orders.AnyAsync(o => o.Id == item.OrderId))
            return BadRequest($"Order with id {item.OrderId} does not exist.");

        context.OrderItems.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<OrderItem>> Update(int id, OrderItem request)
    {
        var item = await context.OrderItems.FindAsync(id);
        if (item is null) return NotFound();
        if (!await context.Orders.AnyAsync(o => o.Id == request.OrderId))
            return BadRequest($"Order with id {request.OrderId} does not exist.");

        item.ProductName = request.ProductName;
        item.Quantity = request.Quantity;
        item.UnitPrice = request.UnitPrice;
        item.OrderId = request.OrderId;
        await context.SaveChangesAsync();
        return Ok(item);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.OrderItems.FindAsync(id);
        if (item is null) return NotFound();

        context.OrderItems.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
