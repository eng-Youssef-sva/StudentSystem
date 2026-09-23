using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSystem.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [Column(TypeName = "nvarchar(80)")]
        public string Name { get; set; } 
        public string Description { get; set; } 
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
    }
}
