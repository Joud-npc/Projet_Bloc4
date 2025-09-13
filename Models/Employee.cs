using System.ComponentModel.DataAnnotations;

namespace Projet_Bloc4.Models;

public class Employee
{
    public int Id { get; set; }
    [Required] public string FirstName { get; set; } = "";
    [Required] public string LastName { get; set; } = "";
    public string? PhoneFixed { get; set; }
    public string? PhoneMobile { get; set; }
    public string? Email { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    public int SiteId { get; set; }
    public Site? Site { get; set; }

    [Timestamp] public byte[]? RowVersion { get; set; }
}