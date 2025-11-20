using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class RegisterUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField emailInput;
    public TMP_InputField firstNameInput;
    public TMP_InputField lastNameInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPasswordInput;

    public Button registerButton;
    public Button backButton;              // 🔥 Botón para volver al login

    public TextMeshProUGUI errorText;
    public TextMeshProUGUI successText;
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

        // Eventos
        AuthManager.OnRegisterSuccess += HandleRegisterSuccess;
        AuthManager.OnRegisterError += HandleRegisterError;

        // Listeners
        registerButton.onClick.AddListener(OnRegisterButtonClicked);

        // 🔥 Botón VOLVER → Regresar al login
        backButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("LoginScene");
        });

        // Ocultar textos
        errorText.gameObject.SetActive(false);
        successText.gameObject.SetActive(false);
        loadingPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        AuthManager.OnRegisterSuccess -= HandleRegisterSuccess;
        AuthManager.OnRegisterError -= HandleRegisterError;
    }

    private void OnRegisterButtonClicked()
    {
        string email = emailInput.text.Trim();
        string firstName = firstNameInput.text.Trim();
        string lastName = lastNameInput.text.Trim();
        string password = passwordInput.text;
        string confirmPassword = confirmPasswordInput.text;

        // === VALIDACIONES ===
        if (string.IsNullOrEmpty(email))
        {
            ShowError("Por favor ingresa tu email.");
            return;
        }

        if (!IsValidEmail(email))
        {
            ShowError("Por favor ingresa un email válido.");
            return;
        }

        if (string.IsNullOrEmpty(firstName))
        {
            ShowError("Por favor ingresa tu nombre.");
            return;
        }

        if (string.IsNullOrEmpty(lastName))
        {
            ShowError("Por favor ingresa tu apellido.");
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowError("Por favor ingresa una contraseña.");
            return;
        }

        if (password.Length < 6)
        {
            ShowError("La contraseña debe tener al menos 6 caracteres.");
            return;
        }

        if (password != confirmPassword)
        {
            ShowError("Las contraseñas no coinciden.");
            return;
        }

        // === REALIZAR REGISTRO ===
        SetLoading(true);
        HideError();
        HideSuccess();

        authManager.Register(
            email,
            password,
            "student",   // 🔥 SIEMPRE REGISTRA COMO ESTUDIANTE
            firstName,
            lastName
        );
    }

    private void HandleRegisterSuccess(RegisterResponse response)
    {
        SetLoading(false);
        ShowSuccess("¡Registro exitoso! Redirigiendo...");

        // Esperar 0.7s para mostrar el mensaje antes de cambiar escena
        Invoke(nameof(GoToVideoIntro), 0.7f);
    }

    private void GoToVideoIntro()
    {
        SceneManager.LoadScene("VideoIntro");
    }

    private void HandleRegisterError(string msg)
    {
        SetLoading(false);
        ShowError(msg);
    }

    private void ShowError(string message)
    {
        errorText.text = message;
        errorText.gameObject.SetActive(true);
    }

    private void HideError()
    {
        errorText.gameObject.SetActive(false);
    }

    private void ShowSuccess(string message)
    {
        successText.text = message;
        successText.gameObject.SetActive(true);
    }

    private void HideSuccess()
    {
        successText.gameObject.SetActive(false);
    }

    private void SetLoading(bool value)
    {
        loadingPanel.SetActive(value);
        registerButton.interactable = !value;
        backButton.interactable = !value;
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
