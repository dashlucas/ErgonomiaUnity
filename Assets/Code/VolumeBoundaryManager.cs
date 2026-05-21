using UnityEngine;

public class VolumeBoundaryManager : MonoBehaviour
{
    [Header("Referências")]
    public Transform playerRig;
    public Transform playerHead;
    public BoxCollider safeVolume;
    public Transform teleportAnchor;

    // Flag de segurança para o Frame 0
    private bool isTrackingReady = false;

    void Start()
    {
        // aguarda 2 segundos para o Quest ligar as câmeras e achar a cabeça do jogador
        Invoke(nameof(EnableBoundary), 2f);
    }

    void EnableBoundary()
    {
        isTrackingReady = true;
        Debug.Log("[Boundary] Tracking estabelecido. Sistema de colisão ativado.");
    }

    void Update()
    {
        // Se o tracking ainda não iniciou, ou se falta linkar algo no Inspector, aborta o frame
        if (!isTrackingReady || playerRig == null || playerHead == null || safeVolume == null || teleportAnchor == null) return;

        if (!safeVolume.bounds.Contains(playerHead.position))
        {
            TeleportPlayer();
        }
    }

    void TeleportPlayer()
    {
        Vector3 physicalOffset = playerHead.position - playerRig.position;
        physicalOffset.y = 0;

        Vector3 safePosition = teleportAnchor.position - physicalOffset;
        safePosition.y = playerRig.position.y;

        playerRig.position = safePosition;
        Debug.LogWarning("[Boundary] A cabeça do jogador saiu da malha. Sistema resetado.");
    }
}