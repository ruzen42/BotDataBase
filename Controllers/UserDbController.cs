using BotDataBase.Data;
using BotDataBase.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BotDataBase.Controllers; 

[ApiController]
[Route("api/users")]
public class UserDbController(ILogger<UserDbController> logger, BotDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<User>>> Get()
    {
        try
        {
            var users = await dbContext.Users.ToListAsync();
            logger.LogInformation("Get all users: {users}", users);
            return users;
        }
        catch (Exception ex)
        {
            logger.LogInformation("Error while get all users: {ex}", ex.Message);
            return Problem(
                title: "Internal Server Error",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<User>> GetById(long id)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        logger.LogInformation("Get user with id {id}", id);
        return user == null ? NotFound() : user;
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody]User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var id = user.Id;
        try
        {
            logger.LogInformation("Creating user with id {id}", id);
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            logger.LogError("Error while creating user with id: {id}, {ex}", id, ex.Message);
            return Problem(
                title: "Internal Server Error",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }

    [HttpPut]
    public async Task<ActionResult> Update([FromBody] User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var id = user.Id;
        try
        {
            logger.LogInformation("Creating user with id {id}", id);
            dbContext.Users.Update(user);
            await dbContext.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError("Error while updating user with id: {id}, {ex}", id, ex.Message);
            return Problem(
                title: "Internal Server Error",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        try
        {
            logger.LogInformation("Deleting user with id {id}", id);
            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
                return NotFound();
            dbContext.Users.Remove(user);
            await dbContext.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError("Error while deleting user with id: {id}, {ex}", id, ex.Message);
            return Problem(
                title: "Internal Server Error",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }
}