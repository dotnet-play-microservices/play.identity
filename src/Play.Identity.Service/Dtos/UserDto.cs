namespace Play.Identity.Service.Dtos;

public record UserDto(Guid Id, string Name, string Email, decimal Gil, DateTimeOffset CreatedDate);
