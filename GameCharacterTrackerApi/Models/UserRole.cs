namespace GameCharacterTrackerApi.Models;

public class UserRole
{
    private UserRole(string value) => Value = value;

    public string Value { get; private set; }

    public static readonly UserRole User = new("User");
    public static readonly UserRole Admin = new("Admin");

    public static UserRole FromValue(string value) => value switch
    {
        "User" => User,
        "Admin" => Admin,
        _ => throw new ArgumentException($"Unknown role: {value}")
    };

    public override string ToString() => Value;
}