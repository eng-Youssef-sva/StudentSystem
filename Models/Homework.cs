

using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSystem.Models
{
    public enum ContentType
    {
        Application = 1,
        Pdf = 2,
        Zip = 3
    }
    public class Homework
    {
        public int HomeworkId { get; set; }
        public string Content { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        
        public ContentType ContentType { get; set; }
    }

    
}
