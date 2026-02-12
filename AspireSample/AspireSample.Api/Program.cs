using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext with SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MyDatabase")));

var app = builder.Build();

// Simple endpoints
app.MapPost("/add", async (AppDbContext db, Item item) =>
{
    db.Items.Add(item);
    await db.SaveChangesAsync();
    return Results.Ok(item);
});

app.MapGet("/items", async (AppDbContext db) =>
    await db.Items.ToListAsync());

app.Run();
