using exercise.wwwapi.DataModels;
using exercise.wwwapi.DTO;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;

namespace exercise.wwwapi.Endpoints
{
    /// <summary>
    /// Core Endpoint
    /// </summary>
    public static class StudentEndpoint
    {
        public static void StudentEndpointConfiguration(this WebApplication app)
        {
            var students = app.MapGroup("students");
            students.MapPost("/", Create).AddEndpointFilter(async (invocationContext, next) =>
            {
                var student = invocationContext.GetArgument<StudentPost>(1);
                return await next(invocationContext);
            }); ;
            students.MapGet("/", GetAll);
            students.MapGet("/{id}", GetById);
            students.MapPut("/{id}", Update);
            students.MapDelete("/{id}", Delete);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        public static async Task<IResult> Create(IRepository<Student> repository, Student student)
        {
            var entity = new Student() { Name = student.Name, Age = student.Age };
            await repository.Create(entity);
            return TypedResults.Created($"/{entity.Id}", new { Name = student.Name, Age = student.Age });
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetAll(IRepository<Student> repository)
        {
            var results = await repository.GetAll();
            var payload = new Payload<IEnumerable<Student>>() { Data = results };
            return TypedResults.Ok(payload);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetById(IRepository<Student> repository, int id)
        {
            var entity = await repository.GetById(id);
            return TypedResults.Ok(new {Name = entity.Name, Age = entity.Age });
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> Update(IRepository<Student> repository, int id, StudentPatch student)
        {
            var entity = await repository.GetById(id);

            entity.Name = !string.IsNullOrEmpty(student.Name) ? student.Name : entity.Name;
            entity.Age = student.Age ?? entity.Age;

            var result = await repository.Update(entity);

            return result != null ? TypedResults.Ok(new { Name = result.Name, Age = result.Age }) : TypedResults.BadRequest("Couldnt save to the database?!");
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> Delete(IRepository<Student> repository, int id)
        {
            var entity = await repository.GetById(id);

            var result = await repository.Delete(entity);

            return result != null ? TypedResults.Ok(new { Name = result.Name, Age = result.Age }) : TypedResults.BadRequest($"Object wasnt deleted");
        }
    }
}
