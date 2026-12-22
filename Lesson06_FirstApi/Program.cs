using Lesson06_FirstApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// =====================================================================
// LESSON 06 - Your first API (Minimal API)
// Theory: see the chat notes.
// Write each endpoint right under its exercise, ABOVE app.Run().
// Test GET endpoints in the browser: https://localhost:7152/<route>
// After every change: stop (Shift+F5) and run again (F5).
// =====================================================================

// ---------------------------------------------------------------------
// Exercise 1 - Your first endpoint
// Create a GET endpoint at "/hello" that returns the text:
//   Hello from my first API!
// Test: https://localhost:7152/hello
// Expected output (in the browser):
// Hello from my first API!
// ---------------------------------------------------------------------

app.MapGet("/hello", () => "Hello from my first API!");



// ---------------------------------------------------------------------
// Exercise 2 - Route parameter
// Create a GET endpoint at "/hello/{name}" that greets that name.
// Test: https://localhost:7152/hello/Ana
// Expected output:
// Hello, Ana!
// Then try /hello/Randall. Why don't you need to change any code?
// ---------------------------------------------------------------------

app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");

// The {name} in the route is a placeholder: ASP.NET takes whatever is in
// that part of the URL and passes it to the lambda's "name" parameter.
// Same code, different value on each request.



// ---------------------------------------------------------------------
// Exercise 3 - Query string
// Create a GET endpoint at "/add" that receives two ints, a and b,
// from the query string and returns their sum.
// Test: https://localhost:7152/add?a=5&b=7
// Expected output:
// 12
// Then try /add?a=5 (without b) and /add?a=5&b=hello.
// What status code do you get? Write it in a comment.
// ---------------------------------------------------------------------

app.MapGet("/add", (int a, int b) => a + b);

// Both cases return 400 Bad Request:
//BadHttpRequestException: Required parameter "int b" was not provided from query string.
//BadHttpRequestException: Failed to bind parameter "int b" from "hello".
// 400 = the route exists but the data is wrong.
// 404 = the route does not exist (e.g. favicon.ico).



// ---------------------------------------------------------------------
// Exercise 4 - Returning an object as JSON
// Create a class WaterBowl (WaterBowl.cs) in THIS project.
// You can copy yours from Lesson04 (change the namespace!).
// Create a GET endpoint at "/bowl" that creates the bowl "Kitchen"
// (capacity 2000), fills it with 300 and returns the OBJECT (not text).
// Test: https://localhost:7152/bowl
// Expected output (raw data):
// {"location":"Kitchen","capacityMl":2000,"currentMl":300,"levelPercent":15,"needsRefill":true}
// Notice: you never wrote JSON. Which properties appear? Why those?
// ---------------------------------------------------------------------

app.MapGet("/bowl", () =>
{
    WaterBowl kitchen = new WaterBowl("Kitchen", 2000);
    kitchen.Fill(300);
    return kitchen;
});

// All the public properties with a getter appear, because I return the whole
// object and ASP.NET reads them to build the JSON. CurrentMl appears too: only
// its setter is private. Methods (Fill, Drink) and private fields do not appear.



// ---------------------------------------------------------------------
// Exercise 5 - Returning a list
// ABOVE all the endpoints, create a List<WaterBowl> called bowls with:
//   Kitchen: capacity 2000, filled with 300
//   Garden:  capacity 3000, filled with 2400
//   Garage:  capacity 1000, filled with 200
// Create a GET endpoint at "/bowls" that returns the whole list.
// Test: https://localhost:7152/bowls
// Expected output: a JSON array with the 3 bowls, in that order.
// ---------------------------------------------------------------------

List<WaterBowl> bowls = new List<WaterBowl>();

WaterBowl kitchen = new WaterBowl("Kitchen", 2000);
kitchen.Fill(300);
bowls.Add(kitchen);

WaterBowl garden = new WaterBowl("Garden", 3000);
garden.Fill(2400);
bowls.Add(garden);

WaterBowl garage = new WaterBowl("Garage", 1000);
garage.Fill(200);
bowls.Add(garage);

app.MapGet("/bowls",() => bowls);


// ---------------------------------------------------------------------
// Exercise 6 - LINQ inside an endpoint
// Create a GET endpoint at "/bowls/refill" that returns only the bowls
// that need a refill.
// Test: https://localhost:7152/bowls/refill
// Expected output: a JSON array with Kitchen and Garage only.
// ---------------------------------------------------------------------

app.MapGet("/bowls/refill",() => bowls.Where(b => b.NeedsRefill));



// ---------------------------------------------------------------------
// Exercise 7 - Find one, or 404 (new: FirstOrDefault + status codes)
// Create a GET endpoint at "/bowls/{location}" that returns the bowl
// with that location.
//   If it exists -> 200 OK with the bowl
//   If not       -> 404 Not Found
// Test: https://localhost:7152/bowls/Garden
// Expected output:
// {"location":"Garden","capacityMl":3000,"currentMl":2400,"levelPercent":80,"needsRefill":false}
// Test: https://localhost:7152/bowls/Bedroom
// Expected: a 404 page (in Firefox: Network tab or "Cabeceras" shows 404)
// Bonus: make /bowls/garden (lowercase) also work.
// ---------------------------------------------------------------------


app.MapGet("/bowls/{location}", (string location) =>
{
    WaterBowl? bowl = bowls.FirstOrDefault(b => b.Location.ToLower() == location.ToLower()); 

    if (bowl == null)
    {
        return Results.NotFound();
    }
    else
    {
        return Results.Ok(bowl);
    }
});

// /bowls/refill matches both routes, but ASP.NET picks the most specific one:
// the fixed text "refill" wins over the {location} placeholder.



app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
