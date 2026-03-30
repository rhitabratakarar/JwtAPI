using System;
using JWT_api.Models;

namespace JWT_api.Services;

public interface IAuthenticatorService
{
    public User? IsValidUser(string? email, string? password);
}
