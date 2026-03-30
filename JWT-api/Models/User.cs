using System;

namespace JWT_api.Models;

public class User
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public int Age { get; set; } = 0;
    public string? Role { get; set; }
}
