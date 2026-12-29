namespace Lesson06_CrudReview
{
    public class PrintJob
    {

        public string Name { get; }
        public int Minutes { get; }

        public PrintJob(string name, int minutes)
        {
            Name = name;
            Minutes = minutes;
        }
    }
}
