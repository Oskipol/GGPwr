using System.ComponentModel.DataAnnotations;

public record RegisterDTO([Required, EmailAddress] string Email, [Required, MinLength(8)] string Password, [Required, MaxLength(50)] string FirstName, [Required, MaxLength(50)] string LastName);
public record LoginDTO([Required, EmailAddress] string Email, [Required] string Password);
public record ResendDTO([Required, EmailAddress] string Email);
public record GoogleLoginDTO([Required] string GoogleId);
public record ForgetPasswordDTO([Required, EmailAddress] string Email);
public record ResetPasswordDTO([Required] string Token, [Required, MinLength(8)] string NewPassword);

public record AuthResponse(string Token, UserDTO User);
public record UserDTO(int Id, string Email, string FirstName, string LastName, string StudentNumber, string Role);