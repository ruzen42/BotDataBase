using BotDataBase.Data;
using BotDataBase.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BotDataBase.Controllers;

[ApiController]
[Route("api/admins")]
public class AdminDbController(ILogger<AdminDbController> logger, BotDbContext dbContext) : ControllerBase
{
   [HttpGet]
   public async Task<ActionResult<List<Admin>>> Get()
   {
      try
      {
         var adminsList = await dbContext.Admins.ToListAsync();
         logger.LogInformation("Get all admins: {users}", adminsList);
         return adminsList;
      }
      catch (Exception ex)
      {
         logger.LogInformation("Error while get all admins: {ex}", ex.Message);
         return Problem(
            title: "Internal Server Error",
            detail: ex.Message,
            statusCode: 500
         );
      }
   }
   
   [HttpGet("{id:long}")]
   public async Task<ActionResult<Admin>> GetById(long id)
   {
      if (!ModelState.IsValid)
         return BadRequest(ModelState);
      var admin = await dbContext.Admins.FirstOrDefaultAsync(x => x.Id == id);
      logger.LogInformation("Get admin with id {id}", id);
      return admin == null ? NotFound() : admin;
   }
   
   [HttpPost]
   public async Task<ActionResult> Create([FromBody]Admin admin)
   {
      if (!ModelState.IsValid)
         return BadRequest(ModelState);
      var id = admin.Id;
      try
      {
         logger.LogInformation("Creating admin with id {id}", id);
         await dbContext.Admins.AddAsync(admin);
         await dbContext.SaveChangesAsync();
         return CreatedAtAction(nameof(GetById), new { id = admin.Id }, admin);
      }
      catch (Exception ex)
      {
         logger.LogError("Error while creating admin with id: {id}, {ex}", id, ex.Message);
         return Problem(
            title: "Internal Server Error",
            detail: ex.Message,
            statusCode: 500
         );
      }
   }
   
   [HttpPut]
   public async Task<ActionResult> Update([FromBody] Admin admin)
   {
      if (!ModelState.IsValid)
         return BadRequest(ModelState);
      var id = admin.Id;
      try
      {
         logger.LogInformation("Creating admin with id {id}", id);
         dbContext.Admins.Update(admin);
         await dbContext.SaveChangesAsync();
         return Ok();
      }
      catch (Exception ex)
      {
         logger.LogError("Error while updating admin with id: {id}, {ex}", id, ex.Message);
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
         logger.LogInformation("Deleting admin with id {id}", id);
         var admin = await dbContext.Admins.FirstOrDefaultAsync(x => x.Id == id);
         if (admin == null)
            return NotFound();
         dbContext.Admins.Remove(admin);
         await dbContext.SaveChangesAsync();
         return Ok();
      }
      catch (Exception ex)
      {
         logger.LogError("Error while deleting admin with id: {id}, {ex}", id, ex.Message);
         return Problem(
            title: "Internal Server Error",
            detail: ex.Message,
            statusCode: 500
         );
      }
   }
}