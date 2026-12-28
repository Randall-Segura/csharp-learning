namespace Lesson06_CrudReview
{
    public class FilamentSpool
    {

        public string Color { get; }

        public string Material { get; }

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
