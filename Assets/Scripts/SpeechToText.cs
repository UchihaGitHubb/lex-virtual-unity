using UnityEngine;
using UnityEngine.Windows.Speech; // 👈 importante

public class SpeechToText : MonoBehaviour
{
    public delegate void SpeechResult(string text);
    public SpeechResult OnSpeechRecognized;

    [Header("DEBUG")]
    [TextArea]
    public string lastRecognizedText = "";

    private DictationRecognizer dictationRecognizer;
    private string currentSessionText = "";

    private void Awake()
    {
        dictationRecognizer = new DictationRecognizer();

        dictationRecognizer.DictationResult   += OnDictationResult;
        dictationRecognizer.DictationComplete += OnDictationComplete;
        dictationRecognizer.DictationError    += OnDictationError;
    }

    private void OnDestroy()
    {
        if (dictationRecognizer != null)
        {
            if (dictationRecognizer.Status == SpeechSystemStatus.Running)
                dictationRecognizer.Stop();

            dictationRecognizer.DictationResult   -= OnDictationResult;
            dictationRecognizer.DictationComplete -= OnDictationComplete;
            dictationRecognizer.DictationError    -= OnDictationError;

            dictationRecognizer.Dispose();
            dictationRecognizer = null;
        }
    }

    public void StartRecording()
    {
        Debug.Log("[SpeechToText] StartRecording");

        if (dictationRecognizer == null)
        {
            Debug.LogError("[SpeechToText] DictationRecognizer es NULL.");
            return;
        }

        currentSessionText = "";

        if (dictationRecognizer.Status != SpeechSystemStatus.Running)
            dictationRecognizer.Start();
    }

    public void StopRecording()
    {
        Debug.Log("[SpeechToText] StopRecording");

        if (dictationRecognizer == null)
        {
            Debug.LogError("[SpeechToText] DictationRecognizer es NULL.");
            return;
        }

        if (dictationRecognizer.Status == SpeechSystemStatus.Running)
            dictationRecognizer.Stop();
        else
            EmitResultIfAny();
    }

    // ====== callbacks internos ======

    private void OnDictationResult(string text, ConfidenceLevel confidence)
    {
        Debug.Log($"[SpeechToText] Resultado: {text} (conf: {confidence})");
        currentSessionText = text;
        lastRecognizedText = text;
    }

    private void OnDictationComplete(DictationCompletionCause cause)
    {
        Debug.Log($"[SpeechToText] DictationComplete: {cause}");
        EmitResultIfAny();
    }

    private void OnDictationError(string error, int hresult)
    {
        Debug.LogError($"[SpeechToText] ERROR: {error}; HResult = {hresult}");
        EmitResultIfAny();
    }

    private void EmitResultIfAny()
{
    // Aunque no haya texto, queremos notificar a VoiceDecisionManager
    // para que pueda mostrar el mensaje de "no se entendió" y reintentar.
    if (!string.IsNullOrEmpty(currentSessionText))
    {
        Debug.Log($"[SpeechToText] Emitting OnSpeechRecognized: {currentSessionText}");
        OnSpeechRecognized?.Invoke(currentSessionText);
    }
    else
    {
        Debug.Log("[SpeechToText] No hay texto reconocido. Emitting vacío para que el sistema pueda reintentar.");
        OnSpeechRecognized?.Invoke(string.Empty);   // 👈 ANTES aquí no llamábamos nada
    }

    currentSessionText = "";
}
}
