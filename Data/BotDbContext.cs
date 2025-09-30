using BotDataBase.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BotDataBase.Data;

public class BotDbContext(DbContextOptions<BotDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Admin> Admins { get; set; }
}