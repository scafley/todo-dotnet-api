using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using TodoApi.Data;

namespace TodoApi.Services;

public class TodoService(AppDbContext db) : ITodoService
{
    public async Task<List<TodoResponseDto>> GetAllAsync()
    {
        return await db.Todos
            .OrderBy(t => t.Id)
            .Select(t => new TodoResponseDto(t.Id, t.Title, t.IsDone, t.CreatedAt))
            .ToListAsync();
    }

    public async Task<TodoResponseDto?> GetByIdAsync(int id)
    {
        var todo = await db.Todos.FindAsync(id);
        if (todo is null) return null;

        var res = new TodoResponseDto(todo.Id, todo.Title, todo.IsDone, todo.CreatedAt);
        return res;
    }

    public async Task<TodoResponseDto> CreateAsync(CreateTodoDto dto)
    {
        var todo = new Todo { Title = dto.Title, IsDone = dto.IsDone };
        db.Todos.Add(todo);
        await db.SaveChangesAsync();
        return new TodoResponseDto(todo.Id, todo.Title, todo.IsDone, todo.CreatedAt);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var todo = await db.Todos.FindAsync(id);
        if (todo is null)
        {
            return false;
        }
        db.Todos.Remove(todo);
        await db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateAsync(int id, CreateTodoDto dto)
    {
        var todo = await db.Todos.FindAsync(id);
        if (todo is null) return false;

        todo.Title = dto.Title;
        todo.IsDone = dto.IsDone;

        await db.SaveChangesAsync();
        return true;
    }

}