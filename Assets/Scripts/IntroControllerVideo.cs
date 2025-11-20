using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoIntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string abogadoSceneName = "EscenaAbogado"; // pon aquí EXACTAMENTE el nombre de tu escena del abogado

    void Start()
    {
        // Nos suscribimos al evento que se dispara cuando el video termina
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }
        else
        {
            Debug.LogError("VideoIntroController: VideoPlayer no asignado");
        }
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene(abogadoSceneName);
    }
}
