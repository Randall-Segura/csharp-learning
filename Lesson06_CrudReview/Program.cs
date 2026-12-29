using Lesson06_CrudReview;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// =====================================================================
// LESSON 06 - CRUD REVIEW: 3D printer filament spools
// Rules:
//   1. Write everything from memory. Do not open Lesson06_FirstApi.
//   2. Create your own file "spools.http" and write every request there.
//   3. Test each exercise before you start the next one.
// All your endpoints go ABOVE app.Run().
// =====================================================================


// ---------------------------------------------------------------------
// Exercise 1 - The class, the list and GET all
// Create a class FilamentSpool (FilamentSpool.cs) with:
//   Color (string), Material (string) and GramsLeft (int), private set
//   IsLow (bool): true when GramsLeft is less than 200, no set at all
//   a constructor that receives color, material and grams
// Create a list "spools" here with:
//   Black PLA 800, White PLA 150, Orange PETG 500
// Create a GET endpoint at "/spools" that returns all of them.
// Expected: 200
// [{"color":"Black","material":"PLA","gramsLeft":800,"isLow":false},
//  {"color":"White","material":"PLA","gramsLeft":150,"isLow":true},
//  {"color":"Orange","material":"PETG","gramsLeft":500,"isLow":false}]
// ---------------------------------------------------------------------

List<FilamentSpool> spools = new List<FilamentSpool>
{
    new FilamentSpool("Black", "PLA", 800),
    new FilamentSpool("White", "PLA", 150),
    new FilamentSpool("Orange", "PETG", 500)

};

app.MapGet("/spools", (string? material) =>
{
    
    

    if (material == null)
    {
        return Results.Ok(spools);
    }
    else
    {
        List<FilamentSpool> optionalMaterials = spools.Where(s => s.Material.ToLower() == material.ToLower()).ToList();
        return Results.Ok(optionalMaterials);
    }

    
});




// ---------------------------------------------------------------------
// Exercise 2 - GET one
// GET /spools/{color} returns one spool. Ignore upper and lower case.
// Expected:
// /spools/black  -> 200 {"color":"Black","material":"PLA","gramsLeft":800,"isLow":false}
// /spools/purple -> 404 "Spool not found."
// ---------------------------------------------------------------------

app.MapGet("/spools/{color}", (string color) =>
{
    FilamentSpool? spool = spools.FirstOrDefault(s => s.Color.ToLower() == color.ToLower());
    
    if (spool == null)
    {
        return Results.NotFound("Spool not found.");
    }
    else
    {
        return Results.Ok(spool);
    }
});


// ---------------------------------------------------------------------
// Exercise 3 - POST
// Create a record CreateSpoolRequest in its own file.
// POST /spools creates a spool. Check the rules in this order:
//   Color is empty                   -> 400 "Color is required."
//   Material is empty                -> 400 "Material is required."
//   Grams is not between 1 and 1000  -> 400 "Grams must be between 1 and 1000."
//   that color already exists        -> 409 "Spool already exists."
//   everything is fine               -> 201 with the new spool
// Requests to write (color, material, grams):
//   Blue PLA 1000   -> 201
//   "" PLA 500      -> 400
//   Red "" 500      -> 400
//   Red PLA 0       -> 400
//   Red PLA 1001    -> 400
//   BLACK PLA 500   -> 409
// ---------------------------------------------------------------------

app.MapPost("/spools", (CreateSpoolRequest request) => {

    if (string.IsNullOrWhiteSpace(request.Color))
    {
        return Results.BadRequest("Color is required.");
    }
    else if (string.IsNullOrWhiteSpace(request.Material))
    {
        return Results.BadRequest("Material is required.");
    }
    else if (request.GramsLeft < 1 || request.GramsLeft > 1000)
    {
        return Results.BadRequest("Grams must be between 1 and 1000.");
    }
    else if (spools.Any(s => s.Color.ToLower() == request.Color.ToLower()))
    {
        return Results.Conflict("Spool already exists.");
    }
    else
    {
        FilamentSpool spool = new FilamentSpool(request.Color,request.Material,request.GramsLeft);
        spools.Add(spool);
        return Results.Created($"/spools/{spool}",spool);
    }
    
    
});



// ---------------------------------------------------------------------
// Exercise 4 - PUT
// Add a method UseFilament(int grams) to the class that SUBTRACTS grams.
// PUT /spools/{color}/use?grams=50 uses filament from one spool.
//   the spool does not exist           -> 404 "Spool not found."
//   grams is 0 or less                 -> 400 "Grams must be positive."
//   grams is more than the spool has   -> 409 "Not enough filament."
//   everything is fine                 -> 200 with the updated spool
// Expected (restart the API first):
// Orange, grams=350 -> 200 {"color":"Orange","material":"PETG","gramsLeft":150,"isLow":true}
// Orange, grams=151 -> 409
// Orange, grams=150 -> 200, gramsLeft is 0
// Question (answer in a comment): is this PUT idempotent? Why?
// Answer:
// ---------------------------------------------------------------------

app.MapPut("/spools/{color}/use", (string color, int grams) =>
{
    FilamentSpool? spool = spools.FirstOrDefault(s => s.Color.ToLower() == color.ToLower());

    if (spool == null)
    {
        return Results.NotFound("Spool not found.");
    }
    else if (grams <= 0)
    {
        return Results.BadRequest("Grams must be positive.");
    }
    else if (grams > spool.GramsLeft)
    {
        return Results.Conflict("Not enough filament.");
    }
    else
    {
        spool.UseFilament(grams);
        return Results.Ok(spool);
    }
});


// Answer: No, it is not idempotent. Each call subtracts more grams, so
// sending it twice gives a different result than sending it once.


// ---------------------------------------------------------------------
// Exercise 5 - DELETE
// DELETE /spools/{color} removes a spool.
// Expected:
// White, first time  -> 204 (no body)
// White, second time -> 404 "Spool not found."
// ---------------------------------------------------------------------

app.MapDelete("/spools/{color}", (string color) =>
{
    FilamentSpool? spool = spools.FirstOrDefault(s => s.Color.ToLower() == color.ToLower());

    if (spool == null)
    {
        return Results.NotFound("Spool not found.");
    }
    else
    {
        spools.Remove(spool);
        return Results.NoContent();
    }

});



// ---------------------------------------------------------------------
// Exercise 6 - GET with a filter
// GET /spools/low returns only the spools where IsLow is true.
// Expected (restart the API first):
// 200 [{"color":"White","material":"PLA","gramsLeft":150,"isLow":true}]
// Question (answer in a comment): "/spools/{color}" also matches
// "/spools/low". Why does this endpoint win?
// Answer:
// ---------------------------------------------------------------------

app.MapGet("/spools/low", () =>
{

    List<FilamentSpool> lowSpools = spools.Where(s => s.IsLow).ToList();

    return Results.Ok(lowSpools);

});

// Answer: "/spools/low" is an exact text, and "{color}" accepts any text.
// ASP.NET Core always picks the most specific route, in any order.



// ---------------------------------------------------------------------
// Bonus - no new endpoint
// Change the GET from exercise 1 so it accepts an OPTIONAL material:
// /spools               -> all of them
// /spools?material=pla  -> Black and White
// /spools?material=abs  -> 200 []   (an empty list, not a 404)
// Hint: a parameter that can be missing has a "?" after its type.
// ---------------------------------------------------------------------



// ---------------------------------------------------------------------
// Warm-up (Dec 29) - POST from memory
// Class PrintJob: Name (string) and Minutes (int), both set in the
// constructor and never changed after that.
// Create an empty list called jobs, and a record CreateJobRequest.
//
// POST /jobs creates a print job:
//   the name is empty             -> 400 "Name is required."
//   minutes is 0 or less          -> 400 "Minutes must be positive."
//   the name exists (ignore case) -> 409 "Job already exists."
//   everything is fine            -> 201 with the job
// Expected:
// Logo 90        -> 201 {"name":"Logo","minutes":90}
// LOGO 30        -> 409 "Job already exists."
// (empty) 30     -> 400 "Name is required."
// Box 0          -> 400 "Minutes must be positive."
// ---------------------------------------------------------------------


List<PrintJob> printJobs = new List<PrintJob>();
app.MapPost("/jobs", (CreateJobRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Name is required.");

    }
    else if (request.Minutes <= 0)
    {
        return Results.BadRequest("Minutes must be positive.");
    }
    else if (printJobs.Any(p => p.Name.ToLower() == request.Name.ToLower())){
        return Results.Conflict("Job already exists.");
    }
    else
    {
        PrintJob job = new PrintJob(request.Name, request.Minutes);
        printJobs.Add(job);
        return Results.Created($"/jobs/{job.Name}",job);
    }

});



app.Run();
