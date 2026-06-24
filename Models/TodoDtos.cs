using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public record CreateTodoDto(
    // [Required(ErrorMessage = "Tytuł jest wymagany")]
    // [MaxLength(200, ErrorMessage = "Tytuł może mieć maksymalnie 200")]
    string Title, bool IsDone);

public record TodoResponseDto(int Id, string Title, bool isDone, DateTime CreatedAt);