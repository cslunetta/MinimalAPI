using MinimalAPI.Models;
using MinimalAPI.Repositories;

namespace MinimalAPI.Services;

public class StudentService(IStudentRepository repository, ILogger<StudentService> logger) : IStudentService
{
    // Queries
    /// <inheritdoc/>
    public IEnumerable<Student> GetAll()
    {
        var students = repository.GetAll();
        logger.LogDebug("Retrieved all students");
        return students;
    }

    /// <inheritdoc/>
    public Student? GetById(int id)
    {
        var student = repository.GetById(id);

        if (student is null)
            logger.LogDebug("Student {Id} not found", id);
        else
            logger.LogDebug("Retrieved student {Id}", id);

        return student;
    }

    // Commands
    /// <inheritdoc/>
    public Student Add(StudentRequest request)
    {
        var created = repository.Add(request);
        logger.LogInformation("Student created with ID {Id} and email {Email}", created.Id, created.Email);
        return created;
    }

    /// <inheritdoc/>
    public Student? Update(int id, StudentRequest request)
    {
        var updated = repository.Update(id, request);

        if (updated is null)
            logger.LogWarning("Update failed — student {Id} not found", id);
        else
            logger.LogInformation("Student {Id} updated", id);

        return updated;
    }

    /// <inheritdoc/>
    public bool Delete(int id)
    {
        var deleted = repository.Delete(id);

        if (!deleted)
            logger.LogWarning("Delete failed — student {Id} not found", id);
        else
            logger.LogInformation("Student {Id} deleted", id);

        return deleted;
    }

    // Business Rules
    /// <inheritdoc/>
    public bool EmailExists(string email) => repository.EmailExists(email);

    /// <inheritdoc/>
    public bool IsValidEmailDomain(string email) =>
        email.EndsWith("@mnps.org", StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public bool IsValidGradeProgression(int currentGrade, int newGrade) =>
        newGrade >= currentGrade && newGrade <= currentGrade + 1;
}
