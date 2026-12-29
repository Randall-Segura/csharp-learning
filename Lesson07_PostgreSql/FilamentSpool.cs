namespace Lesson07_PostgreSql
{
    public class FilamentSpool
    {
        public int Id { get; private set; }

        public string Color { get; private set; }

        public string Material { get; private set; }

        public int GramsLeft { get; private set; }

        public bool IsLow => GramsLeft < 200;

        
        public FilamentSpool(string color, string material, int gramsLeft)
        {
            Color = color;
            Material = material;
            GramsLeft = gramsLeft;
        }


        public void UseFilament(int grams)
        {
            GramsLeft -= grams;
        }

    }
}
