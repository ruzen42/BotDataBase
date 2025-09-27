using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BotDataBase.Models.Entities;

[Table("user_account")]
public class User
{
    public User(long id, long money)
    {
        Id = id;
        Money = money;
    }

    public User() { }

    [Key]
    [Column("id")]
    public long Id { get; private set; } 
    
    [Column("money")]
    public long Money { get; private set; } 

    public void AddMoney(long amount) => Money += amount;
    public void RemoveMoney(long amount) => Money -= amount;
    public void MultiplyMoney(long count) => Money *= count;
}