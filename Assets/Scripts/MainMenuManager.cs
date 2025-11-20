using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject videoPanel;          // Panel que tiene el RawImage + VideoPlayer

    [Header("Video")]
    public VideoPlayer videoPlayer;        // Referencia al VideoPlayer
    public VideoClip estudianteVideoClip;  // Tu video de IA para el rol estudiante

    [Header("Escenas")]
    public string abogadoSceneName = "EscenaAbogado"; // Nombre exacto de la escena del abogado

    private void Start()
    {
        // Nos aseguramos de que el panel de video esté oculto al inicio
        if (videoPanel != null)
            videoPanel.SetActive(false);

        if (videoPlayer != null)
        {
            // Nos suscribimos al evento para saber cuándo termina el video
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }

    // Llamar desde el botón "Estudiante"
    public void OnEstudianteClicked()
    {
        if (videoPanel != null)
            videoPanel.SetActive(true);

        if (videoPlayer != null && estudianteVideoClip != null)
        {
            videoPlayer.clip = estudianteVideoClip;
            videoPlayer.Play();
        }
        else
        {
            // Si algo falla, cargamos directamente la escena del abogado
            Debug.LogWarning("VideoPlayer o VideoClip no asignados, cargando escena directamente.");
            LoadAbogadoScene();
        }

        // IMPORTANTE:
        // Aquí NO cambiamos de escena todavía. Esperamos a que el video termine.
    }

    // Llamar desde el botón "Profesor" (por ahora lo hago simple)
    public void OnProfesorClicked()
    {
        // Puedes cargar otra escena o ir directo a la del abogado
        LoadAbogadoScene();
    }

    // Cuando el video termina
    private void OnVideoFinished(VideoPlayer vp)
    {
        LoadAbogadoScene();
    }

    private void LoadAbogadoScene()
    {
        if (!string.IsNullOrEmpty(abogadoSceneName))
        {
            SceneManager.LoadScene(abogadoSceneName);
        }
        else
        {
            Debug.LogError("MainMenuManager: abogadoSceneName no está asignado.");
        }
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}
