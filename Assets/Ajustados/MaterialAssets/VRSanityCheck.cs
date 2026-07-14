using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Linha abaixo: Precisamos desta biblioteca para achar o gerenciador de UI do Unity
using UnityEngine.EventSystems;

// A classe precisa ter o mesmo nome do arquivo que você criou
public class VRSanityCheck : MonoBehaviour
{
    // O método Start roda no primeiro frame do mapa. Ideal para injeção e checagem de dependências
    private void Start()
    {
        ExecutarDiagnosticoGeral();
    }

    // Isolamos a lógica em uma função privada para manter a organização da memória e facilitar a leitura
    private void ExecutarDiagnosticoGeral()
    {
        Debug.Log("<color=cyan>--- INICIANDO DIAGNÓSTICO DO MAPA VR ---</color>");

        // 1. Checagem da Câmera (O Olho do Canvas)
        if (Camera.main == null)
        {
            Debug.LogError("[FALHA CRÍTICA] Nenhuma câmera com a Tag 'MainCamera' encontrada! O Canvas no modo World Space não vai funcionar.");
        }
        else
        {
            Debug.Log($"[OK] Câmera principal conectada: {Camera.main.name}");
        }

        // 2. Checagem do Event System (O Juiz dos Cliques)
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            Debug.LogError("[FALHA CRÍTICA] Nenhum EventSystem na cena! Os botões e a UI estão completamente mortos.");
        }
        else
        {
            Debug.Log($"[OK] EventSystem encontrado no objeto: {eventSystem.gameObject.name}");
        }

        // 3. Checagem do Hardware Base (O Cérebro do Meta)
        OVRManager ovrManager = FindObjectOfType<OVRManager>();
        if (ovrManager == null)
        {
            Debug.LogError("[FALHA CRÍTICA] OVRManager ausente na hierarquia! O Quest não sabe se deve ler as mãos ou os controles.");
        }
        else
        {
            Debug.Log($"[OK] OVRManager detectado no objeto: {ovrManager.gameObject.name}");
        }

        Debug.Log("<color=cyan>--- FIM DO DIAGNÓSTICO ---</color>");
    }
}
// Fim do script