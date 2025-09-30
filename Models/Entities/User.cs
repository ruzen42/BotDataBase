using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BotDataBase.Models.Entities;

[Table("users")]
public record User
{
    public User(long id, long money)
    {
        Id = id;
        Money = money;
    }

    public User() { }

    [Key]
    [Column("id")]
    public long Id { get; set; } 
    
    [Column("money")]
    public long Money { get; set; } 

    public void AddMoney(long amount) => Money += amount;
    public void RemoveMoney(long amount) => Money -= amount;
    public void MultiplyMoney(long count) => Money *= count;
}