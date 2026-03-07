namespace GameStore.Api.Dtos;

public record UserRegistrationDto(
    string Username,
    string Password,
    string Email
);