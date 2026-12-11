namespace Lesson05_CollectionsAndLinq;

// Ready-made class for the LINQ exercises (5 to 9). You don't need to change it.
internal class Application
{
    public string Company { get; }
    public string City { get; }
    public string Position { get; }
    public string Status { get; }
    public int InterviewCount { get; }

    public Application(string company, string city, string position, string status, int interviewCount)
    {
        Company = company;
        City = city;
        Position = position;
        Status = status;
        InterviewCount = interviewCount;
    }
}
