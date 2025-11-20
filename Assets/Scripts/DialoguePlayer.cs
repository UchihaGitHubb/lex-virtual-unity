using System.Collections;
using UnityEngine;
using TMPro;

public class DialoguePlayer : MonoBehaviour
{
    [Header("DEBUG")]
    [Tooltip("Si está activo, salta todo el diálogo y va directo al primer nodo.")]
    public bool debugSkipDialogue = false;
    
    [Header("UI")]
    public TextMeshProUGUI dialogText;
    public TextMeshProUGUI option1Text;
    public TextMeshProUGUI option2Text;
    public TextMeshProUGUI option3Text;

    public Color defaultOptionColor = Color.white;
    public Color selectedOptionColor = Color.yellow;

    [Header("Audio Sources")]
    public AudioSource juezSource;
    public AudioSource victimaSource;

    [Header("Animación Víctima")]
    public Animator victimaAnimator;
    private const string PARAM_IS_TALKING_VICTIM = "IsTalking";

    [Header("Animación Juez")]
    public Animator juezAnimator;
    [Tooltip("Nombre del estado de Idle en el Animator del juez.")]
    public string juezIdleStateName = "Idle";
    [Tooltip("Nombre del estado de Talking en el Animator del juez.")]
    public string juezTalkingStateName = "Talking";

    [Header("Sistemas externos")]
    public VoiceDecisionManager voiceDecisionManager;

    [Header("Clips Juez")]
    public AudioClip juezApertura;
    public AudioClip juezPrimerNodo;
    public AudioClip juezSegundoNodo;
    public AudioClip juezAdvertencia;
    public AudioClip juezCierre;
    [Tooltip("Advertencia final del juez en el último nodo (opción muy incorrecta).")]
    public AudioClip juezFinalAdvertencia;

    [Header("Clips Victima (relato)")]
    public AudioClip victimaPresentacion;
    public AudioClip victimaHechos;
    public AudioClip victimaConsecuencias; // por si lo usas luego
    public AudioClip victimaDetalles;
    public AudioClip victimaCierre;

    [Header("Clips Reacciones Victima (nodos 1 y 2)")]
    public AudioClip victimaReaccionPositiva;
    public AudioClip victimaReaccionNegativaLeve;
    public AudioClip victimaReaccionNegativaFuerte;

    [Header("Clips Reacciones FINALES (nodo 3)")]
    public AudioClip victimaFinalPos;
    public AudioClip victimaFinalNegLeve;
    public AudioClip victimaFinalNegFuerte;

    private void Start()
    {
        HideOptions();
        StartCoroutine(PlayCaseFlow());
    }

    // ================== FLUJO PRINCIPAL – INTRO + NODO 1 ==================
    private IEnumerator PlayCaseFlow()
    {
        if (debugSkipDialogue)
        {
            Debug.Log("DEBUG: saltando diálogo del juez y la víctima. Mostrando primer nodo directamente.");

            ShowFirstNodeOptions();

            if (voiceDecisionManager != null)
                voiceDecisionManager.StartFirstNode();
            else
                Debug.LogError("DialoguePlayer: VoiceDecisionManager no asignado en el inspector.");

            yield break;
        }

        // 1) Apertura del juez
        dialogText.text = "Siendo las nueve y quince de la mañana, damos inicio a la audiencia...";
        if (juezSource != null && juezApertura != null)
        {
            juezSource.clip = juezApertura;
            juezSource.Play();

            StartJuezTalkingForClip(juezApertura);

            yield return new WaitForSeconds(juezApertura.length + 0.5f);
        }

        // 2) Víctima – presentación
        yield return PlayVictimClipWithTalking(
            victimaPresentacion,
            "Buenas tardes, su señoría. Yo soy Jorge López. Tengo un minimarket desde hace dieciocho años."
        );

        // 3) Víctima – hechos iniciales
        yield return PlayVictimClipWithTalking(
            victimaHechos,
            "El día doce de marzo, alrededor de las ocho y treinta de la noche, estaba cerrando el local..."
        );

        // 4) Juez da paso al PRIMER nodo
        dialogText.text = "Abogado defensor, puede realizar sus preguntas.";

        if (juezSource != null && juezPrimerNodo != null)
        {
            juezSource.clip = juezPrimerNodo;
            juezSource.Play();

            StartJuezTalkingForClip(juezPrimerNodo);

            yield return new WaitForSeconds(juezPrimerNodo.length + 0.1f);
        }

        // 5) Mostrar opciones del PRIMER nodo
        ShowFirstNodeOptions();

        // 6) Arrancar el sistema de voz para el primer nodo
        if (voiceDecisionManager != null)
            voiceDecisionManager.StartFirstNode();
        else
            Debug.LogError("DialoguePlayer: VoiceDecisionManager no asignado en el inspector.");
    }

    // ================== SECUENCIA PARA EL SEGUNDO NODO ==================
    public void StartSecondNodeSequence()
    {
        StartCoroutine(SecondNodeSequence());
    }

    private IEnumerator SecondNodeSequence()
    {
        // 1) Esperar a que termine lo que esté sonando
        if (victimaSource != null && victimaSource.clip != null && victimaSource.isPlaying)
        {
            yield return new WaitForSeconds(victimaSource.clip.length + 0.1f);
        }

        if (juezSource != null && juezSource.clip != null && juezSource.isPlaying)
        {
            yield return new WaitForSeconds(juezSource.clip.length + 0.1f);
        }

        // 2) Víctima da más detalles
        yield return PlayVictimClipWithTalking(
            victimaDetalles,
            "En cuanto al arma, parecía una pistola plateada, pero no sé si era real. " +
            "El ladrón llevaba guantes negros y su voz era ronca. Al salir, escuché una moto encenderse. " +
            "Creo que no estaba solo."
        );

        // 3) Juez habilita el SEGUNDO nodo
        dialogText.text = "Puede continuar, abogado.";

        if (juezSource != null && juezSegundoNodo != null)
        {
            juezSource.clip = juezSegundoNodo;
            juezSource.Play();

            StartJuezTalkingForClip(juezSegundoNodo);

            yield return new WaitForSeconds(juezSegundoNodo.length + 0.1f);
        }

        // 4) Mostrar opciones del SEGUNDO nodo
        ShowSecondNodeOptions();

        // 5) Activar el sistema de voz otra vez
        if (voiceDecisionManager != null)
            voiceDecisionManager.StartFirstNode();
        else
            Debug.LogError("DialoguePlayer: VoiceDecisionManager no asignado en el inspector (segundo nodo).");
    }

    // ================== SECUENCIA PARA EL TERCER NODO ==================
    public void StartThirdNodeSequence()
    {
        StartCoroutine(ThirdNodeSequence());
    }

    private IEnumerator ThirdNodeSequence()
    {
        // 1) Esperar a que termine lo que esté sonando
        if (victimaSource != null && victimaSource.clip != null && victimaSource.isPlaying)
        {
            yield return new WaitForSeconds(victimaSource.clip.length + 0.1f);
        }

        if (juezSource != null && juezSource.clip != null && juezSource.isPlaying)
        {
            yield return new WaitForSeconds(juezSource.clip.length + 0.1f);
        }

        // 2) Víctima – cierre
        yield return PlayVictimClipWithTalking(
            victimaCierre,
            "Eso es todo lo que recuerdo, su señoría."
        );

        // 3) Juez invita a la última intervención (solo texto aquí)
        dialogText.text = "Abogado, formule su última intervención.";

        // 4) Mostrar opciones del TERCER nodo
        ShowThirdNodeOptions();

        // 5) Activar el sistema de voz para el tercer nodo
        if (voiceDecisionManager != null)
            voiceDecisionManager.StartFirstNode();
        else
            Debug.LogError("DialoguePlayer: VoiceDecisionManager no asignado en el inspector (tercer nodo).");
    }

    // ================== UTILIDAD: VÍCTIMA HABLANDO ==================
    private IEnumerator PlayVictimClipWithTalking(AudioClip clip, string subtitle)
    {
        if (clip == null || victimaSource == null)
            yield break;

        dialogText.text = subtitle;

        victimaSource.clip = clip;
        victimaSource.Play();

        if (victimaAnimator != null)
            victimaAnimator.SetBool(PARAM_IS_TALKING_VICTIM, true);

        yield return new WaitForSeconds(clip.length + 0.1f);

        if (victimaAnimator != null)
            victimaAnimator.SetBool(PARAM_IS_TALKING_VICTIM, false);
    }

    // ================== UTILIDAD: JUEZ HABLANDO (CAMBIO DIRECTO DE ESTADOS) ==================
    public void StartJuezTalkingForClip(AudioClip clip)
    {
        if (juezAnimator == null || clip == null)
            return;

        StartCoroutine(JuezTalkingForSeconds(clip.length));
    }

    private IEnumerator JuezTalkingForSeconds(float seconds)
    {
        // Pasar directamente al estado de Talking
        if (!string.IsNullOrEmpty(juezTalkingStateName))
        {
            juezAnimator.CrossFade(juezTalkingStateName, 0.05f);
        }

        yield return new WaitForSeconds(seconds + 0.05f);

        // Volver al estado Idle
        if (!string.IsNullOrEmpty(juezIdleStateName))
        {
            juezAnimator.CrossFade(juezIdleStateName, 0.05f);
        }
    }

    // ================== OPCIONES DE UI ==================
    public void HideOptions()
    {
        if (option1Text != null) option1Text.gameObject.SetActive(false);
        if (option2Text != null) option2Text.gameObject.SetActive(false);
        if (option3Text != null) option3Text.gameObject.SetActive(false);
    }

    public void ShowOptions()
    {
        if (option1Text != null)
        {
            option1Text.gameObject.SetActive(true);
            option1Text.color = defaultOptionColor;
        }

        if (option2Text != null)
        {
            option2Text.gameObject.SetActive(true);
            option2Text.color = defaultOptionColor;
        }

        if (option3Text != null)
        {
            option3Text.gameObject.SetActive(true);
            option3Text.color = defaultOptionColor;
        }
    }

    public void ShowFirstNodeOptions()
    {
        if (option1Text != null)
            option1Text.text = "Su señoría, solicito que la víctima indique la hora exacta del suceso.";

        if (option2Text != null)
            option2Text.text = "Su señoría, considero irrelevante el testimonio de la víctima.";

        if (option3Text != null)
            option3Text.text = "No tengo preguntas por el momento.";

        ShowOptions();
    }

    public void ShowSecondNodeOptions()
    {
        if (option1Text != null)
            option1Text.text = "Señor López, ¿podría describir mejor la voz del agresor?";

        if (option2Text != null)
            option2Text.text = "¿Está seguro de que realmente escuchó una moto?";

        if (option3Text != null)
            option3Text.text = "¿Por qué no lo persiguió si solo tenía una pistola?";

        ShowOptions();
    }

    public void ShowThirdNodeOptions()
    {
        if (option1Text != null)
            option1Text.text = "¿Desea agregar algo más para el expediente?";

        if (option2Text != null)
            option2Text.text = "Creo que su testimonio tiene algunas inconsistencias.";

        if (option3Text != null)
            option3Text.text = "¿Está completamente seguro de cada detalle que ha mencionado?";

        ShowOptions();
    }

    // ================== REACCIONES DE LA VÍCTIMA (NODOS 1 y 2) ==================
    public void VictimaReactPositiva()
    {
        if (victimaAnimator != null)
            victimaAnimator.SetTrigger("ReactHappy");

        if (victimaSource != null && victimaReaccionPositiva != null)
        {
            victimaSource.clip = victimaReaccionPositiva;
            StartCoroutine(PlayReactionNoTalking());
        }
    }

    public void VictimaReactNegativaLeve()
    {
        if (victimaAnimator != null)
            victimaAnimator.SetTrigger("ReactMedium");

        if (victimaSource != null && victimaReaccionNegativaLeve != null)
        {
            victimaSource.clip = victimaReaccionNegativaLeve;
            StartCoroutine(PlayReactionNoTalking());
        }
    }

    public void VictimaReactNegativaFuerte()
    {
        if (victimaAnimator != null)
            victimaAnimator.SetTrigger("ReactStrong");

        if (victimaSource != null && victimaReaccionNegativaFuerte != null)
        {
            victimaSource.clip = victimaReaccionNegativaFuerte;
            StartCoroutine(PlayReactionNoTalking());
        }
    }

    // ================== REACCIONES FINALES (NODO 3) ==================
    public void VictimaReactFinalPositiva()
    {
        if (victimaAnimator != null)
            victimaAnimator.SetTrigger("ReactHappy");

        if (victimaSource != null && victimaFinalPos != null)
        {
            victimaSource.clip = victimaFinalPos;
            StartCoroutine(PlayReactionNoTalking());
        }
    }

    public void VictimaReactFinalNegativaLeve()
    {
        if (victimaAnimator != null)
            victimaAnimator.SetTrigger("ReactMedium");

        if (victimaSource != null && victimaFinalNegLeve != null)
        {
            victimaSource.clip = victimaFinalNegLeve;
            StartCoroutine(PlayReactionNoTalking());
        }
    }

    public void VictimaReactFinalNegativaFuerte()
    {
        if (victimaAnimator != null)
            victimaAnimator.SetTrigger("ReactStrong");

        if (victimaSource != null && victimaFinalNegFuerte != null)
        {
            victimaSource.clip = victimaFinalNegFuerte;
            StartCoroutine(PlayReactionNoTalking());
        }
    }

    private IEnumerator PlayReactionNoTalking()
    {
        if (victimaSource == null || victimaSource.clip == null)
            yield break;

        victimaSource.Play();
        yield return new WaitForSeconds(victimaSource.clip.length + 0.1f);
    }

    // ================== POST-SELECCIÓN DE OPCIÓN ==================
    public void OnOptionChosen(int index)
    {
        if (option1Text != null) option1Text.color = defaultOptionColor;
        if (option2Text != null) option2Text.color = defaultOptionColor;
        if (option3Text != null) option3Text.color = defaultOptionColor;

        if (index == 0 && option1Text != null) option1Text.color = selectedOptionColor;
        if (index == 1 && option2Text != null) option2Text.color = selectedOptionColor;
        if (index == 2 && option3Text != null) option3Text.color = selectedOptionColor;

        StartCoroutine(HideOptionsAfterDelay(1.5f));
    }

    private IEnumerator HideOptionsAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideOptions();
    }
}
