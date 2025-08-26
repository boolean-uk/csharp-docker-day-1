using exercise.wwwapi.DataModels;
using exercise.wwwapi.DTO;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace exercise.wwwapi.Endpoints
{
    /// <summary>
    /// Extension endpoint
    /// </summary>
    public static class CourseEndpoint
    {
        public static void CourseEndpointConfiguration(this WebApplication app)
        {
            var courses = app.MapGroup("courses");
            courses.MapGet("/", GetCourseById);

            courses.MapPost("/", CreateCourse);
            courses.MapGet("/{id}", GetCourseById);
            courses.MapPut("/{id}", UpdateCourse);
            courses.MapDelete("/{id}", DeleteCourse);

            
            /*
            */
        }


        





        [ProducesResponseType(StatusCodes.Status200OK)]
        private static async Task<IResult> DeleteCourse(IRepository repository, int id)
        {
            Course entity = await repository.GetCourseById(id);

            var payload = await repository.RemoveCourseById(id);
            return TypedResults.Ok(payload);
        }


        private static async Task<IResult> UpdateCourse(IRepository repository, int id, Put model)
        {
            Course entity = await repository.GetCourseById(id);
            if (model.Name != "string") entity.Name = model.Name;

            var payload = await repository.UpdateCourse(entity);
            return TypedResults.Ok(payload);
        }



        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetCourseById(IRepository repository, int id)
        {
            var results = await repository.GetCourseById(id);
            var payload = new Payload<Course>() { Data = results };
            return TypedResults.Ok(payload);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetCourses(IRepository repository)
        {
            var results = await repository.GetCourses();
            var payload = new Payload<IEnumerable<Course>>() { Data = results };
            return TypedResults.Ok(payload);
        }


        [ProducesResponseType(StatusCodes.Status201Created)]
        public static async Task<IResult> CreateCourse(IRepository repository, Post model)
        {
            var entity = new Course(model) { Id = await repository.GetLastCourseId() };
            var results = await repository.AddCourse(entity);
            var payload = new Payload<Course>() { Data = results };
            return TypedResults.Created($"/{entity.Id}", payload);
        }
    }
}
