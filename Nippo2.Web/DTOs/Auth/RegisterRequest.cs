namespace Nippo2.Web.DTOs.Auth;

public record RegisterRequest(string Password, string Email, string FirstName, string LastName, string Nickname);
