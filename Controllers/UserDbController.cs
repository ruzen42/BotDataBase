using BotDataBase.Data;
using BotDataBase.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BotDataBase.Controllers; 

[ApiController]
[Route("api/users")]
public class UserDbController : ControllerBase
{
    private readonly ILogger<UserDbController> _logger;
    private readonly BotDbContext _dbContext;
    
    public UserDbController(ILogger<UserDbController> logger, BotDbContext dbContext)
    {
        _dbContext = dbContext;
        _logger = logger;
        logger.LogInformation("UserDbController created");
    }
    [HttpGet]
    public async Task<ActionResult<List<User>>> Get()
    {
        try
        {
            var users = await _dbContext.Users.ToListAsync();
            _logger.LogInformation("Get all users: {users}", users);
            return users;
        }
        catch (Exception ex)
        {
            _logger.LogInformation("Error while get all users: {ex}", ex.Message);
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
        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        _logger.LogInformation("Get user with id {id}", id);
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
            _logger.LogInformation("Creating user with id {id}", id);
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error while creating user with id: {id}, {ex}", id, ex.Message);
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
            _logger.LogInformation("Creating user with id {id}", id);
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error while updating user with id: {id}, {ex}", id, ex.Message);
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
            _logger.LogInformation("Deleting user with id {id}", id);
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
                return NotFound();
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error while deleting user with id: {id}, {ex}", id, ex.Message);
            return Problem(
                title: "Internal Server Error",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }
}