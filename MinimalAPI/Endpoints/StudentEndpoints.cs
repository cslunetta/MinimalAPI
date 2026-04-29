using MinimalAPI.Models;
using MinimalAPI.Services;

namespace MinimalAPI.Endpoints;

public static class StudentEndpoints
{
    /// <summary>Registers all student CRUD endpoints under the /students route group.</summary>
    public static void MapStudentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/students").WithTags("Students");

        group.MapGet("/", (IStudentService service) => Results.Ok(service.GetAll()))
            .WithName("GetStudents")
            .WithSummary("Get all students")
            .Produces<IEnumerable<Student>>(200)
            .Produces(401)
            .RequireAuthorization();

        group.MapGet("/{id:int}", (int id, IStudentService service) =>
        {
            var student = service.GetById(id);
            return student is not null ? Results.Ok(student) : Results.NotFound();
        })
        .WithName("GetStudentById")
        .WithSummary("Get a student by ID")
        .Produces<Student>(200)
        .Produces(401)
        .Produces(404)
        .RequireAuthorization();

        group.MapPost("/", (StudentRequest request, IStudentService service) =>
        {
            if (!service.IsValidEmailDomain(request.Email))
                return Results.BadRequest("Student email must be an @mnps.org address.");

            if (service.EmailExists(request.Email))
                return Results.Conflict($"A student with email '{request.Email}' already exists.");

            var created = service.Add(request);
            return Results.Created($"/students/{created.Id}", created);
        })
        .WithName("CreateStudent")
        .WithSummary("Create a new student")
        .WithDescription("Email must be an mnps.org address and must not already be in use.")
        .Produces<Student>(201)
        .Produces(401)
        .Produces(403)
        .Produces(409)
        .ProducesValidationProblem()
        .RequireAuthorization("AdminOnly");

        group.MapPut("/{id:int}", (int id, StudentRequest request, IStudentService service) =>
        {
            if (!service.IsValidEmailDomain(request.Email))
                return Results.BadRequest("Student email must be an @mnps.org address.");

            var current = service.GetById(id);
            if (current is null)
                return Results.NotFound();

            if (!service.IsValidGradeProgression(current.Grade, request.Grade))
                return Results.BadRequest($"Invalid grade progression. A student in grade {current.Grade} cannot move to grade {request.Grade}. Students may only repeat or advance one grade at a time.");

            var updated = service.Update(id, request);
            return Results.Ok(updated);
        })
        .WithName("UpdateStudent")
        .WithSummary("Update an existing student")
        .WithDescription("Email must be an mnps.org address. Students may only repeat or advance one grade at a time.")
        .Produces<Student>(200)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .ProducesValidationProblem()
        .RequireAuthorization("AdminOnly");

        group.MapDelete("/{id:int}", (int id, IStudentService service) =>
        {
            var deleted = service.Delete(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteStudent")
        .WithSummary("Delete a student by ID")
        .Produces(204)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .RequireAuthorization("AdminOnly");
    }
}
