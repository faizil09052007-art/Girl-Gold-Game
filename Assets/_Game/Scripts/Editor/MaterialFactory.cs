using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CityAdventure.Editor
{
    public static class MaterialFactory
    {
        public static Dictionary<string, Material> CreateOrLoadAllMaterials(string folder)
        {
            var dict = new Dictionary<string, Material>();

            Shader standardShader = Shader.Find("Standard");
            if (standardShader == null)
            {
                standardShader = Shader.Find("Universal Render Pipeline/Lit");
            }
            if (standardShader == null)
            {
                standardShader = Shader.Find("Diffuse");
            }

            // Environment
            dict["Mat_Road"] = GetOrCreate(folder, "Mat_Road", standardShader, new Color(0.18f, 0.18f, 0.20f), 0f, 0.15f);
            dict["Mat_RoadMarkingYellow"] = GetOrCreate(folder, "Mat_RoadMarkingYellow", standardShader, new Color(0.95f, 0.78f, 0.08f), 0f, 0.3f);
            dict["Mat_RoadMarkingWhite"] = GetOrCreate(folder, "Mat_RoadMarkingWhite", standardShader, new Color(0.95f, 0.95f, 0.95f), 0f, 0.3f);
            dict["Mat_Sidewalk"] = GetOrCreate(folder, "Mat_Sidewalk", standardShader, new Color(0.72f, 0.72f, 0.74f), 0f, 0.2f);
            dict["Mat_Grass"] = GetOrCreate(folder, "Mat_Grass", standardShader, new Color(0.24f, 0.52f, 0.20f), 0f, 0.1f);
            dict["Mat_TreeBark"] = GetOrCreate(folder, "Mat_TreeBark", standardShader, new Color(0.38f, 0.25f, 0.15f), 0f, 0.15f);
            dict["Mat_TreeFoliage"] = GetOrCreate(folder, "Mat_TreeFoliage", standardShader, new Color(0.20f, 0.58f, 0.22f), 0f, 0.1f);
            dict["Mat_FlowerRed"] = GetOrCreate(folder, "Mat_FlowerRed", standardShader, new Color(0.90f, 0.15f, 0.22f), 0f, 0.2f);
            dict["Mat_FlowerYellow"] = GetOrCreate(folder, "Mat_FlowerYellow", standardShader, new Color(0.95f, 0.85f, 0.12f), 0f, 0.2f);
            dict["Mat_FlowerPurple"] = GetOrCreate(folder, "Mat_FlowerPurple", standardShader, new Color(0.62f, 0.28f, 0.78f), 0f, 0.2f);

            // Architecture
            dict["Mat_BuildingConcrete"] = GetOrCreate(folder, "Mat_BuildingConcrete", standardShader, new Color(0.82f, 0.80f, 0.76f), 0f, 0.2f);
            dict["Mat_BuildingBrick"] = GetOrCreate(folder, "Mat_BuildingBrick", standardShader, new Color(0.65f, 0.30f, 0.22f), 0f, 0.15f);
            dict["Mat_BuildingGlass"] = GetOrCreate(folder, "Mat_BuildingGlass", standardShader, new Color(0.32f, 0.58f, 0.76f), 0.3f, 0.85f);
            dict["Mat_Roof"] = GetOrCreate(folder, "Mat_Roof", standardShader, new Color(0.25f, 0.26f, 0.30f), 0f, 0.25f);
            dict["Mat_AwningRed"] = GetOrCreate(folder, "Mat_AwningRed", standardShader, new Color(0.85f, 0.15f, 0.18f), 0f, 0.25f);
            dict["Mat_AwningBlue"] = GetOrCreate(folder, "Mat_AwningBlue", standardShader, new Color(0.18f, 0.45f, 0.82f), 0f, 0.25f);
            dict["Mat_Streetlamp"] = GetOrCreate(folder, "Mat_Streetlamp", standardShader, new Color(0.20f, 0.22f, 0.24f), 0.6f, 0.65f);

            // Emissive & Special
            dict["Mat_EmissiveLight"] = GetOrCreateEmissive(folder, "Mat_EmissiveLight", standardShader, new Color(1.0f, 0.95f, 0.75f), new Color(1.2f, 1.0f, 0.7f));
            dict["Mat_HazardStripe"] = GetOrCreate(folder, "Mat_HazardStripe", standardShader, new Color(0.95f, 0.55f, 0.05f), 0f, 0.3f);
            dict["Mat_ObstacleMetal"] = GetOrCreate(folder, "Mat_ObstacleMetal", standardShader, new Color(0.32f, 0.32f, 0.34f), 0.5f, 0.5f);
            dict["Mat_GoldCoin"] = GetOrCreate(folder, "Mat_GoldCoin", standardShader, new Color(1.0f, 0.84f, 0.12f), 0.88f, 0.88f);
            dict["Mat_FountainWater"] = GetOrCreate(folder, "Mat_FountainWater", standardShader, new Color(0.22f, 0.68f, 0.88f), 0.2f, 0.92f);
            dict["Mat_BenchWood"] = GetOrCreate(folder, "Mat_BenchWood", standardShader, new Color(0.52f, 0.32f, 0.18f), 0f, 0.25f);

            // Female Character
            dict["Mat_Skin"] = GetOrCreate(folder, "Mat_Skin", standardShader, new Color(0.93f, 0.75f, 0.64f), 0f, 0.2f);
            dict["Mat_Hair"] = GetOrCreate(folder, "Mat_Hair", standardShader, new Color(0.28f, 0.16f, 0.10f), 0f, 0.35f);
            dict["Mat_Jacket"] = GetOrCreate(folder, "Mat_Jacket", standardShader, new Color(0.78f, 0.18f, 0.22f), 0.05f, 0.3f);
            dict["Mat_Top"] = GetOrCreate(folder, "Mat_Top", standardShader, new Color(0.95f, 0.95f, 0.95f), 0f, 0.2f);
            dict["Mat_Jeans"] = GetOrCreate(folder, "Mat_Jeans", standardShader, new Color(0.22f, 0.36f, 0.58f), 0f, 0.2f);
            dict["Mat_Sneakers"] = GetOrCreate(folder, "Mat_Sneakers", standardShader, new Color(0.96f, 0.96f, 0.96f), 0f, 0.4f);
            dict["Mat_Sole"] = GetOrCreate(folder, "Mat_Sole", standardShader, new Color(0.88f, 0.18f, 0.18f), 0f, 0.3f);
            dict["Mat_Eyes"] = GetOrCreate(folder, "Mat_Eyes", standardShader, new Color(0.12f, 0.12f, 0.14f), 0.1f, 0.9f);

            // Enemy
            dict["Mat_EnemyCoat"] = GetOrCreate(folder, "Mat_EnemyCoat", standardShader, new Color(0.14f, 0.14f, 0.16f), 0.1f, 0.25f);
            dict["Mat_EnemyPants"] = GetOrCreate(folder, "Mat_EnemyPants", standardShader, new Color(0.10f, 0.10f, 0.12f), 0f, 0.2f);
            dict["Mat_EnemyVisor"] = GetOrCreateEmissive(folder, "Mat_EnemyVisor", standardShader, new Color(1.0f, 0.1f, 0.15f), new Color(2.5f, 0.15f, 0.2f));
            dict["Mat_EnemyBoots"] = GetOrCreate(folder, "Mat_EnemyBoots", standardShader, new Color(0.08f, 0.08f, 0.09f), 0.2f, 0.4f);

#if UNITY_EDITOR
            AssetDatabase.SaveAssets();
#endif
            return dict;
        }

        private static Material GetOrCreate(string folder, string name, Shader shader, Color albedo, float metallic, float smoothness)
        {
            string path = $"{folder}/{name}.mat";
#if UNITY_EDITOR
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                mat.name = name;
                mat.color = albedo;
                if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
                mat.color = albedo;
                if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
                EditorUtility.SetDirty(mat);
            }
            return mat;
#else
            Material m = new Material(shader);
            m.name = name;
            m.color = albedo;
            return m;
#endif
        }

        private static Material GetOrCreateEmissive(string folder, string name, Shader shader, Color albedo, Color emission)
        {
            string path = $"{folder}/{name}.mat";
#if UNITY_EDITOR
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                mat.name = name;
                mat.color = albedo;
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
                mat.color = albedo;
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission);
                EditorUtility.SetDirty(mat);
            }
            return mat;
#else
            Material m = new Material(shader);
            m.name = name;
            m.color = albedo;
            return m;
#endif
        }
    }
}
