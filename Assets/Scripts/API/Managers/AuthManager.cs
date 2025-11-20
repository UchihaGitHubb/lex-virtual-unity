using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public class AuthManager : MonoBehaviour
{
    // Eventos para notificar el resultado del registro
    public static event Action<RegisterResponse> OnRegisterSuccess;
    public static event Action<string> OnRegisterError;
    
    // Eventos de login (si no los tienes ya)
    public static event Action<LoginResponse> OnLoginSuccess;
    public static event Action<string> OnLoginError;
    
    // Token y datos del usuario
    private string authToken;
    private string userId;
    
    // Singleton pattern (opcional)
    public static AuthManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSavedToken();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Registra un nuevo usuario
    /// </summary>
    /// <param name="email">Email del usuario</param>
    /// <param name="password">Contraseña del usuario</param>
    /// <param name="role">Rol del usuario ("student" o "teacher")</param>
    /// <param name="firstName">Nombre del usuario (opcional)</param>
    /// <param name="lastName">Apellido del usuario (opcional)</param>
    public void Register(string email, string password, string role = "student", string firstName = null, string lastName = null)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            OnRegisterError?.Invoke("Email y contraseña son requeridos");
            return;
        }
        
        if (string.IsNullOrEmpty(role))
        {
            role = "student"; // Por defecto es estudiante
        }
        
        // Validar que el rol sea válido
        if (role != "student" && role != "teacher")
        {
            OnRegisterError?.Invoke("El rol debe ser 'student' o 'teacher'");
            return;
        }
        
        StartCoroutine(RegisterCoroutine(email, password, role, firstName, lastName));
    }
    
    /// <summary>
    /// Corrutina que realiza la petición HTTP de registro
    /// </summary>
    private IEnumerator RegisterCoroutine(string email, string password, string role, string firstName, string lastName)
    {
        // Crear el objeto de petición
        RegisterRequest request = new RegisterRequest
        {
            email = email,
            password = password,
            role = role,
            firstName = firstName,
            lastName = lastName
        };
        
        // Convertir a JSON
        string jsonData = JsonUtility.ToJson(request);
        Debug.Log($"Enviando registro: {jsonData.Replace(password, "***")}"); // No loguear la contraseña
        
        // Crear la petición HTTP
        string url = ApiConfig.GetFullUrl("/auth/register");
        using (UnityWebRequest www = UnityWebRequest.Post(url, jsonData, "application/json"))
        {
            // Configurar el body de la petición
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            
            // Configurar headers
            www.SetRequestHeader("Content-Type", "application/json");
            
            // Enviar la petición y esperar respuesta
            yield return www.SendWebRequest();
            
            // Procesar la respuesta
            if (www.result == UnityWebRequest.Result.Success)
            {
                // Registro exitoso
                string responseText = www.downloadHandler.text;
                Debug.Log($"Respuesta del servidor: {responseText}");
                
                try
                {
                    RegisterResponse response = JsonUtility.FromJson<RegisterResponse>(responseText);
                    
                    // Guardar el token y datos del usuario
                    authToken = response.accessToken;
                    userId = response.user.id;
                    
                    // Guardar en PlayerPrefs para persistencia
                    PlayerPrefs.SetString("AuthToken", authToken);
                    PlayerPrefs.SetString("UserId", userId);
                    PlayerPrefs.SetString("UserEmail", response.user.email);
                    PlayerPrefs.SetString("UserRole", response.user.role);
                    PlayerPrefs.Save();
                    
                    Debug.Log($"Registro exitoso! Token guardado.");
                    Debug.Log($"Usuario ID: {userId}");
                    Debug.Log($"Email: {response.user.email}");
                    Debug.Log($"Rol: {response.user.role}");
                    
                    // Notificar éxito
                    OnRegisterSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error al parsear respuesta: {e.Message}");
                    OnRegisterError?.Invoke("Error al procesar la respuesta del servidor");
                }
            }
            else
            {
                // Error en la petición
                string errorMessage = www.error;
                long responseCode = www.responseCode;
                
                Debug.LogError($"Error en registro - Código: {responseCode}, Error: {errorMessage}");
                
                // Intentar parsear el error del servidor
                try
                {
                    string responseText = www.downloadHandler.text;
                    ErrorResponse errorResponse = JsonUtility.FromJson<ErrorResponse>(responseText);
                    errorMessage = errorResponse.message ?? errorMessage;
                }
                catch
                {
                    // Si no se puede parsear, usar el mensaje por defecto
                    if (responseCode == 409)
                    {
                        errorMessage = "Ya existe un usuario con este email";
                    }
                    else if (responseCode == 400)
                    {
                        errorMessage = "Datos inválidos. Verifica que el email tenga formato correcto y el rol sea válido";
                    }
                    else if (responseCode == 0)
                    {
                        errorMessage = "No se pudo conectar al servidor. Verifica que el backend esté corriendo";
                    }
                }
                
                // Notificar error
                OnRegisterError?.Invoke(errorMessage);
            }
        }
    }
    
    /// <summary>
    /// Realiza el login del usuario
    /// </summary>
    /// <param name="email">Email del usuario</param>
    /// <param name="password">Contraseña del usuario</param>
    public void Login(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            OnLoginError?.Invoke("Email y contraseña son requeridos");
            return;
        }
        
        StartCoroutine(LoginCoroutine(email, password));
    }
    
    /// <summary>
    /// Corrutina que realiza la petición HTTP de login
    /// </summary>
    private IEnumerator LoginCoroutine(string email, string password)
    {
        // Crear el objeto de petición
        LoginRequest request = new LoginRequest
        {
            email = email,
            password = password
        };
        
        // Convertir a JSON
        string jsonData = JsonUtility.ToJson(request);
        Debug.Log($"Enviando login: {jsonData}");
        
        // Crear la petición HTTP
        string url = ApiConfig.GetFullUrl("/auth/login");
        using (UnityWebRequest www = UnityWebRequest.Post(url, jsonData, "application/json"))
        {
            // Configurar el body de la petición
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            
            // Configurar headers
            www.SetRequestHeader("Content-Type", "application/json");
            
            // Enviar la petición y esperar respuesta
            yield return www.SendWebRequest();
            
            // Procesar la respuesta
            if (www.result == UnityWebRequest.Result.Success)
            {
                // Login exitoso
                string responseText = www.downloadHandler.text;
                Debug.Log($"Respuesta del servidor: {responseText}");
                
                try
                {
                    LoginResponse response = JsonUtility.FromJson<LoginResponse>(responseText);
                    
                    // Guardar el token y datos del usuario
                    authToken = response.accessToken;
                    userId = response.user.id;
                    
                    // Guardar en PlayerPrefs para persistencia
                    PlayerPrefs.SetString("AuthToken", authToken);
                    PlayerPrefs.SetString("UserId", userId);
                    PlayerPrefs.SetString("UserEmail", response.user.email);
                    PlayerPrefs.Save();
                    
                    Debug.Log($"Login exitoso! Token: {authToken.Substring(0, 20)}...");
                    Debug.Log($"Usuario ID: {userId}");
                    
                    // Notificar éxito
                    OnLoginSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error al parsear respuesta: {e.Message}");
                    OnLoginError?.Invoke("Error al procesar la respuesta del servidor");
                }
            }
            else
            {
                // Error en la petición
                string errorMessage = www.error;
                long responseCode = www.responseCode;
                
                Debug.LogError($"Error en login - Código: {responseCode}, Error: {errorMessage}");
                
                // Intentar parsear el error del servidor
                try
                {
                    string responseText = www.downloadHandler.text;
                    ErrorResponse errorResponse = JsonUtility.FromJson<ErrorResponse>(responseText);
                    errorMessage = errorResponse.message ?? errorMessage;
                }
                catch
                {
                    // Si no se puede parsear, usar el mensaje por defecto
                    if (responseCode == 401)
                    {
                        errorMessage = "Credenciales inválidas. Verifica tu email y contraseña";
                    }
                    else if (responseCode == 400)
                    {
                        errorMessage = "Datos inválidos. Verifica que el email tenga formato correcto";
                    }
                    else if (responseCode == 0)
                    {
                        errorMessage = "No se pudo conectar al servidor. Verifica que el backend esté corriendo";
                    }
                }
                
                // Notificar error
                OnLoginError?.Invoke(errorMessage);
            }
        }
    }
    
    /// <summary>
    /// Carga el token guardado desde PlayerPrefs
    /// </summary>
    public void LoadSavedToken()
    {
        authToken = PlayerPrefs.GetString("AuthToken", "");
        userId = PlayerPrefs.GetString("UserId", "");
        
        if (!string.IsNullOrEmpty(authToken))
        {
            Debug.Log("Token cargado desde PlayerPrefs");
        }
    }
    
    /// <summary>
    /// Verifica si hay un token guardado
    /// </summary>
    public bool IsLoggedIn()
    {
        return !string.IsNullOrEmpty(authToken);
    }
    
    /// <summary>
    /// Obtiene el token de autenticación
    /// </summary>
    public string GetToken()
    {
        return authToken;
    }
    
    /// <summary>
    /// Obtiene el ID del usuario
    /// </summary>
    public string GetUserId()
    {
        return userId;
    }
    
    /// <summary>
    /// Cierra sesión y elimina el token
    /// </summary>
    public void Logout()
    {
        authToken = "";
        userId = "";
        PlayerPrefs.DeleteKey("AuthToken");
        PlayerPrefs.DeleteKey("UserId");
        PlayerPrefs.DeleteKey("UserEmail");
        PlayerPrefs.Save();
        Debug.Log("Sesión cerrada");
    }
}