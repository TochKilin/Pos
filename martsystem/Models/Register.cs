// Models/RegisterRequest.cs
namespace martsystem.Models;

public class RegisterModelRequest
{
    public string? NameKh    { get; set; }
    public string  NameEn    { get; set; } = "";
    public string? Currency  { get; set; }
    public string? BizType   { get; set; }
    public string? Address   { get; set; }
    public string  FirstName { get; set; } = "";
    public string? LastName  { get; set; }
    public string  Email     { get; set; } = "";
    public string? Phone     { get; set; }
    public string  Password  { get; set; } = "";
    public string? Plan      { get; set; }
}