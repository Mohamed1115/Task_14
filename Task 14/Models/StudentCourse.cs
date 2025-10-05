using Microsoft.EntityFrameworkCore;

namespace Task_14.Models;
[PrimaryKey(nameof(CourseId),nameof(StudentId))]
public class StudentCourse
{

    public int CourseId { get; set; }
    public Course Course { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; }
}