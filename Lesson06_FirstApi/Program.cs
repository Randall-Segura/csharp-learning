using Lesson06_FirstApi;
using Microsoft.AspNetCore.Components.Routing;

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



// =====================================================================
// PART 2 - Sending data: POST, PUT and DELETE
// The browser address bar can only send GET. Test these with the file
// Lesson06_FirstApi.http (run the API first, then click "Send request").
// =====================================================================

// ---------------------------------------------------------------------
// Exercise 8 - POST: create a bowl
// Create a record CreateBowlRequest (CreateBowlRequest.cs) with:
//   Location (string) and CapacityMl (int)
// Create a POST endpoint at "/bowls" that receives a CreateBowlRequest,
// creates a WaterBowl with that data, adds it to the bowls list and
// returns 201 Created with the new bowl.
// Test: request "8" in the .http file
// Expected: 201 Created
// {"location":"Bedroom","capacityMl":1500,"currentMl":0,"levelPercent":0,"needsRefill":true}
// Then open /bowls in the browser: how many bowls are there now?
// Restart the API and open /bowls again. What happened? Why?
// ---------------------------------------------------------------------


app.MapPost("/bowls",(CreateBowlRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Location))
    {
        return Results.BadRequest("Location is required.");
    }
    else if (request.CapacityMl <= 0)
    {
        return Results.BadRequest("Capacity must be positive.");
    }
    else if (bowls.Any(b => b.Location.ToLower() == request.Location.ToLower())){
        return Results.Conflict("Bowl already exists.");
    }

    WaterBowl bowl = new WaterBowl(request.Location, request.CapacityMl);
    bowls.Add(bowl);
    return Results.Created($"/bowls/{bowl.Location}",bowl);
});

// After a restart the new bowls are gone: the list lives in the API's memory,
// so it is created again with the 3 initial bowls every time the API starts.




// ---------------------------------------------------------------------
// Exercise 9 - Validate what the client sends
// Improve the endpoint from Exercise 8 (do not create a new one).
// BEFORE creating the bowl:
//   if Location is empty   -> 400 Bad Request, "Location is required."
//   if CapacityMl <= 0     -> 400 Bad Request, "Capacity must be positive."
//   if a bowl with that location already exists (ignore upper/lower case)
//                          -> 409 Conflict, "Bowl already exists."
// Test: requests "9a", "9b" and "9c" in the .http file
// Expected: 400, 400 and 409. The list must still have the same bowls.
// ---------------------------------------------------------------------

//This exercise was solved in exercise 8..!


// ---------------------------------------------------------------------
// Exercise 10 - PUT: fill a bowl
// Create a PUT endpoint at "/bowls/{location}/fill" that also receives
// an int ml from the query string.
//   if the bowl does not exist -> 404 Not Found
//   if ml <= 0                 -> 400 Bad Request, "Amount must be positive."
//   otherwise fill it          -> 200 OK with the updated bowl
// Test: requests "10a", "10b" and "10c" in the .http file
// Expected: 10a -> 200 OK (after a restart)
// {"location":"Kitchen","capacityMl":2000,"currentMl":800,"levelPercent":40,"needsRefill":false}
//           10b -> 404          10c -> 400
// ---------------------------------------------------------------------


app.MapPut("/bowls/{location}/fill", (string location, int ml) =>
{
    WaterBowl? bowl = bowls.FirstOrDefault(b => b.Location.ToLower() == location.ToLower());

    if (bowl == null)
    {
        return Results.NotFound("Bowl not found.");
    }
    else if (ml <= 0)
    {
        return Results.BadRequest("Amount must be positive.");
    }
    else
    {
        bowl.Fill(ml);
        return Results.Ok(bowl);
    }


});



// ---------------------------------------------------------------------
// Bonus - DELETE: remove a bowl
// Create a DELETE endpoint at "/bowls/{location}".
//   if it does not exist -> 404 Not Found
//   otherwise remove it  -> 204 No Content
// Test: request "11" in the .http file. Send it TWICE.
// Expected: 204 the first time, 404 the second time. Why?
// ---------------------------------------------------------------------

app.MapDelete("/bowls/{location}", (string location) =>
{
    WaterBowl? bowl = bowls.FirstOrDefault(b => b.Location.ToLower() == location.ToLower());

    if (bowl == null)
    {
        return Results.NotFound("Bowl not found.");
    }
    else
    {
        bowls.Remove(bowl);
        return Results.NoContent();
    }

});


// The first call finds the bowl, removes it and returns 204 No Content.
// The second call returns 404 Not Found because the bowl no longer exists.



// =====================================================================
// REVIEW - GET, POST, PUT and DELETE from memory
// Same ideas, new data: dogs instead of bowls.
// Rule: try each one WITHOUT looking at the exercises above.
// Write your own requests in the "MY REQUESTS" section of the .http file.
// =====================================================================


// ---------------------------------------------------------------------
// Review 1 - GET all
// Create a class Dog (Dog.cs) with:
//   Name (string) and WeightKg (int), both with private set
//   a constructor that receives both values
//   a method UpdateWeight(int kg) that changes WeightKg
// Create a list "dogs" here with: Luna 12 kg, Max 25 kg.
// Create a GET endpoint at "/dogs" that returns all of them.
// Expected: 200
// [{"name":"Luna","weightKg":12},{"name":"Max","weightKg":25}]
// ---------------------------------------------------------------------

List<Dog> dogs = new List<Dog>();

Dog luna = new Dog("Luna", 12);
Dog max = new Dog("Max", 25);

dogs.Add(luna);
dogs.Add(max);

app.MapGet("/dogs", () => dogs);



// ---------------------------------------------------------------------
// Review 2 - GET one
// Create a GET endpoint at "/dogs/{name}" (ignore upper/lower case).
//   if the dog does not exist -> 404, "Dog not found."
//   otherwise                 -> 200 with the dog
// Expected: /dogs/luna -> 200 {"name":"Luna","weightKg":12}
//           /dogs/rex  -> 404
// ---------------------------------------------------------------------

app.MapGet("/dogs/{name}", (string name) =>
{
    Dog? dog = dogs.FirstOrDefault(d => d.Name.ToLower() == name.ToLower());

    if (dog == null)
    {
        return Results.NotFound("Dog not found.");
    }
    else
    {
        return Results.Ok(dog);
    }

});



// ---------------------------------------------------------------------
// Review 3 - POST
// Create a record CreateDogRequest (CreateDogRequest.cs) with Name and WeightKg.
// Create a POST endpoint at "/dogs":
//   if Name is empty          -> 400, "Name is required."
//   if WeightKg <= 0          -> 400, "Weight must be positive."
//   if the dog already exists -> 409, "Dog already exists."
//   otherwise                 -> 201 with the new dog
// Expected: Rocky, 8 -> 201 {"name":"Rocky","weightKg":8}
//           LUNA, 10 -> 409          Toby, 0 -> 400
// ---------------------------------------------------------------------

app.MapPost("/dogs", (CreateDogRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Name is required.");
    }
    else if (request.WeightKg <= 0)
    {
        return Results.BadRequest("Weight must be positive.");
    }
    else if (dogs.Any(d => d.Name.ToLower() == request.Name.ToLower()))
    {
        return Results.Conflict("Dog already exists.");
    }
    else
    {
        Dog dog = new Dog(request.Name, request.WeightKg);
        dogs.Add(dog);
        return Results.Created($"/dogs/{dog.Name}",dog);
    }
});



// ---------------------------------------------------------------------
// Review 4 - PUT
// Create a PUT endpoint at "/dogs/{name}/weight" that also receives
// an int kg from the query string.
//   if the dog does not exist -> 404, "Dog not found."
//   if kg <= 0                -> 400, "Weight must be positive."
//   otherwise update it       -> 200 with the dog
// Expected: Luna, kg=14 -> 200 {"name":"Luna","weightKg":14}
//           rex, kg=14  -> 404          Luna, kg=0 -> 400
// Send the first one TWICE. Does the result change?
// Compare it with sending /bowls/Kitchen/fill twice. Write the answer here:
// ---------------------------------------------------------------------



app.MapPut("/dogs/{name}/weight", (string name, int kg) =>
{
    Dog? dog = dogs.FirstOrDefault(d => d.Name.ToLower() == name.ToLower());
    if (dog == null)
    {
        return Results.NotFound("Dog not found.");
    }
    else if ( kg <= 0)
    {
        return Results.BadRequest("Weight must be positive.");
    }
    else
    {
        dog.UpdateWeight(kg);
        return Results.Ok(dog);
    }

});

// The result does not change: UpdateWeight replaces the value (idempotent).
// Fill adds water to the current amount, so sending it twice changes the result.



// ---------------------------------------------------------------------
// Review 5 - DELETE
// Create a DELETE endpoint at "/dogs/{name}".
//   if the dog does not exist -> 404, "Dog not found."
//   otherwise remove it       -> 204
// Expected: Max -> 204          Max again -> 404
// ---------------------------------------------------------------------

app.MapDelete("/dogs/{name}", (string name) =>
{
    Dog? dog = dogs.FirstOrDefault(d => d.Name.ToLower() == name.ToLower());

    if (dog == null)
    {
        return Results.NotFound("Dog not found.");
    }
    else
    {
        dogs.Remove(dog);
        return Results.NoContent();
    }
});



app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
