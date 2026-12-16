namespace Lesson04_ClassesAndObjects
{
    internal class JobApplication
    {
        private static readonly string[] AllowedStatuses = { "Applied", "Interview", "Offer", "Rejected" };

        public string Company { get; }
        public string Position { get; }
        public string Status { get; private set; }

        public JobApplication(string company, string position)
        {
            Company = company;
            Position = position;
            Status = "Applied";
        }


        public void UpdateStatus(string newStatus )
        {
            if (AllowedStatuses.Contains(newStatus))
            {
                Status = newStatus;
            }
            else
            {
                Console.WriteLine($"Invalid status: {newStatus}");
            }
        }

        public string Summary()
        {
            return $"{Company} - {Position} [{Status}]";
        }


    }
}
