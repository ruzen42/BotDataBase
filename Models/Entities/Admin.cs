namespace BotDataBase.Models.Entities;

public record Admin(long Id, AdminLevel Level);

public enum AdminLevel 
{
    Moderator,
    Admin,
    Owner
}