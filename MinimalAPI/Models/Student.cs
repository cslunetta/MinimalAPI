namespace MinimalAPI.Models;

public record Student(int Id, string FirstName, string? MiddleName, string LastName, string Email, int Grade, string SchoolName);
