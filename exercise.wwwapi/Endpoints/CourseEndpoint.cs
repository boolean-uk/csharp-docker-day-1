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
    public static class CourseEndpoint
    {
        public static void CourseEndpointConfiguration(this WebApplication app)
        {
            var courses = app.MapGroup("courses");
            courses.MapPost("/", Create).AddEndpointFilter(async (invocationContext, next) =>
            {
                var course = invocationContext.GetArgument<CoursePost>(1);
                return await next(invocationContext);
            }); ;
            courses.MapGet("/", GetAll);
            courses.MapGet("/{id}", GetById);
            courses.MapPut("/{id}", Update);
            courses.MapDelete("/{id}", Delete);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        public static async Task<IResult> Create(IRepository<Course> repository, Course course)
        {
            var entity = new Course() { CourseName = course.CourseName, Grade = course.Grade };
            await repository.Create(entity);
            return TypedResults.Created($"/{entity.Id}", new { CourseName = course.CourseName, Grade = course.Grade });
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetAll(IRepository<Course> repository)
        {
            var results = await repository.GetAll();
            var payload = new Payload<IEnumerable<Course>>() { Data = results };
            return TypedResults.Ok(payload);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetById(IRepository<Course> repository, int id)
        {
            var entity = await repository.GetById(id);
            return TypedResults.Ok(new { CourseName = entity.CourseName, Grade = entity.Grade });
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> Update(IRepository<Course> repository, int id, CoursePatch course)
        {
            var entity = await repository.GetById(id);

            entity.CourseName = !string.IsNullOrEmpty(course.CourseName) ? course.CourseName : entity.CourseName;
            entity.Grade = course.Grade ?? entity.Grade;

            var result = await repository.Update(entity);

            return result != null ? TypedResults.Ok(new { CourseName = course.CourseName, Grade = course.Grade }) : TypedResults.BadRequest("Couldnt save to the database?!");
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> Delete(IRepository<Course> repository, int id)
        {
            var entity = await repository.GetById(id);

            var result = await repository.Delete(entity);

            return result != null ? TypedResults.Ok(new { CourseName = result.CourseName, Grade = result.Grade }) : TypedResults.BadRequest($"Object wasnt deleted");
        }
    }
}
