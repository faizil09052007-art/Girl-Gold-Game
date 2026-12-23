using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CityAdventure.Editor
{
    public static class CharacterFactory
    {
        public static GameObject CreateFemalePlayer(Material[] materials, RuntimeAnimatorController animController = null)
        {
            // Root GameObject
            GameObject root = new GameObject("Player_Female");
            root.tag = "Player";

            // Character Controller
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 45f;

            // PlayerController
            PlayerController pc = root.AddComponent<PlayerController>();

            // PlayerHealth
            PlayerHealth health = root.AddComponent<PlayerHealth>();

            // Hierarchy container
            GameObject modelRoot = new GameObject("Model_Root");
            modelRoot.transform.SetParent(root.transform, false);

            // Extract materials
            Material matSkin = FindMaterial(materials, "Mat_Skin");
            Material matHair = FindMaterial(materials, "Mat_Hair");
            Material matJacket = FindMaterial(materials, "Mat_Jacket");
            Material matTop = FindMaterial(materials, "Mat_Top");
            Material matJeans = FindMaterial(materials, "Mat_Jeans");
            Material matSneakers = FindMaterial(materials, "Mat_Sneakers");
            Material matSole = FindMaterial(materials, "Mat_Sole");
            Material matEyes = FindMaterial(materials, "Mat_Eyes");

            // Bone: Pelvis (hips) at y=0.9m
            GameObject pelvis = new GameObject("Pelvis");
            pelvis.transform.SetParent(modelRoot.transform, false);
            pelvis.transform.localPosition = new Vector3(0f, 0.92f, 0f);

            // Pelvis geometry (hips / lower jacket / belt)
            CreateBoxMeshPart("Pelvis_Mesh", pelvis.transform, new Vector3(0f, 0.02f, 0f), new Vector3(0.32f, 0.16f, 0.22f), matJeans);

            // Bone: Spine
            GameObject spine = new GameObject("Spine");
            spine.transform.SetParent(pelvis.transform, false);
            spine.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            CreateBoxMeshPart("Spine_Mesh", spine.transform, new Vector3(0f, 0.08f, 0f), new Vector3(0.30f, 0.18f, 0.20f), matTop);

            // Bone: Chest (jacket)
            GameObject chest = new GameObject("Chest");
            chest.transform.SetParent(spine.transform, false);
            chest.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            CreateBoxMeshPart("Chest_Mesh", chest.transform, new Vector3(0f, 0.10f, 0f), new Vector3(0.34f, 0.22f, 0.23f), matJacket);
            // Zipper / Inner shirt accent
            CreateBoxMeshPart("Jacket_ShirtAccent", chest.transform, new Vector3(0f, 0.10f, 0.11f), new Vector3(0.12f, 0.20f, 0.02f), matTop);

            // Bone: Neck
            GameObject neck = new GameObject("Neck");
            neck.transform.SetParent(chest.transform, false);
            neck.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            CreateCylinderMeshPart("Neck_Mesh", neck.transform, new Vector3(0f, 0.04f, 0f), new Vector3(0.10f, 0.06f, 0.10f), matSkin);

            // Bone: Head
            GameObject head = new GameObject("Head");
            head.transform.SetParent(neck.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.08f, 0f);

            // Head mesh
            CreateSphereMeshPart("Head_Mesh", head.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.24f, 0.26f, 0.24f), matSkin);
            // Hair (top/sides)
            CreateSphereMeshPart("Hair_Top", head.transform, new Vector3(0f, 0.18f, -0.02f), new Vector3(0.26f, 0.18f, 0.26f), matHair);
            // Ponytail
            CreateSphereMeshPart("Hair_Ponytail", head.transform, new Vector3(0f, 0.12f, -0.18f), new Vector3(0.12f, 0.26f, 0.14f), matHair);
            // Eyes
            CreateSphereMeshPart("Eye_Left", head.transform, new Vector3(-0.06f, 0.13f, 0.11f), new Vector3(0.04f, 0.04f, 0.02f), matEyes);
            CreateSphereMeshPart("Eye_Right", head.transform, new Vector3(0.06f, 0.13f, 0.11f), new Vector3(0.04f, 0.04f, 0.02f), matEyes);

            // Left Arm
            GameObject leftUpperArm = new GameObject("LeftUpperArm");
            leftUpperArm.transform.SetParent(chest.transform, false);
            leftUpperArm.transform.localPosition = new Vector3(-0.21f, 0.18f, 0f);
            CreateCapsuleMeshPart("LeftArm_Mesh", leftUpperArm.transform, new Vector3(0f, -0.12f, 0f), new Vector3(0.10f, 0.14f, 0.10f), matJacket);

            GameObject leftLowerArm = new GameObject("LeftLowerArm");
            leftLowerArm.transform.SetParent(leftUpperArm.transform, false);
            leftLowerArm.transform.localPosition = new Vector3(0f, -0.24f, 0f);
            CreateCapsuleMeshPart("LeftForearm_Mesh", leftLowerArm.transform, new Vector3(0f, -0.10f, 0f), new Vector3(0.09f, 0.13f, 0.09f), matJacket);
            CreateSphereMeshPart("LeftHand_Mesh", leftLowerArm.transform, new Vector3(0f, -0.23f, 0f), new Vector3(0.09f, 0.10f, 0.07f), matSkin);

            // Right Arm
            GameObject rightUpperArm = new GameObject("RightUpperArm");
            rightUpperArm.transform.SetParent(chest.transform, false);
            rightUpperArm.transform.localPosition = new Vector3(0.21f, 0.18f, 0f);
            CreateCapsuleMeshPart("RightArm_Mesh", rightUpperArm.transform, new Vector3(0f, -0.12f, 0f), new Vector3(0.10f, 0.14f, 0.10f), matJacket);

            GameObject rightLowerArm = new GameObject("RightLowerArm");
            rightLowerArm.transform.SetParent(rightUpperArm.transform, false);
            rightLowerArm.transform.localPosition = new Vector3(0f, -0.24f, 0f);
            CreateCapsuleMeshPart("RightForearm_Mesh", rightLowerArm.transform, new Vector3(0f, -0.10f, 0f), new Vector3(0.09f, 0.13f, 0.09f), matJacket);
            CreateSphereMeshPart("RightHand_Mesh", rightLowerArm.transform, new Vector3(0f, -0.23f, 0f), new Vector3(0.09f, 0.10f, 0.07f), matSkin);

            // Left Leg (Jeans)
            GameObject leftUpperLeg = new GameObject("LeftUpperLeg");
            leftUpperLeg.transform.SetParent(pelvis.transform, false);
            leftUpperLeg.transform.localPosition = new Vector3(-0.10f, -0.06f, 0f);
            CreateCapsuleMeshPart("LeftThigh_Mesh", leftUpperLeg.transform, new Vector3(0f, -0.19f, 0f), new Vector3(0.13f, 0.22f, 0.13f), matJeans);

            GameObject leftLowerLeg = new GameObject("LeftLowerLeg");
            leftLowerLeg.transform.SetParent(leftUpperLeg.transform, false);
            leftLowerLeg.transform.localPosition = new Vector3(0f, -0.42f, 0f);
            CreateCapsuleMeshPart("LeftShin_Mesh", leftLowerLeg.transform, new Vector3(0f, -0.19f, 0f), new Vector3(0.11f, 0.21f, 0.11f), matJeans);

            // Left Foot / Sneaker
            GameObject leftFoot = new GameObject("LeftFoot");
            leftFoot.transform.SetParent(leftLowerLeg.transform, false);
            leftFoot.transform.localPosition = new Vector3(0f, -0.41f, 0f);
            CreateBoxMeshPart("LeftShoe_Body", leftFoot.transform, new Vector3(0f, -0.03f, 0.05f), new Vector3(0.12f, 0.09f, 0.24f), matSneakers);
            CreateBoxMeshPart("LeftShoe_Sole", leftFoot.transform, new Vector3(0f, -0.07f, 0.05f), new Vector3(0.13f, 0.03f, 0.25f), matSole);

            // Right Leg (Jeans)
            GameObject rightUpperLeg = new GameObject("RightUpperLeg");
            rightUpperLeg.transform.SetParent(pelvis.transform, false);
            rightUpperLeg.transform.localPosition = new Vector3(0.10f, -0.06f, 0f);
            CreateCapsuleMeshPart("RightThigh_Mesh", rightUpperLeg.transform, new Vector3(0f, -0.19f, 0f), new Vector3(0.13f, 0.22f, 0.13f), matJeans);

            GameObject rightLowerLeg = new GameObject("RightLowerLeg");
            rightLowerLeg.transform.SetParent(rightUpperLeg.transform, false);
            rightLowerLeg.transform.localPosition = new Vector3(0f, -0.42f, 0f);
            CreateCapsuleMeshPart("RightShin_Mesh", rightLowerLeg.transform, new Vector3(0f, -0.19f, 0f), new Vector3(0.11f, 0.21f, 0.11f), matJeans);

            // Right Foot / Sneaker
            GameObject rightFoot = new GameObject("RightFoot");
            rightFoot.transform.SetParent(rightLowerLeg.transform, false);
            rightFoot.transform.localPosition = new Vector3(0f, -0.41f, 0f);
            CreateBoxMeshPart("RightShoe_Body", rightFoot.transform, new Vector3(0f, -0.03f, 0.05f), new Vector3(0.12f, 0.09f, 0.24f), matSneakers);
            CreateBoxMeshPart("RightShoe_Sole", rightFoot.transform, new Vector3(0f, -0.07f, 0.05f), new Vector3(0.13f, 0.03f, 0.25f), matSole);

            // Animation Controller
            PlayerAnimationController animCtrl = root.AddComponent<PlayerAnimationController>();
            animCtrl.AssignBones(
                pelvis.transform, spine.transform, chest.transform, head.transform,
                leftUpperArm.transform, rightUpperArm.transform, leftLowerArm.transform, rightLowerArm.transform,
                leftUpperLeg.transform, rightUpperLeg.transform, leftLowerLeg.transform, rightLowerLeg.transform
            );

            // Optional Animator component
            Animator animator = root.AddComponent<Animator>();
            if (animController != null)
            {
                animator.runtimeAnimatorController = animController;
            }

            // Hook up Health renderers
            health.SetRenderers(root.GetComponentsInChildren<Renderer>());

            return root;
        }

        public static GameObject CreateEnemyChaser(Material[] materials)
        {
            GameObject root = new GameObject("Enemy_Chaser");
            root.tag = "Enemy";

            // NavMeshAgent
            UnityEngine.AI.NavMeshAgent agent = root.AddComponent<UnityEngine.AI.NavMeshAgent>();
            agent.height = 2.0f;
            agent.radius = 0.45f;
            agent.speed = 6.2f;
            agent.angularSpeed = 240f;
            agent.acceleration = 16f;
            agent.stoppingDistance = 0.5f;

            // EnemyAI script
            EnemyAI enemyAI = root.AddComponent<EnemyAI>();

            Material matCoat = FindMaterial(materials, "Mat_EnemyCoat");
            Material matPants = FindMaterial(materials, "Mat_EnemyPants");
            Material matVisor = FindMaterial(materials, "Mat_EnemyVisor");
            Material matBoots = FindMaterial(materials, "Mat_EnemyBoots");

            GameObject model = new GameObject("Model_Root");
            model.transform.SetParent(root.transform, false);

            // Torso / Long Trench Coat
            GameObject torso = new GameObject("Torso");
            torso.transform.SetParent(model.transform, false);
            torso.transform.localPosition = new Vector3(0f, 1.25f, 0f);
            CreateBoxMeshPart("Coat_Upper", torso.transform, new Vector3(0f, 0.15f, 0f), new Vector3(0.42f, 0.45f, 0.28f), matCoat);
            CreateBoxMeshPart("Coat_Lower", torso.transform, new Vector3(0f, -0.3f, 0f), new Vector3(0.46f, 0.55f, 0.32f), matCoat);

            // Head with Dark Hoodie & Glowing Visor
            GameObject head = new GameObject("Head");
            head.transform.SetParent(torso.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            CreateSphereMeshPart("Hoodie", head.transform, Vector3.zero, new Vector3(0.32f, 0.34f, 0.34f), matCoat);
            // Glowing visor
            CreateBoxMeshPart("Glowing_Visor", head.transform, new Vector3(0f, 0f, 0.16f), new Vector3(0.24f, 0.08f, 0.04f), matVisor);

            // Arms
            GameObject leftArm = new GameObject("LeftArm");
            leftArm.transform.SetParent(torso.transform, false);
            leftArm.transform.localPosition = new Vector3(-0.28f, 0.25f, 0f);
            CreateCapsuleMeshPart("LeftArm_Mesh", leftArm.transform, new Vector3(0f, -0.28f, 0f), new Vector3(0.14f, 0.35f, 0.14f), matCoat);

            GameObject rightArm = new GameObject("RightArm");
            rightArm.transform.SetParent(torso.transform, false);
            rightArm.transform.localPosition = new Vector3(0.28f, 0.25f, 0f);
            CreateCapsuleMeshPart("RightArm_Mesh", rightArm.transform, new Vector3(0f, -0.28f, 0f), new Vector3(0.14f, 0.35f, 0.14f), matCoat);

            // Legs
            GameObject leftLeg = new GameObject("LeftLeg");
            leftLeg.transform.SetParent(model.transform, false);
            leftLeg.transform.localPosition = new Vector3(-0.14f, 0.75f, 0f);
            CreateCapsuleMeshPart("LeftLeg_Mesh", leftLeg.transform, new Vector3(0f, -0.25f, 0f), new Vector3(0.14f, 0.35f, 0.14f), matPants);
            CreateBoxMeshPart("LeftBoot", leftLeg.transform, new Vector3(0f, -0.68f, 0.05f), new Vector3(0.16f, 0.14f, 0.28f), matBoots);

            GameObject rightLeg = new GameObject("RightLeg");
            rightLeg.transform.SetParent(model.transform, false);
            rightLeg.transform.localPosition = new Vector3(0.14f, 0.75f, 0f);
            CreateCapsuleMeshPart("RightLeg_Mesh", rightLeg.transform, new Vector3(0f, -0.25f, 0f), new Vector3(0.14f, 0.35f, 0.14f), matPants);
            CreateBoxMeshPart("RightBoot", rightLeg.transform, new Vector3(0f, -0.68f, 0.05f), new Vector3(0.16f, 0.14f, 0.28f), matBoots);

            enemyAI.SetBones(leftLeg.transform, rightLeg.transform, leftArm.transform, rightArm.transform, torso.transform);

            // Trigger collider for lethal touch
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.height = 2.0f;
            col.radius = 0.5f;
            col.center = new Vector3(0f, 1.0f, 0f);
            col.isTrigger = true;

            return root;
        }

        private static GameObject CreateBoxMeshPart(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;

            Collider col = part.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);

            Renderer rend = part.GetComponent<Renderer>();
            if (rend != null && mat != null) rend.sharedMaterial = mat;

            return part;
        }

        private static GameObject CreateSphereMeshPart(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;

            Collider col = part.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);

            Renderer rend = part.GetComponent<Renderer>();
            if (rend != null && mat != null) rend.sharedMaterial = mat;

            return part;
        }

        private static GameObject CreateCylinderMeshPart(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;

            Collider col = part.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);

            Renderer rend = part.GetComponent<Renderer>();
            if (rend != null && mat != null) rend.sharedMaterial = mat;

            return part;
        }

        private static GameObject CreateCapsuleMeshPart(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;

            Collider col = part.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);

            Renderer rend = part.GetComponent<Renderer>();
            if (rend != null && mat != null) rend.sharedMaterial = mat;

            return part;
        }

        private static Material FindMaterial(Material[] materials, string name)
        {
            if (materials == null) return null;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null && materials[i].name == name)
                {
                    return materials[i];
                }
            }
            return null;
        }
    }
}
