using System.ComponentModel.DataAnnotations.Schema;

namespace Task_14.Models;
public enum ContentType
{
    Application,
    Pdf,
    Zip
}
public class Homework
{
    public int HomeworkId { get; set; }
    public string Content { get; set; }
    public ContentType ContentType { get; set; }

    public DateTime SubmissionTime { get; set; }
    [ForeignKey(nameof(Student))]
    public int StudentId { get; set; }
    [ForeignKey(nameof(Course))]
    public int CourseId { get; set; }
}