using UnityEngine;

// For�a a Unity a garantir que o objeto tenha um Rigidbody, evitando erros no console
[RequireComponent(typeof(Rigidbody))]
public class OutOfBoundsRespawn : MonoBehaviour
{
    [Header("Configura��o de Queda")]
    [Tooltip("A altura (Y global) limite. Se o objeto descer mais que isso, ele reseta.")]
    public float killZHeight = -2.0f;

    // Vari�veis para guardar o estado original
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Rigidbody rb;

    void Start()
    {
        // 1. Tira uma "foto" das coordenadas exatas no frame zero
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        // 2. Guarda a refer�ncia da f�sica para uso futuro
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Verifica��o matem�tica extremamente leve. 
        // N�o usa colisores invis�veis, apenas l� o vetor Y.
        if (transform.position.y < killZHeight)
        {
            RespawnObject();
        }
    }

    void RespawnObject()
    {
        // Devolve o objeto para as coordenadas originais
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        // Se voc� n�o zerar os vetores de velocidade, o objeto vai reaparecer 
        // caindo e vai atravessar os colisores da bancada.
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log($"[Respawn] O objeto {name} caiu do mundo e foi resetado em seguran�a.");
    }
}