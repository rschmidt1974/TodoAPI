namespace Todo.Application.DTOs.Request;

public record CreateUserDto(string FullName, string Email, string Password);
