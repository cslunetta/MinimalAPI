using MinimalAPI.Models;

namespace MinimalAPI.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly List<Student> _students =
    [
        new(1, "Alice", null, "Johnson", "alice@mnps.org", 9, "Hillsboro High School"),
        new(2, "Bob", "James", "Smith", "bob@mnps.org", 10, "Stratford STEM Magnet High School"),
        new(3, "Carol", null, "White", "carol@mnps.org", 11, "Hillsboro High School"),
    ];

    private int _nextId = 4;

    /// <inheritdoc/>
    public IEnumerable<Student> GetAll() => _students;

    /// <inheritdoc/>
    public Student? GetById(int id) =>
        _students.FirstOrDefault(s => s.Id == id);

    /// <inheritdoc/>
    public bool EmailExists(string email) =>
        _students.Any(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc/>
    public Student Add(StudentRequest request)
    {
        var student = new Student(_nextId++, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Grade, request.SchoolName);
        _students.Add(student);
        return student;
    }

    /// <inheritdoc/>
    public Student? Update(int id, StudentRequest request)
    {
        var index = _students.FindIndex(s => s.Id == id);
        if (index < 0)
            return null;

        var updated = new Student(id, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Grade, request.SchoolName);
        _students[index] = updated;
        return updated;
    }

    /// <inheritdoc/>
    public bool Delete(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            return false;

        _students.Remove(student);
        return true;
    }
}
