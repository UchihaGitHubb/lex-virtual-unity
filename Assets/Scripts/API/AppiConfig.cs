using UnityEngine;

public static class ApiConfig
{
    // Cambia esta URL según tu entorno
    public static string BaseUrl = "http://localhost:3000";
    
    // No incluyas la barra final
    public static string GetFullUrl(string endpoint)
    {
        return $"{BaseUrl}{endpoint}";
    }
}