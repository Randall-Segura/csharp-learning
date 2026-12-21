namespace Lesson04_ClassesAndObjects
{
    internal class BowlMonitor
    {
        private List<WaterBowl> _waterBowls = new List<WaterBowl>();

        public int BowlCount => _waterBowls.Count;

        public void AddBowl(WaterBowl bowl)
        {
            _waterBowls.Add(bowl);
        }

        public int TotalWater()
        {
            return _waterBowls.Sum(w => w.CurrentMl);
        }

        public List<WaterBowl> BowlsToRefill()
        {
            return _waterBowls.Where(w => w.NeedsRefill).ToList();

        }

    }
}
