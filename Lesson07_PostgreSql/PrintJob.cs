namespace Lesson07_PostgreSql
{
    public class PrintJob
    {

        public int Id { get; private set; }
        public string Name { get; private set; }
        public int GramsUsed { get; private set; }
        public int SpoolId { get; private set; }
        public FilamentSpool? Spool { get; private set; }

        public PrintJob(string name, int gramsUsed, int spoolId)
        {
            Name = name;
            GramsUsed = gramsUsed;
            SpoolId = spoolId;
        }

    }
}
