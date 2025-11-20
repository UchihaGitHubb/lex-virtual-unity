using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class VoiceDecisionManager : MonoBehaviour
{
    [Header("Referencias")]
    public SpeechToText speechToText;
    public DialoguePlayer dialoguePlayer;

    [Header("Tiempos")]
    [Tooltip("Extra de tiempo antes de mostrar el panel final, después de los audios.")]
    public float finalPanelDelay = 2f;

    [Header("Grabación")]
    [Tooltip("Tiempo que el sistema escucha al usuario (segundos)")]
    public float listeningTime = 4f;

    [Header("DEBUG TESTING")]
    [Tooltip("Forzar una opción sin usar voz. -1 = desactivado, 0/1/2 = opciones.")]
    public int forcedOption = -1;

    private string[] currentOptions;
    private int nodesResolved = 0; // 0 = después del primero, 1 = después del segundo, 2 = después del tercero

    // ===== MULETILLAS DETECTADAS EN TODA LA SESIÓN =====
    private Dictionary<string, int> fillerCounts = new Dictionary<string, int>();

    [Header("Feedback final (muletillas)")]
    [Tooltip("Texto UI donde se mostrará el resumen de muletillas al final.")]
    public TextMeshProUGUI fillerSummaryText;
    [Tooltip("Panel padre donde se muestra el resumen final.")]
    public GameObject finalFeedbackPanel;

    private void Start()
    {
        if (speechToText == null)
        {
            Debug.LogError("VoiceDecisionManager: 'speechToText' NO está asignado.");
        }
        else
        {
            speechToText.OnSpeechRecognized += OnSpeechRecognized;
        }

        if (dialoguePlayer == null)
        {
            Debug.LogError("VoiceDecisionManager: 'dialoguePlayer' NO está asignado.");
        }
    }

    private void OnDestroy()
    {
        if (speechToText != null)
        {
            speechToText.OnSpeechRecognized -= OnSpeechRecognized;
        }
    }

    // =========================
    // REINTENTAR CUANDO NO SE ENTIENDE
    // =========================
    private void AskUserToRepeat(string reason)
    {
        Debug.Log("[VDM] " + reason + " Pidiendo que repita.");

        // 1) Mensaje en UI
        if (dialoguePlayer != null && dialoguePlayer.dialogText != null)
        {
            dialoguePlayer.dialogText.text = "No se entendió tu respuesta. Por favor vuelve a intentarlo.";
        }

        // 2) Volver a escuchar para el mismo nodo
        if (speechToText != null)
        {
            speechToText.StartRecording();
            StartCoroutine(AutoStop());   // mismo listeningTime de 4–7 s
        }
        else
        {
            Debug.LogError("[VDM] speechToText es NULL al intentar reintentar.");
        }
    }

    // =========================
    // FEEDBACK FINAL DE MULETILLAS
    // =========================
    private void ShowFinalFeedback()
    {
        // 1) Construir el texto con las muletillas
        if (fillerSummaryText != null)
        {
            fillerSummaryText.text = BuildFillersSummary();
        }
        else
        {
            Debug.LogWarning("[VDM] fillerSummaryText no está asignado.");
        }

        // 2) Activar el panel
        if (finalFeedbackPanel != null)
        {
            finalFeedbackPanel.SetActive(true);
        }
        else if (fillerSummaryText != null)
        {
            // fallback: activar el padre del texto
            fillerSummaryText.transform.parent.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("[VDM] No hay panel ni texto para mostrar el feedback final.");
        }
    }

    // =========================
    // INICIAR ESCUCHA (NODO 1)
    // =========================
    public void StartFirstNode()
    {
        if (dialoguePlayer == null)
        {
            Debug.LogError("StartFirstNode: dialoguePlayer es NULL.");
            return;
        }

        currentOptions = new string[3];
        currentOptions[0] = dialoguePlayer.option1Text.text;
        currentOptions[1] = dialoguePlayer.option2Text.text;
        currentOptions[2] = dialoguePlayer.option3Text.text;

        if (speechToText == null)
        {
            Debug.LogError("StartFirstNode: speechToText es NULL.");
            return;
        }

        speechToText.StartRecording();
        Debug.Log("VoiceDecisionManager: Grabando...");
        StartCoroutine(AutoStop());
    }

    private IEnumerator AutoStop()
    {
        yield return new WaitForSeconds(listeningTime);
        StopListening();
    }

    public void StopListening()
    {
        if (speechToText == null)
        {
            Debug.LogError("StopListening: speechToText es NULL.");
            return;
        }

        Debug.Log("VoiceDecisionManager: Deteniendo grabación...");
        speechToText.StopRecording();
    }

    // =========================
    // DETECCIÓN DE MULETILLAS
    // =========================
    private bool IsFillerWord(string word)
    {
        if (string.IsNullOrWhiteSpace(word)) return false;

        word = word.ToLower();

        switch (word)
        {
            case "eh":
            case "em":
            case "mmm":
            case "este":
            case "pues":
            case "bueno":
            case "entonces":
            case "nada":
            case "digamos":
            case "osea":
            case "ok":
            case "aja":
            case "ajá":
                return true;
            default:
                return false;
        }
    }

    // Procesa el transcript: separa palabras, guarda muletillas,
    // y devuelve una versión "limpia" sin muletillas para el matching.
    private string ProcessTranscript(string input, out List<string> fillersThisTurn)
    {
        fillersThisTurn = new List<string>();
        if (string.IsNullOrEmpty(input)) return "";

        char[] separators = { ' ', ',', '.', ';', ':', '?', '!', '"', '¿', '¡' };

        var words = input.Split(separators, System.StringSplitOptions.RemoveEmptyEntries);
        var filtered = new List<string>();

        foreach (var wRaw in words)
        {
            var w = wRaw.ToLower();
            if (IsFillerWord(w))
            {
                fillersThisTurn.Add(w);

                // acumular para toda la sesión
                if (!fillerCounts.ContainsKey(w))
                    fillerCounts[w] = 0;
                fillerCounts[w]++;
            }
            else
            {
                filtered.Add(w);
            }
        }

        return string.Join(" ", filtered);
    }

    private string BuildFillersSummary()
    {
        if (fillerCounts == null || fillerCounts.Count == 0)
            return "No se detectaron muletillas en tu intervención.";

        var parts = new List<string>();
        foreach (var kvp in fillerCounts)
        {
            parts.Add($"{kvp.Key} ({kvp.Value})");
        }

        return "Muletillas que utilizaste: " + string.Join(", ", parts) + ".";
    }

    // =========================
    // CALLBACK DE RECONOCIMIENTO DE VOZ
    // =========================
    private void OnSpeechRecognized(string transcript)
    {
        // Caso: no dijo nada o el recognizer no pudo sacar texto
        if (string.IsNullOrWhiteSpace(transcript))
        {
            AskUserToRepeat("Transcript vacío o nulo.");
            return;
        }

        if (currentOptions == null)
        {
            Debug.LogError("[VDM] OnSpeechRecognized: currentOptions es NULL. ¿StartFirstNode no se llamó?");
            return;
        }

        if (dialoguePlayer == null)
        {
            Debug.LogError("[VDM] OnSpeechRecognized: dialoguePlayer es NULL.");
            return;
        }

        string transcriptLower = transcript.ToLower();
        Debug.Log("[VDM] Usuario dijo (bruto): " + transcriptLower);

        // Detectar muletillas y limpiar para el matching
        List<string> fillersThisTurn;
        string cleanedTranscript = ProcessTranscript(transcriptLower, out fillersThisTurn);

        if (fillersThisTurn.Count > 0)
        {
            Debug.Log("[VDM] Muletillas detectadas en esta intervención: " + string.Join(", ", fillersThisTurn));
        }

        if (string.IsNullOrWhiteSpace(cleanedTranscript))
        {
            cleanedTranscript = transcriptLower;
            Debug.Log("[VDM] cleanedTranscript vacío, usando transcript bruto para el matching.");
        }

        Debug.Log("[VDM] Usuario dijo (para matching): " + cleanedTranscript);

        int bestIndex = GetBestOptionIndex(cleanedTranscript, currentOptions);
        Debug.Log("[VDM] GetBestOptionIndex devolvió: " + bestIndex);

        int finalIndex = bestIndex;
        if (forcedOption >= 0 && forcedOption <= 2)
        {
            Debug.Log("[VDM] FORZANDO opción " + forcedOption);
            finalIndex = forcedOption;
        }

        if (finalIndex == -1)
        {
            AskUserToRepeat("Ninguna opción alcanzó score suficiente.");
            return;
        }

        // Aquí ya hay una opción válida
        EvaluateNode(finalIndex, transcriptLower);
    }

    // =========================
    // SIMILITUD ENTRE FRASE Y OPCIONES
    // =========================
    private int GetBestOptionIndex(string transcript, string[] options)
    {
        int bestIndex = -1;
        float bestScore = 0f;

        for (int i = 0; i < options.Length; i++)
        {
            if (string.IsNullOrEmpty(options[i])) continue;

            float score = SimilarityScore(transcript, options[i].ToLower());
            if (score > bestScore)
            {
                bestScore = score;
                bestIndex = i;
            }
        }

        if (bestScore < 0.2f) return -1;
        return bestIndex;
    }

    private float SimilarityScore(string a, string b)
    {
        string[] wordsA = a.Split(' ');
        string[] wordsB = b.Split(' ');

        int common = 0;
        foreach (var wa in wordsA)
        {
            foreach (var wb in wordsB)
            {
                if (!string.IsNullOrWhiteSpace(wa) && wa == wb)
                {
                    common++;
                    break;
                }
            }
        }

        if (wordsB.Length == 0) return 0f;
        return (float)common / wordsB.Length;
    }

    // =========================
    // LÓGICA DE REACCIÓN Y ENCADENAMIENTO DE NODOS
    // =========================
    private void EvaluateNode(int optionIndex, string transcript)
    {
        if (optionIndex < 0 || optionIndex >= currentOptions.Length)
        {
            Debug.LogError("EvaluateNode: optionIndex fuera de rango: " + optionIndex);
            return;
        }

        bool esUltimoNodo = (nodesResolved >= 2); // Nodo 3

        // Reacciones
        if (!esUltimoNodo)
        {
            // NODO 1 y 2
            if (optionIndex == 0)
            {
                dialoguePlayer.VictimaReactPositiva();
            }
            else if (optionIndex == 1)
            {
                StartCoroutine(VictimaFuerteLuegoJuez());     // juezAdvertencia normal
            }
            else if (optionIndex == 2)
            {
                dialoguePlayer.VictimaReactNegativaLeve();
            }
        }
        else
        {
            // NODO 3 – REACCIONES FINALES
            if (optionIndex == 0)
            {
                dialoguePlayer.VictimaReactFinalPositiva();
            }
            else if (optionIndex == 1)
            {
                StartCoroutine(VictimaFinalFuerteLuegoJuezFinal()); // juezFinalAdvertencia
            }
            else if (optionIndex == 2)
            {
                dialoguePlayer.VictimaReactFinalNegativaLeve();
            }
        }

        // Pintar opción elegida
        dialoguePlayer.OnOptionChosen(optionIndex);

        Debug.Log($"Opción elegida: {optionIndex}, texto: {currentOptions[optionIndex]}");
        Debug.Log($"Transcripción completa: {transcript}");

        // Encadenar nodos
        if (nodesResolved == 0)
        {
            nodesResolved = 1;
            dialoguePlayer.StartSecondNodeSequence();
        }
        else if (nodesResolved == 1)
        {
            nodesResolved = 2;
            dialoguePlayer.StartThirdNodeSequence();
        }
        else
        {
            Debug.Log("Todos los nodos resueltos (Nodo 3 completado).");
            StartCoroutine(ShowFinalFeedbackAfterAudio()); // ✅
        }
    }

    private IEnumerator VictimaFuerteLuegoJuez()
    {
        dialoguePlayer.VictimaReactNegativaFuerte();

        if (dialoguePlayer.victimaSource != null &&
            dialoguePlayer.victimaSource.clip != null)
        {
            yield return new WaitForSeconds(dialoguePlayer.victimaSource.clip.length + 0.1f);
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
        }

        if (dialoguePlayer.juezSource != null && dialoguePlayer.juezAdvertencia != null)
        {
            dialoguePlayer.juezSource.clip = dialoguePlayer.juezAdvertencia;
            dialoguePlayer.juezSource.Play();
        }
    }

    // Versión FINAL: usa los audios finales y la advertencia final del juez
    private IEnumerator VictimaFinalFuerteLuegoJuezFinal()
    {
        // 1) Víctima reacción fuerte final
        dialoguePlayer.VictimaReactFinalNegativaFuerte();

        // 2) Esperar a que termine el audio de la víctima
        if (dialoguePlayer.victimaSource != null &&
            dialoguePlayer.victimaSource.clip != null)
        {
            yield return new WaitForSeconds(dialoguePlayer.victimaSource.clip.length + 0.1f);
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
        }

        // 3) Juez advertencia FINAL
        if (dialoguePlayer.juezSource != null && dialoguePlayer.juezFinalAdvertencia != null)
        {
            dialoguePlayer.juezSource.clip = dialoguePlayer.juezFinalAdvertencia;
            dialoguePlayer.juezSource.Play();
        }
    }
    private IEnumerator ShowFinalFeedbackAfterAudio()
{
    // Esperar a que terminen los audios de víctima/juez
    if (dialoguePlayer != null)
    {
        AudioSource v = dialoguePlayer.victimaSource;
        AudioSource j = dialoguePlayer.juezSource;

        float safetyTimer = 0f;
        float safetyLimit = 15f; // por si acaso, para no quedarnos colgados

        while (((v != null && v.isPlaying) || (j != null && j.isPlaying)) &&
               safetyTimer < safetyLimit)
        {
            safetyTimer += Time.deltaTime;
            yield return null;
        }
    }

    // Esperar un poquito más para que se vean bien las opciones elegidas
    if (finalPanelDelay > 0)
        yield return new WaitForSeconds(finalPanelDelay);

    ShowFinalFeedback();
}

}
