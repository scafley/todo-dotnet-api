using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<List<TodoResponseDto>> GetAllAsync();
    Task<TodoResponseDto?> GetByIdAsync(int id);
    Task<TodoResponseDto> CreateAsync(CreateTodoDto dto);
    Task<bool> UpdateAsync(int id, CreateTodoDto dto);
    Task<bool> DeleteAsync(int id);
}