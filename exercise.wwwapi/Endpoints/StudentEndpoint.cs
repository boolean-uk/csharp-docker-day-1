using exercise.wwwapi.DataModels;
using exercise.wwwapi.DTO;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
            students.MapGet("/", GetStudents);

            students.MapPost("/", CreateStudent);
            students.MapGet("/{id}", GetStudentById);
            students.MapPut("/{id}", UpdateStudent);
            students.MapDelete("/{id}", DeleteStudent);

            students.MapPost("/{student_id}/enrollments{course_id}", CreateEnrollment);
            students.MapGet("/{student_id}/enrollments", GetEnrollments);
            /*
            */
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetEnrollments(IRepository repository, int studentId)
        {
            var results = await repository.GetStudents();
            var payload = new Payload<IEnumerable<Student>>() { Data = results };
            return TypedResults.Ok(payload);
        }




        [ProducesResponseType(StatusCodes.Status201Created)]
        public static async Task<IResult> CreateEnrollment(IRepository repository, int studentId, int courseId)
        {
            var entity = new Enrollment() { Id = await repository.GetLastEnrollmentId(), StudentId = studentId, CourseId = courseId };
            var results = await repository.AddEnrollment(entity);
            var payload = new Payload<Enrollment>() { Data = results };
            return TypedResults.Created("", payload);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        private static async Task<IResult> DeleteStudent(IRepository repository, int id)
        {
            Student entity = await repository.GetStudentById(id);

            var payload = await repository.RemoveStudentById(id);
            return TypedResults.Ok(payload);
        }


        private static async Task<IResult> UpdateStudent(IRepository repository, int id, Put model)
        {
            Student entity = await repository.GetStudentById(id);
            if (model.Name != "string") entity.Name = model.Name;
            var results = await repository.UpdateStudent(entity);
            var payload = new Payload<Student> { Data = results };
            return TypedResults.Ok(payload);
        }



        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetStudentById(IRepository repository, int id)
        {
            var results = await repository.GetStudentById(id);
            var payload = new Payload<Student>() { Data = results };

            return TypedResults.Ok(payload);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetStudents(IRepository repository)
        {
            var results = await repository.GetStudents();
            var payload = new Payload<IEnumerable<Student>>() { Data = results };
            return TypedResults.Ok(payload);
        }


        [ProducesResponseType(StatusCodes.Status201Created)]
        public static async Task<IResult> CreateStudent(IRepository repository, Post model)
        {
            var entity = new Student(model) { Id = await repository.GetLastStudentId() };
            var results = await repository.AddStudent(entity);
            var payload = new Payload<Student>() { Data = results };
            return TypedResults.Created($"/{entity.Id}", payload);
        }

    }
  

}
