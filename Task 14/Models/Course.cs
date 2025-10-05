namespace Task_14.Models;

public class Course
{
    public int CourseId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int Price { get; private set; }
}