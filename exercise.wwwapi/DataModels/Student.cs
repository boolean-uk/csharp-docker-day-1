using exercise.wwwapi.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace exercise.wwwapi.DataModels
{
    [Table("Students")]
    public class Student
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("enrollments")]
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public Student(Post model)
        {
            Name = model.Name;
        }
        public Student()
        {
            
        }
    }
}
