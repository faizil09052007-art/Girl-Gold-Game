using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
#endif

namespace CityAdventure.Editor
{
    [InitializeOnLoad]
    public class GameSetupEditor : EditorWindow
    {
        [InitializeOnLoadMethod]
        private static void AutoBuildIfSceneMissing()
        {
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists("Assets/_Game/Scenes/GameScene.unity") || !File.Exists("Assets/_Game/Scenes/MainMenu.unity"))
                {
                    Debug.Log("[CityAdventure] Auto-setup triggered: Scenes not found. Building complete game...");
                    BuildCompleteGame();
                }
            };
        }

        [MenuItem("City Adventure/BUILD COMPLETE GAME (One-Click)", false, 0)]
        public static void BuildCompleteGame()
        {
            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "1/7 Configuring Project Tags...", 0.1f);
            EnsureProjectTags();

            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "2/7 Generating High Quality Audio Assets (.wav)...", 0.22f);
            WavAudioGenerator.GenerateAllAudioFiles("Assets/_Game/Audio");

            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "3/7 Generating Stylized Materials...", 0.38f);
            Dictionary<string, Material> mats = MaterialFactory.CreateOrLoadAllMaterials("Assets/_Game/Materials");

            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "4/7 Generating Animation Controller & Clips...", 0.52f);
            RuntimeAnimatorController animCtrl = AnimationControllerFactory.CreatePlayerAnimatorController("Assets/_Game/Animations");

            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "5/7 Generating Prefabs...", 0.65f);
            GeneratePrefabs(mats, animCtrl);

            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "6/7 Building MainMenu Scene...", 0.78f);
            BuildMainMenuScene(mats, animCtrl);

            if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("City Adventure: Coin Run", "7/7 Building GameScene, City & NavMesh...", 0.90f);
            BuildGameScene(mats, animCtrl);

            ConfigureBuildSettings();

            if (!Application.isBatchMode)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("City Adventure: Coin Run", "Build Complete! Both MainMenu and GameScene have been built with all assets, environments, characters, AI, UI, and audio successfully configured!", "Awesome!");
                EditorSceneManager.OpenScene("Assets/_Game/Scenes/MainMenu.unity");
            }
        }

        private static void GeneratePrefabs(Dictionary<string, Material> mats, RuntimeAnimatorController animCtrl)
        {
            string folder = "Assets/_Game/Prefabs";
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            Material[] matArray = new Material[mats.Count];
            mats.Values.CopyTo(matArray, 0);

            // 1. Player Prefab
            GameObject player = CharacterFactory.CreateFemalePlayer(matArray, animCtrl);
            PrefabUtility.SaveAsPrefabAsset(player, $"{folder}/Player_Female.prefab");
            Object.DestroyImmediate(player);

            // 2. Enemy Prefab
            GameObject enemy = CharacterFactory.CreateEnemyChaser(matArray);
            PrefabUtility.SaveAsPrefabAsset(enemy, $"{folder}/Enemy_Chaser.prefab");
            Object.DestroyImmediate(enemy);

            // 3. Coin Prefab
            GameObject coin = new GameObject("Coin_Gold");
            CityFactory.CreateCoinInstance(coin.transform, Vector3.zero, mats["Mat_GoldCoin"], 1);
            PrefabUtility.SaveAsPrefabAsset(coin, $"{folder}/Coin_Gold.prefab");
            Object.DestroyImmediate(coin);

            AssetDatabase.SaveAssets();
            Debug.Log("[CityAdventure] Prefabs generated successfully in " + folder);
        }

        [MenuItem("City Adventure/1. Generate Audio Assets (.wav)", false, 20)]
        public static void MenuGenerateAudio()
        {
            WavAudioGenerator.GenerateAllAudioFiles("Assets/_Game/Audio");
        }

        [MenuItem("City Adventure/2. Generate Materials", false, 21)]
        public static void MenuGenerateMaterials()
        {
            MaterialFactory.CreateOrLoadAllMaterials("Assets/_Game/Materials");
        }

        [MenuItem("City Adventure/3. Build MainMenu Scene", false, 22)]
        public static void MenuBuildMainMenu()
        {
            EnsureProjectTags();
            var mats = MaterialFactory.CreateOrLoadAllMaterials("Assets/_Game/Materials");
            var animCtrl = AnimationControllerFactory.CreatePlayerAnimatorController("Assets/_Game/Animations");
            BuildMainMenuScene(mats, animCtrl);
        }

        [MenuItem("City Adventure/4. Build GameScene", false, 23)]
        public static void MenuBuildGameScene()
        {
            EnsureProjectTags();
            var mats = MaterialFactory.CreateOrLoadAllMaterials("Assets/_Game/Materials");
            var animCtrl = AnimationControllerFactory.CreatePlayerAnimatorController("Assets/_Game/Animations");
            BuildGameScene(mats, animCtrl);
        }

        private static void EnsureProjectTags()
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");

            string[] neededTags = new string[] { "Player", "Coin", "Obstacle", "Enemy" };

            for (int t = 0; t < neededTags.Length; t++)
            {
                string tag = neededTags[t];
                bool found = false;
                for (int i = 0; i < tagsProp.arraySize; i++)
                {
                    SerializedProperty p = tagsProp.GetArrayElementAtIndex(i);
                    if (p.stringValue.Equals(tag))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found && tag != "Player") // Player is built-in
                {
                    tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                    SerializedProperty n = tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1);
                    n.stringValue = tag;
                }
            }

            tagManager.ApplyModifiedProperties();
        }

        private static void BuildMainMenuScene(Dictionary<string, Material> mats, RuntimeAnimatorController animCtrl = null)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "MainMenu";

            // Camera
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 50f;
            camObj.transform.position = new Vector3(0f, 1.4f, 3.2f);
            camObj.transform.rotation = Quaternion.Euler(6f, 180f, 0f);
            camObj.AddComponent<AudioListener>();

            // Sun Light
            GameObject sun = new GameObject("Directional Light");
            Light l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(1.0f, 0.95f, 0.88f);
            l.intensity = 1.25f;
            l.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

            // Female Character Showcase (idle breathing)
            Material[] matArray = new Material[mats.Count];
            mats.Values.CopyTo(matArray, 0);
            GameObject player = CharacterFactory.CreateFemalePlayer(matArray, animCtrl);
            player.name = "Showcase_FemalePlayer";
            player.transform.position = new Vector3(0f, 0f, 0f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            // Disable player control in main menu
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = false;
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null) ph.enabled = false;

            // Decorative Pedestal / Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "Showcase_Pedestal";
            floor.transform.position = new Vector3(0f, -0.15f, 0f);
            floor.transform.localScale = new Vector3(4.5f, 0.15f, 4.5f);
            floor.GetComponent<Renderer>().sharedMaterial = mats["Mat_Sidewalk"];

            // Background City Props (Park trees and stylized streetlamps behind character)
            CityFactory.BuildStylizedTree(null, new Vector3(-3.5f, 0f, -4f), mats);
            CityFactory.BuildStylizedTree(null, new Vector3(3.5f, 0f, -4f), mats);

            // Audio Manager
            GameObject audioMgr = SetupAudioManager();

            // Event System
            UIFactory.EnsureEventSystem();

            // UI Canvas
            GameObject canvasObj = UIFactory.CreateCanvas("MainMenu_Canvas");

            // Title Header Banner
            Text title = UIFactory.CreateText(canvasObj.transform, "Title", "CITY ADVENTURE", 54, new Color(1.0f, 0.88f, 0.2f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(800f, 80f));
            title.fontStyle = FontStyle.Bold;

            Text subtitle = UIFactory.CreateText(canvasObj.transform, "Subtitle", "COIN RUN", 42, new Color(0.95f, 0.95f, 0.98f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(600f, 60f));
            subtitle.fontStyle = FontStyle.Bold;

            Text tagline = UIFactory.CreateText(canvasObj.transform, "Tagline", "Collect 25 gold coins • Evade the relentless chaser • Survive the city!", 20, new Color(0.8f, 0.9f, 1.0f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -185f), new Vector2(750f, 40f));

            // Menu Buttons Container (Left-aligned modern card)
            Image menuCard = UIFactory.CreateImage(canvasObj.transform, "Menu_Card", new Color(0.08f, 0.12f, 0.18f, 0.88f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(240f, -40f), new Vector2(340f, 360f));

            Button playBtn = UIFactory.CreateButton(menuCard.transform, "Btn_Play", "PLAY GAME", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 85f), new Vector2(280f, 60f), new Color(0.18f, 0.78f, 0.35f), Color.white);
            Button instrBtn = UIFactory.CreateButton(menuCard.transform, "Btn_Instructions", "INSTRUCTIONS", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 5f), new Vector2(280f, 60f), new Color(0.2f, 0.55f, 0.9f), Color.white);
            Button quitBtn = UIFactory.CreateButton(menuCard.transform, "Btn_Quit", "QUIT", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -75f), new Vector2(280f, 60f), new Color(0.85f, 0.25f, 0.25f), Color.white);

            // Instructions Modal
            InstructionsUI instrModal = UIFactory.BuildInstructionsModal(canvasObj.transform);

            // MainMenuUI component
            MainMenuUI menuUI = canvasObj.AddComponent<MainMenuUI>();
            menuUI.Bind(playBtn, instrBtn, quitBtn, instrModal);

            EditorSceneManager.SaveScene(scene, "Assets/_Game/Scenes/MainMenu.unity");
            Debug.Log("[CityAdventure] MainMenu scene built and saved successfully!");
        }

        private static void BuildGameScene(Dictionary<string, Material> mats, RuntimeAnimatorController animCtrl = null)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "GameScene";

            // Sun Light
            GameObject sun = new GameObject("Directional Light (Sun)");
            Light l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(1.0f, 0.96f, 0.90f);
            l.intensity = 1.35f;
            l.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // 1. Build City
            Transform pSpawn, eSpawn;
            List<Coin> spawnedCoins;
            GameObject city = CityFactory.BuildCity(mats, out pSpawn, out eSpawn, out spawnedCoins);

            // 2. Build Player Character
            Material[] matArray = new Material[mats.Count];
            mats.Values.CopyTo(matArray, 0);
            GameObject player = CharacterFactory.CreateFemalePlayer(matArray, animCtrl);
            player.name = "Player";
            player.transform.position = pSpawn.position;
            player.transform.rotation = pSpawn.rotation;
            PlayerController pCtrl = player.GetComponent<PlayerController>();
            PlayerHealth pHealth = player.GetComponent<PlayerHealth>();

            // 3. Build Third-Person Camera
            GameObject camObj = new GameObject("ThirdPerson_Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 60f;
            camObj.AddComponent<AudioListener>();
            ThirdPersonCameraController camCtrl = camObj.AddComponent<ThirdPersonCameraController>();
            camCtrl.SetTarget(player.transform);
            pCtrl.SetCameraTransform(camObj.transform);

            // 4. Build Enemy AI Chaser
            GameObject enemy = CharacterFactory.CreateEnemyChaser(matArray);
            enemy.name = "Enemy_Chaser";
            enemy.transform.position = eSpawn.position;
            enemy.transform.rotation = eSpawn.rotation;
            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            enemyAI.SetPlayerTarget(player.transform);

            // 5. Coin Manager
            GameObject coinMgrObj = new GameObject("CoinManager");
            CoinManager coinMgr = coinMgrObj.AddComponent<CoinManager>();
            coinMgr.SetTargetCoins(25);
            for (int i = 0; i < spawnedCoins.Count; i++)
            {
                coinMgr.RegisterCoin(spawnedCoins[i]);
            }

            // 6. Audio Manager
            GameObject audioMgr = SetupAudioManager();

            // 7. Event System
            UIFactory.EnsureEventSystem();

            // 8. Build UI Canvas
            GameObject canvasObj = UIFactory.CreateCanvas("Gameplay_Canvas");

            // --- HUD Top-Left: Coins Badge ---
            Image coinBadge = UIFactory.CreateImage(canvasObj.transform, "Badge_Coins", new Color(0.1f, 0.14f, 0.2f, 0.88f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f, -50f), new Vector2(260f, 55f));
            Text coinText = UIFactory.CreateText(coinBadge.transform, "Coin_Text", "COINS: 0 / 25", 26, new Color(1.0f, 0.84f, 0.15f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            coinText.fontStyle = FontStyle.Bold;

            // --- HUD Top-Center: Objective Banner ---
            Image objBanner = UIFactory.CreateImage(canvasObj.transform, "Banner_Objective", new Color(0.08f, 0.12f, 0.18f, 0.85f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(560f, 50f));
            Text objText = UIFactory.CreateText(objBanner.transform, "Obj_Text", "OBJECTIVE: Collect 25 Gold Coins & Evade Enemy!", 19, new Color(0.92f, 0.95f, 1.0f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            objText.fontStyle = FontStyle.Bold;

            // --- HUD Top-Right: Health Bar ---
            Image healthContainer = UIFactory.CreateImage(canvasObj.transform, "Container_Health", new Color(0.1f, 0.14f, 0.2f, 0.88f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-190f, -50f), new Vector2(310f, 55f));

            // Slider Background
            Image sliderBg = UIFactory.CreateImage(healthContainer.transform, "Slider_Bg", new Color(0.2f, 0.22f, 0.25f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-30f, 0f), new Vector2(210f, 22f));
            // Slider Fill
            Image sliderFill = UIFactory.CreateImage(sliderBg.transform, "Slider_Fill", new Color(0.2f, 0.85f, 0.3f, 1f), new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            Slider hSlider = sliderBg.gameObject.AddComponent<Slider>();
            hSlider.fillRect = sliderFill.rectTransform;
            hSlider.minValue = 0f;
            hSlider.maxValue = 1f;
            hSlider.value = 1f;
            hSlider.interactable = false;

            Text hText = UIFactory.CreateText(healthContainer.transform, "Health_Text", "100%", 18, Color.white, TextAnchor.MiddleRight, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-15f, 0f), new Vector2(75f, 30f));
            hText.fontStyle = FontStyle.Bold;

            // Pause Button (top right corner)
            Button pauseBtn = UIFactory.CreateButton(canvasObj.transform, "Btn_Pause", "|| PAUSE", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-65f, -115f), new Vector2(110f, 40f), new Color(0.3f, 0.35f, 0.42f, 0.85f), Color.white);

            // --- Enemy Proximity Alert (Center-top pulsing red banner) ---
            Image warnPanel = UIFactory.CreateImage(canvasObj.transform, "Warning_Panel", new Color(0.85f, 0.15f, 0.15f, 0.9f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -115f), new Vector2(420f, 42f));
            Text warnText = UIFactory.CreateText(warnPanel.transform, "Warn_Text", "[!] WARNING: ENEMY NEARBY!", 20, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            warnText.fontStyle = FontStyle.Bold;
            warnPanel.gameObject.SetActive(false);

            // --- Screen Damage Flash Vignette ---
            Image flashImg = UIFactory.CreateImage(canvasObj.transform, "Damage_Flash", new Color(0.9f, 0.1f, 0.1f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            flashImg.raycastTarget = false;

            // Bind GameplayUI
            GameplayUI gpUI = canvasObj.AddComponent<GameplayUI>();
            gpUI.BindUI(coinText, hSlider, hText, sliderFill, objText, warnPanel.gameObject, warnText, flashImg, pauseBtn);

            // --- Pause Modal Panel ---
            Image pauseOverlay = UIFactory.CreateImage(canvasObj.transform, "Pause_Modal", new Color(0.04f, 0.06f, 0.1f, 0.9f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image pauseBox = UIFactory.CreateImage(pauseOverlay.transform, "Box", new Color(0.12f, 0.16f, 0.22f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420f, 440f));
            Text pauseTitle = UIFactory.CreateText(pauseBox.transform, "Title", "GAME PAUSED", 36, new Color(1f, 0.85f, 0.2f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(360f, 50f));
            pauseTitle.fontStyle = FontStyle.Bold;

            Button resumeBtn = UIFactory.CreateButton(pauseBox.transform, "Btn_Resume", "RESUME", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 50f), new Vector2(300f, 55f), new Color(0.18f, 0.75f, 0.35f), Color.white);
            Button restartBtn = UIFactory.CreateButton(pauseBox.transform, "Btn_Restart", "RESTART", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -25f), new Vector2(300f, 55f), new Color(0.2f, 0.55f, 0.9f), Color.white);
            Button pauseMenuBtn = UIFactory.CreateButton(pauseBox.transform, "Btn_MainMenu", "MAIN MENU", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -100f), new Vector2(300f, 55f), new Color(0.85f, 0.25f, 0.25f), Color.white);

            PauseMenuUI pauseUI = pauseOverlay.gameObject.AddComponent<PauseMenuUI>();
            pauseUI.BindButtons(resumeBtn, restartBtn, pauseMenuBtn, pauseOverlay.gameObject);
            pauseOverlay.gameObject.SetActive(false);

            // --- Victory Modal Panel ---
            Image winOverlay = UIFactory.CreateImage(canvasObj.transform, "Victory_Modal", new Color(0.04f, 0.08f, 0.14f, 0.92f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image winBox = UIFactory.CreateImage(winOverlay.transform, "Box", new Color(0.12f, 0.18f, 0.26f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 480f));
            Text winTitle = UIFactory.CreateText(winBox.transform, "Title", "CONGRATULATIONS!", 40, new Color(1.0f, 0.85f, 0.15f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(500f, 55f));
            winTitle.fontStyle = FontStyle.Bold;

            Text winSub = UIFactory.CreateText(winBox.transform, "Subtitle", "YOU WIN!", 32, new Color(0.2f, 0.9f, 0.4f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -115f), new Vector2(400f, 45f));
            winSub.fontStyle = FontStyle.Bold;

            Text winDesc = UIFactory.CreateText(winBox.transform, "Desc", "You successfully collected all 25 coins\nand conquered the city adventure!", 22, new Color(0.9f, 0.95f, 1.0f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 25f), new Vector2(480f, 70f));

            Button winAgainBtn = UIFactory.CreateButton(winBox.transform, "Btn_PlayAgain", "PLAY AGAIN", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 125f), new Vector2(320f, 55f), new Color(0.18f, 0.75f, 0.35f), Color.white);
            Button winMenuBtn = UIFactory.CreateButton(winBox.transform, "Btn_MainMenu", "MAIN MENU", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 55f), new Vector2(320f, 55f), new Color(0.4f, 0.45f, 0.52f), Color.white);

            WinScreenUI winUI = winOverlay.gameObject.AddComponent<WinScreenUI>();
            winUI.BindButtons(winAgainBtn, winMenuBtn, winOverlay.gameObject);
            winOverlay.gameObject.SetActive(false);

            // --- Game Over Modal Panel ---
            Image overOverlay = UIFactory.CreateImage(canvasObj.transform, "GameOver_Modal", new Color(0.1f, 0.02f, 0.02f, 0.92f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image overBox = UIFactory.CreateImage(overOverlay.transform, "Box", new Color(0.2f, 0.1f, 0.12f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 440f));
            Text overTitle = UIFactory.CreateText(overBox.transform, "Title", "GAME OVER", 44, new Color(1.0f, 0.2f, 0.25f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -65f), new Vector2(480f, 60f));
            overTitle.fontStyle = FontStyle.Bold;

            Text overSub = UIFactory.CreateText(overBox.transform, "Subtitle", "Your city adventure has ended.", 22, new Color(0.9f, 0.85f, 0.85f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 35f), new Vector2(460f, 50f));

            Button retryBtn = UIFactory.CreateButton(overBox.transform, "Btn_Retry", "RETRY", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(300f, 55f), new Color(0.85f, 0.25f, 0.25f), Color.white);
            Button overMenuBtn = UIFactory.CreateButton(overBox.transform, "Btn_MainMenu", "MAIN MENU", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(300f, 55f), new Color(0.4f, 0.45f, 0.52f), Color.white);

            GameOverUI overUI = overOverlay.gameObject.AddComponent<GameOverUI>();
            overUI.BindButtons(retryBtn, overMenuBtn, overOverlay.gameObject);
            overOverlay.gameObject.SetActive(false);

            // 9. GameManager
            GameObject gameMgrObj = new GameObject("GameManager");
            GameManager gameMgr = gameMgrObj.AddComponent<GameManager>();
            gameMgr.SetReferences(pCtrl, pHealth, camCtrl, enemyAI, gpUI, pauseUI, winUI, overUI);

            // 10. Bake NavMesh
            BakeSceneNavMesh();

            // Save Scene
            EditorSceneManager.SaveScene(scene, "Assets/_Game/Scenes/GameScene.unity");
            Debug.Log("[CityAdventure] GameScene built and saved successfully!");
        }

        private static GameObject SetupAudioManager()
        {
            GameObject audioMgr = GameObject.Find("AudioManager");
            if (audioMgr == null)
            {
                audioMgr = new GameObject("AudioManager");
            }

            AudioManager am = audioMgr.GetComponent<AudioManager>();
            if (am == null)
            {
                am = audioMgr.AddComponent<AudioManager>();
            }

            AudioClip menuMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/BGM_Menu.wav");
            AudioClip gameMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/BGM_Gameplay.wav");
            AudioClip btnClick = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_ButtonClick.wav");
            AudioClip coinPick = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_CoinPickup.wav");
            AudioClip obsDmg = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_ObstacleDamage.wav");
            AudioClip enemyWarn = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_EnemyWarning.wav");
            AudioClip gameOver = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_GameOver.wav");
            AudioClip victory = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_Victory.wav");
            AudioClip jump = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_Jump.wav");
            AudioClip step = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX_Footstep.wav");

            am.SetAudioClips(menuMusic, gameMusic, btnClick, coinPick, obsDmg, enemyWarn, gameOver, victory, jump, step);
            return audioMgr;
        }

        private static void BakeSceneNavMesh()
        {
            try
            {
                // Unity 6 NavMesh baking via UnityEditor.AI.NavMeshBuilder
                System.Type navMeshBuilderType = System.Type.GetType("UnityEditor.AI.NavMeshBuilder, UnityEditor");
                if (navMeshBuilderType != null)
                {
                    System.Reflection.MethodInfo buildMethod = navMeshBuilderType.GetMethod("BuildNavMesh", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static, null, System.Type.EmptyTypes, null);
                    if (buildMethod != null)
                    {
                        buildMethod.Invoke(null, null);
                        Debug.Log("[CityAdventure] NavMesh baked successfully via UnityEditor.AI.NavMeshBuilder.BuildNavMesh()!");
                        return;
                    }
                }

                // Fallback attempt: MenuItem NavMesh bake
                EditorApplication.ExecuteMenuItem("Component/Navigation/Bake");
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[CityAdventure] Note during automatic NavMesh bake: " + ex.Message);
            }
        }

        private static void ConfigureBuildSettings()
        {
            string menuPath = "Assets/_Game/Scenes/MainMenu.unity";
            string gamePath = "Assets/_Game/Scenes/GameScene.unity";

            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(menuPath, true),
                new EditorBuildSettingsScene(gamePath, true)
            };

            EditorBuildSettings.scenes = scenes;
            Debug.Log("[CityAdventure] Build Settings configured with MainMenu (0) and GameScene (1)!");
        }
    }
}
