namespace Projet_Bloc4.Models;

public class Site
{
    public int Id { get; set; }
    public string City { get; set; } = "";
    public ICollection<Employee>? Employees { get; set; }
}