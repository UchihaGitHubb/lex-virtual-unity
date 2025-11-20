using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public string videoIntroSceneName = "VideoIntro"; // nombre de la escena donde está el video
    public string abogadoSceneName = "EscenaAbogado"; // por si el profesor va directo

    public void OnEstudianteClicked()
    {
        SceneManager.LoadScene(videoIntroSceneName);
    }

    public void OnProfesorClicked()
    {
        // Si quieres que Profesor entre directo al abogado:
        SceneManager.LoadScene(abogadoSceneName);
    }
}
