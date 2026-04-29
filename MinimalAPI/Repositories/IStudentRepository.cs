using MinimalAPI.Models;

namespace MinimalAPI.Repositories;

public interface IStudentRepository
{
    /// <summary>Returns all students.</summary>
    IEnumerable<Student> GetAll();

    /// <summary>Returns the student with the given <paramref name="id"/>, or null if not found.</summary>
    Student? GetById(int id);

    /// <summary>Returns true if a student with the given <paramref name="email"/> already exists.</summary>
    bool EmailExists(string email);

    /// <summary>Persists a new student and returns the created record.</summary>
    Student Add(StudentRequest request);

    /// <summary>Replaces the student with the given <paramref name="id"/>. Returns the updated record, or null if not found.</summary>
    Student? Update(int id, StudentRequest request);

    /// <summary>Removes the student with the given <paramref name="id"/>. Returns false if not found.</summary>
    bool Delete(int id);
}
