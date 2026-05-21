using UnityEngine;

[ExecuteAlways]
public class LocalZBobbingPointer : MonoBehaviour
{
    [Header("Configuração Visual")]
    public Transform visualGeometry;
    public float amplitude = 0.2f;
    public float speed = 3f;

    void Start()
    {
        // Pega a malha filha automaticamente
        if (visualGeometry == null && transform.childCount > 0)
        {
            visualGeometry = transform.GetChild(0);
        }
    }

    void Update()
    {
        if (visualGeometry == null) return;

        // Controle de tempo para animar tanto no Play quanto no Editor
        float currentTime = Application.isPlaying ? Time.time : Time.realtimeSinceStartup;

        float offset = Mathf.Sin(currentTime * speed) * amplitude;

        // A MÁGICA: Usamos transform.forward (o eixo Z do objeto Pai)
        // A malha agora desliza exatamente na direção em que o Pai está apontando
        visualGeometry.position = transform.position + (transform.forward * offset);
    }
}