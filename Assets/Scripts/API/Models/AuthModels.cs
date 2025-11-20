using System;
using UnityEngine;

[Serializable]
public class LoginRequest
{
    public string email;
    public string password;
}

[Serializable]
public class LoginResponse
{
    public string message;
    public string accessToken;
    public UserData user;
}

[Serializable]
public class UserData
{
    public string id;
    public string email;
    public string role;
    public bool roleConfirmed;
}

[Serializable]
public class ErrorResponse
{
    public string message;
    public string statusCode;
}

[Serializable]
public class RegisterRequest
{
    public string email;
    public string password;
    public string role; // "student" o "teacher"
    public string firstName; // Opcional: nombre del estudiante
    public string lastName; // Opcional: apellido del estudiante
}

[Serializable]
public class RegisterResponse
{
    public string message;
    public string accessToken;
    public UserData user;
}

