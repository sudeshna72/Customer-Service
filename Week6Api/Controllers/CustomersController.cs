using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Week6Api.Data;
using Week6Api.Models;

namespace Week6Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
    {
        var customers = await context.Customers.Include(c => c.Orders).ToListAsync();
        return Ok(customers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> GetById(int id)
    {
        var customer = await context.Customers.Include(c => c.Orders).FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<Customer>> Update(int id, Customer request)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null) return NotFound();

        customer.Name = request.Name;
        customer.Email = request.Email;
        await context.SaveChangesAsync();
        return Ok(customer);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null) return NotFound();

        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
