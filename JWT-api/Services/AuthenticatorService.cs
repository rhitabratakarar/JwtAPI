using System;
using JWT_api.Models;

namespace JWT_api.Services;

public class AuthenticatorService : IAuthenticatorService
{
    public User? IsValidUser(string? email, string? password)
    {
        // data to be retrieved from the database.
        if(email == "test@test.com" && password == "test")
        {
            return new User()
            {
                Name = "Test User",
                Email = "test@test.com",
                Age = 99,
                Role = "Admin"
            };
        }
        else
        {
            return null;
        }
    }
}
