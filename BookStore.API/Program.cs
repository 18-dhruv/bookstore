using BookStore.RepositoryLayer.Context;
using BookStore.RepositoryLayer.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("BookStoreDb")
    ?? throw new InvalidOperationException("Connection string 'BookStoreDb' is missing.");

// ---------- Layers ----------
builder.Services.AddRepositoryLayer(connectionString);
// Module registrations go here, one line each, e.g.:
// builder.Services.AddBookModule();
// builder.Services.AddJwtAuth(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Apply pending EF migrations on startup ----------
// Lets `docker compose up` create/upgrade the schema with no manual step.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookStoreDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
