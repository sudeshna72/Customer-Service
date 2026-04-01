using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Week6Api.Data;
using Week6Api.Models;

namespace Week6Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
    {
        var orders = await context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ToListAsync();
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var order = await context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpGet("customer/{customerId:int}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetByCustomerId(int customerId)
    {
        var orders = await context.Orders.Where(o => o.CustomerId == customerId).Include(o => o.OrderItems).ToListAsync();
        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Create(Order order)
    {
        if (!await context.Customers.AnyAsync(c => c.Id == order.CustomerId))
            return BadRequest($"Customer with id {order.CustomerId} does not exist.");

        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<Order>> Update(int id, Order request)
    {
        var order = await context.Orders.FindAsync(id);
        if (order is null) return NotFound();
        if (!await context.Customers.AnyAsync(c => c.Id == request.CustomerId))
            return BadRequest($"Customer with id {request.CustomerId} does not exist.");

        order.OrderDate = request.OrderDate;
        order.TotalAmount = request.TotalAmount;
        order.CustomerId = request.CustomerId;
        await context.SaveChangesAsync();
        return Ok(order);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await context.Orders.FindAsync(id);
        if (order is null) return NotFound();

        context.Orders.Remove(order);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
