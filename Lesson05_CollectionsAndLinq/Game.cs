namespace Lesson05_CollectionsAndLinq;

// Ready-made class for the LINQ review (LinqReview1 to 6). You don't need to change it.
internal class Game
{
    public string Title { get; }
    public string Genre { get; }
    public string Platform { get; }
    public decimal Price { get; }
    public int HoursPlayed { get; }

    public Game(string title, string genre, string platform, decimal price, int hoursPlayed)
    {
        Title = title;
        Genre = genre;
        Platform = platform;
        Price = price;
        HoursPlayed = hoursPlayed;
    }
}
