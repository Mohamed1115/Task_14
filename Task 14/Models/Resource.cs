namespace Task_14.Models;
public enum ResourceType
{
    Image,
    Video,
    Document,
    Audio
}
public class Resource
{
    public int ResourceId { get; private set; }
    public string Name { get; private set; }
    public string Url { get; private set; }
 
    public ResourceType ResourceType { get; private set; }

    public int CourseId { get; private set; }
}