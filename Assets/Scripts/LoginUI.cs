using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public Button loginButton;
    public Button goToRegisterButton;  // 🔥 Botón para ir a RegisterScene
    public TextMeshProUGUI errorText;
    public GameObject loadingPanel;
    
    private AuthManager authManager;
    
    private void Start()
    {
        // Obtener referencia al AuthManager
        authManager = FindObjectOfType<AuthManager>();
        if (authManager == null)
        {
            Debug.LogError("AuthManager no encontrado en la escena!");
            return;
        }
        
        // Suscribirse a los eventos del AuthManager
        AuthManager.OnLoginSuccess += HandleLoginSuccess;
        AuthManager.OnLoginError += HandleLoginError;
        
        // Listener del botón LOGIN
        if (loginButton != null)
        {
            loginButton.onClick.AddListener(OnLoginButtonClicked);
        }

        // Listener del botón REGISTRARSE
        if (goToRegisterButton != null)
        {
            goToRegisterButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("RegisterScene");
            });
        }
        
        // Ocultar mensaje de error inicialmente
        if (errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }
        
        // Ocultar loading
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
    
    private void OnDestroy()
    {
        AuthManager.OnLoginSuccess -= HandleLoginSuccess;
        AuthManager.OnLoginError -= HandleLoginError;
    }
    
    private void OnLoginButtonClicked()
    {
        if (emailInput == null || passwordInput == null)
        {
            Debug.LogError("Los campos de email o contraseña no están asignados!");
            return;
        }
        
        string email = emailInput.text.Trim();
        string password = passwordInput.text;
        
        // Validación básica
        if (string.IsNullOrEmpty(email))
        {
            ShowError("Por favor ingresa tu email");
            return;
        }
        
        if (string.IsNullOrEmpty(password))
        {
            ShowError("Por favor ingresa tu contraseña");
            return;
        }
        
        // Mostrar loading
        SetLoading(true);
        HideError();
        
        // Realizar login
        authManager.Login(email, password);
    }
    
    private void HandleLoginSuccess(LoginResponse response)
    {
        SetLoading(false);
        Debug.Log($"Login exitoso! Bienvenido {response.user.email}");
        
        // 🔥 Ir a la escena principal del estudiante
        SceneManager.LoadScene("VideoIntro");
    }
    
    private void HandleLoginError(string errorMessage)
    {
        SetLoading(false);
        ShowError(errorMessage);
    }
    
    private void ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message;
            errorText.gameObject.SetActive(true);
        }
        Debug.LogError($"Error de login: {message}");
    }
    
    private void HideError()
    {
        if (errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }
    }
    
    private void SetLoading(bool isLoading)
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(isLoading);
        }
        
        if (loginButton != null)
        {
            loginButton.interactable = !isLoading;
        }

        if (goToRegisterButton != null)
        {
            goToRegisterButton.interactable = !isLoading;
        }
    }
}
