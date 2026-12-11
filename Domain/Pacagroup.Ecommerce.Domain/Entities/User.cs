namespace Pacagroup.Ecommerce.Domain.Entities;

public class User
{
    public string? Id { get; set; }
    public string? firstName { get; set; }
    public string? lastName { get; set; }
    public string? email { get; set; }
    public string? userName { get; set; }
    public string? passwordHash { get; set; }
    
}