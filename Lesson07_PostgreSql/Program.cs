using Lesson07_PostgreSql;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<FilamentDb>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
var app = builder.Build();

// =====================================================================
// LESSON 07 - CRUD with PostgreSQL
// Same API as the CRUD review, but the data lives in the Spools table.
// There is no List<FilamentSpool> anymore.
// Exercises 1 and 2 (FilamentSpool and FilamentDb) are already done.
// =====================================================================

// ---------------------------------------------------------------------
// Exercise 3 - GET all
// GET /spools returns every spool in the table.
// Hint: the endpoint receives a new parameter, (FilamentDb db).
// Expected the first time (the table is empty):
// 200 []
// ---------------------------------------------------------------------

app.MapGet("/spools", (FilamentDb db) => Results.Ok(db.Spools.ToList()));


// ---------------------------------------------------------------------
// Exercise 4 - POST
// POST /spools creates a spool. Same rules as yesterday:
//   the color is empty                -> 400 "Color is required."
//   the material is empty             -> 400 "Material is required."
//   the grams are not from 1 to 1000  -> 400 "Grams must be between 1 and 1000."
//   the color exists (ignore case)    -> 409 "Spool already exists."
//   everything is fine                -> 201 with the spool
// Remember: nothing is stored until you save the changes.
// Expected:
// Black PLA 800   -> 201 {"id":1,"color":"Black","material":"PLA","gramsLeft":800,"isLow":false}
// White PLA 150   -> 201, isLow is true
// Orange PETG 500 -> 201
// BLACK PLA 500   -> 409
// ---------------------------------------------------------------------

app.MapPost("/spools", (CreateSpoolRequest request, FilamentDb db) =>
{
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
    else if (db.Spools.Any(f => f.Color.ToLower() == request.Color.ToLower())){
        return Results.Conflict("Spool already exists.");
    }
    else
    {
        FilamentSpool spool = new FilamentSpool(request.Color, request.Material, request.GramsLeft);
        db.Spools.Add(spool);
        db.SaveChanges();
        return Results.Created($"/spools/{spool.Color}",spool);
    }
});


// ---------------------------------------------------------------------
// Exercise 5 - The real test
// Stop the API, start it again and send GET /spools.
// Question: what happened to the spools? What happened yesterday, with
// the list, when you restarted the API?
// Answer:
// ---------------------------------------------------------------------

// Answer: The spools are still there because they are stored in the
// database. Yesterday they disappeared because the list lived in memory,
// and memory is cleared when the API stops.

// ---------------------------------------------------------------------
// Exercise 6 - GET one
// GET /spools/{color}, ignore upper and lower case.
// Expected:
// /spools/black  -> 200 with the Black spool
// /spools/purple -> 404 "Spool not found."
// ---------------------------------------------------------------------

app.MapGet("/spools/{color}",(FilamentDb db, string color) =>
{
    FilamentSpool? spool = db.Spools.FirstOrDefault(f => f.Color.ToLower() == color.ToLower());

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
// Exercise 7 - PUT
// PUT /spools/{color}/use?grams=100 subtracts the grams.
// Same rules as yesterday: 404, 400, 409 "Not enough filament." and 200.
// Expected:
// Orange 350 -> 200, gramsLeft is 150 and isLow is true
// Orange 151 -> 409
// Then restart the API: Orange must still have 150.
// ---------------------------------------------------------------------

app.MapPut("/spools/{color}/use", (FilamentDb db, string color, int grams) =>
{
    FilamentSpool? spool = db.Spools.FirstOrDefault(f => f.Color.ToLower() == color.ToLower());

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
        db.SaveChanges();
        return Results.Ok(spool);
    }

});



// ---------------------------------------------------------------------
// Exercise 8 - DELETE
// DELETE /spools/{color}
// Expected:
// White -> 204 the first time, 404 the second time
// ---------------------------------------------------------------------


app.MapDelete("/spools/{color}", (FilamentDb db, string color) =>
{
    FilamentSpool? spool = db.Spools.FirstOrDefault(f => f.Color.ToLower() == color.ToLower());

    if (spool == null)
    {
        return Results.NotFound("Spool not found.");
    }
    else
    {
        db.Spools.Remove(spool);
        db.SaveChanges();
        return Results.NoContent();
    }

});



// ---------------------------------------------------------------------
// PART 2 - RELATIONSHIPS: one spool has many print jobs
// ---------------------------------------------------------------------
// Exercise 9 - The PrintJob class and its table
// Create the class PrintJob in its own file:
//   Id          int, private set
//   Name        string, private set
//   GramsUsed   int, private set
//   SpoolId     int, private set             (which spool was used)
//   Spool       FilamentSpool?, private set  (the spool itself)
//   a constructor that receives name, gramsUsed and spoolId
// Add a DbSet<PrintJob> called Jobs to FilamentDb.
// Create a migration called AddPrintJobs and update the database.
// Expected:
// the table Jobs exists and the migration has a ForeignKey to Spools
// ---------------------------------------------------------------------



// ---------------------------------------------------------------------
// Exercise 10 - POST
// POST /jobs saves a print job AND subtracts its grams from the spool.
// The body has name, gramsUsed and spoolId.
// Expected:
// valid job                      -> 201 with the job (the spool has less filament now)
// empty name                     -> 400 "Name is required."
// gramsUsed is 0 or less         -> 400 "Grams must be positive."
// spoolId does not exist         -> 404 "Spool not found."
// more grams than the spool has  -> 409 "Not enough filament." (nothing changes)
// ---------------------------------------------------------------------

app.MapPost("/jobs", (FilamentDb db, CreateJobRequest request) =>
{
    FilamentSpool? spool = db.Spools.FirstOrDefault(s => s.Id == request.SpoolId);

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Name is required.");
    }
    else if (request.GramsUsed <= 0)
    {
        return Results.BadRequest("Grams must be positive.");
    }
    else if (spool == null)
    {
        return Results.NotFound("Spool not found.");
    }
    else if (request.GramsUsed > spool.GramsLeft)
    {
        return Results.Conflict("Not enough filament.");
    }
    else
    {
        PrintJob job = new PrintJob(request.Name, request.GramsUsed, request.SpoolId);
        db.Jobs.Add(job);
        spool.UseFilament(request.GramsUsed);
        db.SaveChanges();
        return Results.Created($"/jobs/{job.Id}", job);
    }

});

// ---------------------------------------------------------------------
// Exercise 11 - GET
// GET /jobs returns all the jobs, each one with its spool.
// First try it with only ToList() and look at "spool" in the JSON.
// Expected:
// only ToList()  -> "spool": null
// final version  -> "spool": { "id": 1, "color": "White", ... }
// ---------------------------------------------------------------------


app.MapGet("/jobs", (FilamentDb db) => Results.Ok(db.Jobs.Include(j => j.Spool).ToList()));


// ---------------------------------------------------------------------
// Exercise 12 - GET
// GET /spools/{color}/jobs returns only the jobs of that spool.
// Expected:
// a spool with jobs     -> 200 with its jobs
// a spool without jobs  -> 200 with []
// purple                -> 404 "Spool not found."
// ---------------------------------------------------------------------


app.Run();
