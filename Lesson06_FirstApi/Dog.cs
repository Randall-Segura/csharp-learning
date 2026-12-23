namespace Lesson06_FirstApi
{
    public class Dog
    {

        public string Name { get; private set; }

        public int WeightKg { get; private set; }


        public Dog(string name, int weightKg)
        {
            Name = name;
            WeightKg = weightKg;
        }

        public void UpdateWeight(int kg)
        {
            WeightKg = kg;
        }
    }
}
