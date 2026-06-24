using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/todos", async (ITodoService service) =>
{
    return await service.GetAllAsync();
});

app.MapGet("/todos/{id:int}", async (int id, ITodoService service) =>
{
    var todo = await service.GetByIdAsync(id);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
});

app.MapPost("/todos", async (CreateTodoDto input, ITodoService service) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest("Tytuł jest wymagany");
    }

    var created = await service.CreateAsync(input);
    return Results.Created($"/todos/{created.Id}", created);
});

app.MapPut("/todos/{id:int}", async (int id, CreateTodoDto input, ITodoService service) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest("Tytuł jest wymagany");
    }

    var updated = await service.UpdateAsync(id, input);
    return updated ? Results.NoContent() : Results.NotFound();
});

app.MapDelete("/todos/{id:int}", async (int id, ITodoService service) =>
{
    var deleted = await service.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();