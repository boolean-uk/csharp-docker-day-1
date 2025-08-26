using exercise.wwwapi.Data;
using exercise.wwwapi.DataModels;
using Microsoft.EntityFrameworkCore;

namespace exercise.wwwapi.Repository
{
    public class Repository : IRepository
    {
        private DataContext _db;
        public Repository(DataContext db)
        {
            _db = db;
        }

        public async Task<Student> AddStudent(Student entity)
        {
            _db.Students.Add(entity);
            await _db.SaveChangesAsync();
            return await GetStudentById(entity.Id);
        }

        public async Task<Course> AddCourse(Course entity)
        {
            _db.Courses.Add(entity);
            await _db.SaveChangesAsync();
            return await GetCourseById(entity.Id);
        }


        public async Task<int> GetLastStudentId()
        {
            var entity = await _db.Students.OrderByDescending(i => i.Id).ToListAsync();
            return entity.First().Id;
        }
        public async Task<int> GetLastCourseId()
        {
            var entity = await _db.Courses.OrderByDescending(i => i.Id).ToListAsync();
            return entity.First().Id;
        }
        public async Task<int> GetLastEnrollmentId()
        {
            var entity = await _db.Enrollments.OrderByDescending(i => i.Id).ToListAsync();
            return entity.First().Id;
        }




        public async Task<Course> GetCourseById(int courseId)
        {
            return await _db.Courses.Where(c => c.Id == courseId).Include(c => c.Enrollments).ThenInclude(e => e.Student).FirstOrDefaultAsync();
        }

        public async Task<Student> GetStudentById(int studentId)
        {
            return await _db.Students.Where(s => s.Id == studentId).Include(s => s.Enrollments).ThenInclude(e => e.Course).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Course>> GetCourses()
        {
            return await _db.Courses.Include(c => c.Enrollments).ThenInclude(e => e.Student).ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetStudents()
        {
            return await _db.Students.Include(s => s.Enrollments).ThenInclude(e => e.Student).ToListAsync();
        }




        public async Task<Student> UpdateStudent(Student entity)
        {
            _db.Update(entity);
            await _db.SaveChangesAsync();
            return await GetStudentById(entity.Id);
        }

        public async Task<Course> UpdateCourse(Course entity)
        {
            _db.Update(entity);
            await _db.SaveChangesAsync();
            return await GetCourseById(entity.Id);
        }


        public async Task<Student> RemoveStudentById(int studentId)
        {
            var student = GetStudentById(studentId);
            if (student == null) return null;
            _db.Remove(student);
            await _db.SaveChangesAsync();
            return await student;
        }

        public async Task<Course> RemoveCourseById(int courseId)
        {
            var course = GetCourseById(courseId);
            if (course == null) return null;
            _db.Remove(course);
            await _db.SaveChangesAsync();
            return await course;
        }

        public async Task<Enrollment> GetEnrollmentById(int enrollmentId)
        {
            return await _db.Enrollments.Where(e => e.Id == enrollmentId).Include(e => e.Student).Include(e => e.Course).FirstOrDefaultAsync();
        }


        public async Task<Enrollment> AddEnrollment(Enrollment entity)
        {
            _db.Enrollments.Add(entity);
            await _db.SaveChangesAsync();
            return await GetEnrollmentById(entity.Id);
        }

        public async Task<Enrollment> RemoveEnrollmentById(int enrollmentId)
        {
            var enrollment = GetEnrollmentById(enrollmentId);
            if (enrollment == null) return null;
            _db.Remove(enrollment);
            await _db.SaveChangesAsync();
            return await enrollment;
        }

        public async Task<Enrollment> UpdateEnrollment(Enrollment entity)
        {
            _db.Update(entity);
            await _db.SaveChangesAsync();
            return await GetEnrollmentById(entity.Id);
        }

       
    }
}
