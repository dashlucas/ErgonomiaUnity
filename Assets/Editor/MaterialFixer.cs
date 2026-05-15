using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;
using System.IO;

public class MaterialFixer : EditorWindow
{
    [MenuItem("Tools/Lathe Project/Fix Missing Materials")]
    public static void ShowWindow()
    {
        GetWindow<MaterialFixer>("Material Fixer");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Fix Materials in Selected Objects"))
        {
            FixMaterials();
        }
    }

    private void FixMaterials()
    {
        // 1. Mapeia todos os materiais extraídos do projeto por nome (case-insensitive)
        Dictionary<string, Material> projectMaterials = new Dictionary<string, Material>(
            StringComparer.OrdinalIgnoreCase
        );
        Dictionary<string, List<Material>> fbxMaterialsCache = new Dictionary<
            string,
            List<Material>
        >(StringComparer.OrdinalIgnoreCase);
        string[] matGuids = AssetDatabase.FindAssets("t:Material");

        foreach (string guid in matGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null)
            {
                string key = NormalizeMaterialName(mat.name);
                if (!projectMaterials.ContainsKey(key))
                {
                    projectMaterials.Add(key, mat);
                }
            }
        }

        // 2. Itera sobre os objetos selecionados na Hierarchy
        GameObject[] selectedObjects = Selection.gameObjects;
        int fixedCount = 0;
        int unresolvedCount = 0;

        foreach (GameObject go in selectedObjects)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                Material[] sharedMats = renderer.sharedMaterials;
                bool changed = false;

                for (int i = 0; i < sharedMats.Length; i++)
                {
                    string expectedName = GetExpectedMaterialName(
                        renderer,
                        sharedMats[i],
                        i,
                        fbxMaterialsCache
                    );

                    if (
                        !string.IsNullOrEmpty(expectedName)
                        && projectMaterials.TryGetValue(expectedName, out Material replacement)
                    )
                    {
                        if (sharedMats[i] != replacement)
                        {
                            sharedMats[i] = replacement;
                            changed = true;
                        }
                    }
                    else if (sharedMats[i] == null)
                    {
                        unresolvedCount++;
                    }
                }

                if (changed)
                {
                    renderer.sharedMaterials = sharedMats;
                    EditorUtility.SetDirty(renderer);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                    fixedCount++;
                }
            }
        }

        Debug.Log(
            $"<color=green>Sucesso!</color> Materiais corrigidos em {fixedCount} renderers. Slots não resolvidos: {unresolvedCount}."
        );
    }

    private static string NormalizeMaterialName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return name;
        }

        // Remove sufixo de instância para aumentar a taxa de acerto
        const string instanceSuffix = " (Instance)";
        if (name.EndsWith(instanceSuffix))
        {
            name = name.Substring(0, name.Length - instanceSuffix.Length);
        }

        return name.Trim();
    }

    private static string GetExpectedMaterialName(
        Renderer renderer,
        Material current,
        int materialIndex,
        Dictionary<string, List<Material>> fbxMaterialsCache
    )
    {
        if (current != null)
        {
            return NormalizeMaterialName(current.name);
        }

        Mesh sourceMesh = GetSourceMesh(renderer);
        if (sourceMesh == null)
        {
            return null;
        }

        string meshPath = AssetDatabase.GetAssetPath(sourceMesh);
        if (string.IsNullOrEmpty(meshPath))
        {
            return null;
        }

        if (!fbxMaterialsCache.TryGetValue(meshPath, out List<Material> fbxMaterials))
        {
            fbxMaterials = LoadFbxMaterials(meshPath);
            fbxMaterialsCache[meshPath] = fbxMaterials;
        }

        if (fbxMaterials != null && materialIndex >= 0 && materialIndex < fbxMaterials.Count)
        {
            Material fbxMaterial = fbxMaterials[materialIndex];
            return fbxMaterial != null ? NormalizeMaterialName(fbxMaterial.name) : null;
        }

        return null;
    }

    private static Mesh GetSourceMesh(Renderer renderer)
    {
        MeshFilter meshFilter = renderer.GetComponent<MeshFilter>();
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            return meshFilter.sharedMesh;
        }

        SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
        if (skinnedMeshRenderer != null && skinnedMeshRenderer.sharedMesh != null)
        {
            return skinnedMeshRenderer.sharedMesh;
        }

        return null;
    }

    private static List<Material> LoadFbxMaterials(string fbxPath)
    {
        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
        List<Material> materials = new List<Material>();

        if (assets == null)
        {
            return materials;
        }

        foreach (UnityEngine.Object asset in assets)
        {
            Material material = asset as Material;
            if (material != null)
            {
                materials.Add(material);
            }
        }

        return materials;
    }
}
