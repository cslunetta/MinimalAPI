using MinimalAPI.Models;

namespace MinimalAPI.Services;

public interface IStudentService
{
    /// <summary>Returns all students.</summary>
    IEnumerable<Student> GetAll();

    /// <summary>Returns the student with the given <paramref name="id"/>, or null if not found.</summary>
    Student? GetById(int id);

    /// <summary>Creates a new student.</summary>
    Student Add(StudentRequest request);

    /// <summary>Updates the student with the given <paramref name="id"/>. Returns the updated student, or null if not found.</summary>
    Student? Update(int id, StudentRequest request);

    /// <summary>Deletes the student with the given <paramref name="id"/>. Returns false if not found.</summary>
    bool Delete(int id);

    /// <summary>Returns true if a student with the given <paramref name="email"/> already exists.</summary>
    bool EmailExists(string email);

    /// <summary>Returns true if the <paramref name="email"/> belongs to the mnps.org domain.</summary>
    bool IsValidEmailDomain(string email);

    /// <summary>Returns true if advancing from <paramref name="currentGrade"/> to <paramref name="newGrade"/> is valid. Students may repeat or advance one grade at a time.</summary>
    bool IsValidGradeProgression(int currentGrade, int newGrade);
}
