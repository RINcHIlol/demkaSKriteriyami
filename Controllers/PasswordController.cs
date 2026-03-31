using Microsoft.AspNetCore.Mvc;
using System.Text;

[ApiController]
[Route("api/tools/password")]
public class PasswordController : ControllerBase
{
    private const string Symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";
    private const string Letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Numbers = "0123456789";

    // 🔹 GET generate
    [HttpGet("generate")]
    public IActionResult Generate(
        int length = 12,
        bool includeNumbers = true,
        bool includeSymbols = false)
    {
        if (length < 6 || length > 32)
            return BadRequest("Длина пароля должна быть от 6 до 32 символов");

        var chars = Letters;
        if (includeNumbers) chars += Numbers;
        if (includeSymbols) chars += Symbols;

        var rnd = new Random();
        var password = new StringBuilder();

        // гарантируем обязательные символы
        if (includeNumbers)
            password.Append(Numbers[rnd.Next(Numbers.Length)]);
        if (includeSymbols)
            password.Append(Symbols[rnd.Next(Symbols.Length)]);

        while (password.Length < length)
            password.Append(chars[rnd.Next(chars.Length)]);

        return Ok(new
        {
            password = password.ToString(),
            length,
            includeNumbers,
            includeSymbols,
            generatedAt = DateTime.UtcNow
        });
    }

    // 🔹 POST validate
    [HttpPost("validate")]
    public IActionResult Validate([FromBody] PasswordRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Поле password обязательно для заполнения");

        var password = request.Password;
        var remarks = new List<string>();

        bool hasLength = password.Length >= 8;
        bool hasNumber = password.Any(char.IsDigit);
        bool hasSymbol = password.Any(c => Symbols.Contains(c));
        bool hasUpper = password.Any(char.IsUpper);

        if (!hasLength) remarks.Add("Пароль должен содержать минимум 8 символов");
        if (!hasNumber) remarks.Add("Пароль должен содержать хотя бы одну цифру");
        if (!hasSymbol) remarks.Add("Пароль должен содержать хотя бы один специальный символ");
        if (!hasUpper) remarks.Add("Пароль должен содержать хотя бы одну заглавную букву");

        int score = new[] { hasLength, hasNumber, hasSymbol, hasUpper }.Count(x => x);

        string strength = score switch
        {
            <= 1 => "Weak",
            <= 3 => "Medium",
            _ => "Strong"
        };

        return Ok(new
        {
            isValid = score == 4,
            strength,
            remarks
        });
    }
}

[ApiController]
[Route("api/tools/password")]
public class PasswordController : ControllerBase
{
    [HttpGet("generate")]
    public IActionResult bb()
    {
        return Ok();
    }

    [HttpPost("validate")]
    public IActionResult dd([FromBody] String message)
    {
        return Ok(message);
    }
}

public class PasswordRequest
{
    public string Password { get; set; } = string.Empty;
}