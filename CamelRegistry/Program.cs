using CamelRegistry.Data;
using CamelRegistry.Models;
using CamelRegistry.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidatorsFromAssemblyContaining<CamelValidator>();

var connectionString = builder.Configuration.GetConnectionString("Camels") ?? "Data Source=camels.db";
builder.Services.AddDbContext<CamelDb>(options => options.UseSqlite(connectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CamelDb>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/camels", async (CamelDb db) =>
    await db.Camels.ToListAsync());

app.MapGet("/camels/{id}", async (int id, CamelDb db) =>
    await db.Camels.FindAsync(id) is Camel camel
        ? Results.Ok(camel)
        : Results.NotFound());

app.MapPost("/camels", async (Camel camel, CamelDb db) =>
{
    db.Camels.Add(camel);
    await db.SaveChangesAsync();
    return Results.Created($"/camels/{camel.Id}", camel);
})
.AddEndpointFilter<ValidationFilter<Camel>>();

app.MapPut("/camels/{id}", async (int id, Camel inputCamel, CamelDb db) =>
{
    var camel = await db.Camels.FindAsync(id);
    if (camel is null) return Results.NotFound();

    camel.Name = inputCamel.Name;
    camel.Color = inputCamel.Color;
    camel.HumpCount = inputCamel.HumpCount;
    camel.LastFed = inputCamel.LastFed;

    await db.SaveChangesAsync();
    return Results.NoContent();
})
.AddEndpointFilter<ValidationFilter<Camel>>();

app.MapDelete("/camels/{id}", async (int id, CamelDb db) =>
{
    if (await db.Camels.FindAsync(id) is Camel camel)
    {
        db.Camels.Remove(camel);
        await db.SaveChangesAsync();
        return Results.Ok(camel);
    }
    return Results.NotFound();
});

app.Run();