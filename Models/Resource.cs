using System.ComponentModel.DataAnnotations.Schema;
using System.Security.AccessControl;

namespace StudentSystem.Models
{
    public class Resource
    {
        public int ResourceId { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string Name { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string Url { get; set; }

        public ResourceType ResourceType { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; }
    }
}