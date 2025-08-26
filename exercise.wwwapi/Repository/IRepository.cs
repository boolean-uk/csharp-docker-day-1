using exercise.wwwapi.DataModels;

namespace exercise.wwwapi.Repository
{
    public interface IRepository
    {

        Task<int> GetLastStudentId();
        Task<int> GetLastCourseId();
        Task<int> GetLastEnrollmentId();

        Task<Student> AddStudent(Student entity);
        Task<Course> AddCourse(Course entity);

        Task<IEnumerable<Student>> GetStudents();
        Task<IEnumerable<Course>> GetCourses();

        Task<Student> GetStudentById(int studentId);
        Task<Course> GetCourseById(int courseId);


        Task<Student> UpdateStudent(Student entity);
        Task<Course> UpdateCourse(Course entity);



        Task<Student> RemoveStudentById(int studentId);
        Task<Course> RemoveCourseById(int courseId);


        Task<Enrollment> AddEnrollment(Enrollment entity);
        Task<Enrollment> UpdateEnrollment(Enrollment entity);
        Task<Enrollment> RemoveEnrollmentById(int enrollmentId);
        Task<Enrollment> GetEnrollmentById(int enrollmentId);
        

        
    }

}
