using System.ComponentModel.DataAnnotations.Schema;

namespace exercise.wwwapi.DataModels
{
    [Table("courses")]
    public class Course
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("courseName")]
        public string CourseName { get; set; }

        [Column("grade")]
        public int Grade { get; set; }
    }
}
