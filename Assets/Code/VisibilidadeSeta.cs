using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // Biblioteca vital para ler os inputs do Quest

public class ArrowVisibilityManager : MonoBehaviour
{
    [Header("Configura��o Visual")]
    [Tooltip("Arraste a malha 3D da seta aqui")]
    public GameObject visualGeometry;

    [Header("Comportamento")]
    [Tooltip("Marque se a seta NUNCA mais deve reaparecer ap�s soltar o objeto")]
    public bool hidePermanently = false;

    // Usamos XRBaseInteractable porque ele abrange tanto Grab quanto Simple interacts
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;

    void Start()
    {
        // Pega a malha filha automaticamente se voc� esquecer de linkar no Inspector
        if (visualGeometry == null && transform.childCount > 0)
        {
            visualGeometry = transform.GetChild(0).gameObject;
        }

        // Busca a l�gica de f�sica VR no objeto pai (a panela)
        interactable = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

        if (interactable != null)
        {
            // "AddListener" � o C# dizendo � Unity: quando o evento ocorrer, rode a minha fun��o
            interactable.selectEntered.AddListener(OnGrab);
            interactable.selectExited.AddListener(OnRelease);
        }
        else
        {
            Debug.LogWarning($"[ArrowVisibility] Seta {name} n�o encontrou um XRGrabInteractable no objeto pai.");
        }
    }

    // Parte did�tica essencial de C++ e C#: Preven��o de Memory Leaks
    void OnDestroy()
    {
        // Se este objeto for destru�do, DEVEMOS avisar a panela para parar de tentar avisar a seta.
        // Se n�o removermos o Listener, a mem�ria vai tentar acessar um ponteiro fantasma.
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnGrab);
            interactable.selectExited.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (visualGeometry != null)
        {
            visualGeometry.SetActive(false); // Seta fica invis�vel
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (visualGeometry != null && !hidePermanently)
        {
            visualGeometry.SetActive(true); // Seta volta a aparecer (se permitido)
        }
    }
}