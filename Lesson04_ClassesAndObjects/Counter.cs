namespace Lesson04_ClassesAndObjects
{
    internal class Counter
    {

        public int Value { get; private set; }


        public Counter()
        {
            Value = 0;
        }


        public void Increment()
        {
            Value++;
        }

        public void Decrement()
        {
            if (Value == 0)
            {
                Console.WriteLine("Counter cannot go below 0.");
            }
            else
            {
                Value--;
            }
            
        }


        public void Reset()
        {
            Value = 0;
        }




    }
}
