using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

List<TodoItem> todoItems = new();

app.MapGet("/todos", () => todoItems);

app.MapPost("/todos", (TodoItem todo) =>
{
    todo.Id = todoItems.Count > 0 ? todoItems.Max(t => t.Id) + 1 : 1;
    todoItems.Add(todo);
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id}", (int id, TodoItem updatedTodo) =>
{
    var todo = todoItems.FirstOrDefault(t => t.Id == id);
    if (todo is null) return Results.NotFound();

    todo.Title = updatedTodo.Title;
    todo.IsCompleted = updatedTodo.IsCompleted;
    return Results.NoContent();
});

app.MapDelete("/todos/{id}", (int id) =>
{
    var todo = todoItems.FirstOrDefault(t => t.Id == id);
    if (todo is null) return Results.NotFound();

    todoItems.Remove(todo);
    return Results.NoContent();
});

app.Run();

public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
}
