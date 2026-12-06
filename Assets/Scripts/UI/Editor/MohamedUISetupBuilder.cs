using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TaxiRush2D.Editor
{
    /// <summary>
    /// Owner: Mohamed Ishak Sakkej (SWE2409143)
    /// Generates MainMenu.unity UI, HUDCanvas.prefab, MinimapCamera.prefab,
    /// and MinimapRenderTexture cleanly via Unity Editor APIs.
    /// </summary>
    public static class MohamedUISetupBuilder
    {
        private const string RenderTexPath = "Assets/Art/UI/MinimapRenderTexture.renderTexture";
        private const string HudPrefabPath = "Assets/Prefabs/HUDCanvas.prefab";
        private const string MinimapPrefabPath = "Assets/Prefabs/MinimapCamera.prefab";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";

        [MenuItem("TaxiRush2D/Build Mohamed UI & Minimap")]
        public static void BuildAll()
        {
            RenderTexture minimapTex = CreateOrLoadMinimapRenderTexture();
            BuildMinimapCameraPrefab(minimapTex);
            BuildHudCanvasPrefab(minimapTex);
            BuildMainMenuScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MohamedUISetupBuilder] Successfully generated MainMenu, HUDCanvas, and MinimapCamera.");
        }

        private static RenderTexture CreateOrLoadMinimapRenderTexture()
        {
            RenderTexture existing = AssetDatabase.LoadAssetAtPath<RenderTexture>(RenderTexPath);
            if (existing != null) return existing;

            RenderTexture rt = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
            rt.name = "MinimapRenderTexture";
            AssetDatabase.CreateAsset(rt, RenderTexPath);
            return rt;
        }

        private static void BuildMinimapCameraPrefab(RenderTexture minimapTex)
        {
            GameObject camObj = new GameObject("MinimapCamera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 12f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.12f, 0.16f, 1f);
            cam.depth = -2;
            cam.targetTexture = minimapTex;
            camObj.transform.position = new Vector3(0f, 0f, -20f);
            camObj.AddComponent<MinimapController>();

            PrefabUtility.SaveAsPrefabAsset(camObj, MinimapPrefabPath);
            Object.DestroyImmediate(camObj);
        }

        private static void BuildHudCanvasPrefab(RenderTexture minimapTex)
        {
            GameObject canvasObj = CreateCanvasRoot("HUDCanvas");
            UIManager uiManager = canvasObj.AddComponent<UIManager>();
            SceneFlowManager flow = canvasObj.AddComponent<SceneFlowManager>();

            // Top HUD Bar
            GameObject topBar = CreatePanel("TopHUDBar", canvasObj.transform, new Color(0.08f, 0.10f, 0.14f, 0.85f));
            RectTransform topRect = topBar.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0f, 1f);
            topRect.anchorMax = new Vector2(1f, 1f);
            topRect.pivot = new Vector2(0.5f, 1f);
            topRect.sizeDelta = new Vector2(0f, 96f);
            topRect.anchoredPosition = Vector2.zero;

            TMP_Text levelTitleText = CreateTMP("LevelTitleText", topBar.transform, "LEVEL 1: SUBURBS", 24, TextAlignmentOptions.Left, new Vector2(20f, -26f), new Vector2(360f, 36f), new Vector2(0f, 1f));
            TMP_Text timerText = CreateTMP("TimerText", topBar.transform, "01:30", 36, TextAlignmentOptions.Center, new Vector2(0f, -48f), new Vector2(220f, 48f), new Vector2(0.5f, 1f));
            TMP_Text fareText = CreateTMP("FareText", topBar.transform, "$0 / $300", 28, TextAlignmentOptions.Right, new Vector2(-130f, -28f), new Vector2(280f, 40f), new Vector2(1f, 1f));
            TMP_Text comboText = CreateTMP("ComboText", topBar.transform, "x2 TIP COMBO!", 22, TextAlignmentOptions.Right, new Vector2(-130f, -66f), new Vector2(280f, 32f), new Vector2(1f, 1f));
            comboText.color = new Color(1f, 0.84f, 0.22f, 1f);

            // Pause button (top right)
            Button pauseBtn = CreateButton("PauseButton", topBar.transform, "II", new Vector2(-24f, -48f), new Vector2(64f, 52f), new Vector2(1f, 1f), new Color(0.22f, 0.27f, 0.36f, 1f));
            UnityEventTools.AddPersistentListener(pauseBtn.onClick, flow.TogglePause);

            // Bottom-Left Bars (HP & Nitro)
            GameObject barsPanel = CreatePanel("StatusBarsPanel", canvasObj.transform, new Color(0.08f, 0.10f, 0.14f, 0.80f));
            RectTransform barsRect = barsPanel.GetComponent<RectTransform>();
            barsRect.anchorMin = new Vector2(0f, 0f);
            barsRect.anchorMax = new Vector2(0f, 0f);
            barsRect.pivot = new Vector2(0f, 0f);
            barsRect.sizeDelta = new Vector2(320f, 110f);
            barsRect.anchoredPosition = new Vector2(24f, 24f);

            CreateTMP("HPLabel", barsPanel.transform, "CAR HP", 18, TextAlignmentOptions.Left, new Vector2(16f, -22f), new Vector2(100f, 24f), new Vector2(0f, 1f));
            Slider hpSlider = CreateSlider("HealthSlider", barsPanel.transform, new Vector2(115f, -24f), new Vector2(185f, 22f), new Color(0.20f, 0.80f, 0.35f, 1f));

            CreateTMP("NitroLabel", barsPanel.transform, "NITRO", 18, TextAlignmentOptions.Left, new Vector2(16f, -68f), new Vector2(100f, 24f), new Vector2(0f, 1f));
            Slider nitroSlider = CreateSlider("NitroSlider", barsPanel.transform, new Vector2(115f, -70f), new Vector2(185f, 22f), new Color(0.20f, 0.72f, 0.98f, 1f));

            // Bottom-Right Minimap Frame
            GameObject minimapFrame = CreatePanel("MinimapFrame", canvasObj.transform, new Color(0.95f, 0.78f, 0.18f, 0.95f));
            RectTransform mmRect = minimapFrame.GetComponent<RectTransform>();
            mmRect.anchorMin = new Vector2(1f, 0f);
            mmRect.anchorMax = new Vector2(1f, 0f);
            mmRect.pivot = new Vector2(1f, 0f);
            mmRect.sizeDelta = new Vector2(216f, 216f);
            mmRect.anchoredPosition = new Vector2(-24f, 24f);

            GameObject rawObj = new GameObject("MinimapDisplay", typeof(RectTransform), typeof(RawImage));
            rawObj.transform.SetParent(minimapFrame.transform, false);
            RectTransform rawRect = rawObj.GetComponent<RectTransform>();
            rawRect.anchorMin = Vector2.zero;
            rawRect.anchorMax = Vector2.one;
            rawRect.offsetMin = new Vector2(6f, 6f);
            rawRect.offsetMax = new Vector2(-6f, -6f);
            rawObj.GetComponent<RawImage>().texture = minimapTex;

            // Pause Panel
            GameObject pausePanel = CreateOverlayPanel("PausePanel", canvasObj.transform, "PAUSED");
            Button resumeBtn = CreateButton("ResumeButton", pausePanel.transform, "Resume", new Vector2(0f, 20f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.20f, 0.68f, 0.36f, 1f));
            Button pauseRestartBtn = CreateButton("RestartButton", pausePanel.transform, "Restart Level", new Vector2(0f, -48f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.24f, 0.45f, 0.78f, 1f));
            Button pauseMenuBtn = CreateButton("MainMenuButton", pausePanel.transform, "Main Menu", new Vector2(0f, -116f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.55f, 0.24f, 0.24f, 1f));
            UnityEventTools.AddPersistentListener(resumeBtn.onClick, flow.TogglePause);
            UnityEventTools.AddPersistentListener(pauseRestartBtn.onClick, flow.RestartCurrentLevel);
            UnityEventTools.AddPersistentListener(pauseMenuBtn.onClick, flow.LoadMainMenu);
            pausePanel.SetActive(false);

            // Win Panel
            GameObject winPanel = CreateOverlayPanel("WinPanel", canvasObj.transform, "SHIFT COMPLETE!");
            Button nextLvlBtn = CreateButton("NextLevelButton", winPanel.transform, "Next District", new Vector2(0f, 20f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.20f, 0.68f, 0.36f, 1f));
            Button winRestartBtn = CreateButton("ReplayButton", winPanel.transform, "Replay Level", new Vector2(0f, -48f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.24f, 0.45f, 0.78f, 1f));
            Button winMenuBtn = CreateButton("MainMenuButton", winPanel.transform, "Main Menu", new Vector2(0f, -116f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.35f, 0.35f, 0.42f, 1f));
            UnityEventTools.AddPersistentListener(nextLvlBtn.onClick, flow.LoadNextLevel);
            UnityEventTools.AddPersistentListener(winRestartBtn.onClick, flow.RestartCurrentLevel);
            UnityEventTools.AddPersistentListener(winMenuBtn.onClick, flow.LoadMainMenu);
            winPanel.SetActive(false);

            // Game Over Panel
            GameObject gameOverPanel = CreateOverlayPanel("GameOverPanel", canvasObj.transform, "SHIFT FAILED");
            TMP_Text reasonText = CreateTMP("GameOverReasonText", gameOverPanel.transform, "Out of time!", 24, TextAlignmentOptions.Center, new Vector2(0f, 70f), new Vector2(560f, 40f), new Vector2(0.5f, 0.5f));
            Button retryBtn = CreateButton("RetryButton", gameOverPanel.transform, "Try Again", new Vector2(0f, -10f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.85f, 0.52f, 0.16f, 1f));
            Button goMenuBtn = CreateButton("MainMenuButton", gameOverPanel.transform, "Main Menu", new Vector2(0f, -78f), new Vector2(260f, 54f), new Vector2(0.5f, 0.5f), new Color(0.35f, 0.35f, 0.42f, 1f));
            UnityEventTools.AddPersistentListener(retryBtn.onClick, flow.RestartCurrentLevel);
            UnityEventTools.AddPersistentListener(goMenuBtn.onClick, flow.LoadMainMenu);
            gameOverPanel.SetActive(false);

            // Wire serialized fields on UIManager
            SerializedObject so = new SerializedObject(uiManager);
            so.FindProperty("timerText").objectReferenceValue = timerText;
            so.FindProperty("fareText").objectReferenceValue = fareText;
            so.FindProperty("comboText").objectReferenceValue = comboText;
            so.FindProperty("levelTitleText").objectReferenceValue = levelTitleText;
            so.FindProperty("healthBar").objectReferenceValue = hpSlider;
            so.FindProperty("nitroBar").objectReferenceValue = nitroSlider;
            so.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            so.FindProperty("winPanel").objectReferenceValue = winPanel;
            so.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
            so.FindProperty("gameOverReasonText").objectReferenceValue = reasonText;
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(canvasObj, HudPrefabPath);
            Object.DestroyImmediate(canvasObj);
        }

        private static void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);

            // Ensure managers exist
            GameObject managers = new GameObject("MenuManagers");
            SceneFlowManager flow = managers.AddComponent<SceneFlowManager>();
            managers.AddComponent<SaveManager>();
            MainMenuController menuCtrl = managers.AddComponent<MainMenuController>();

            // Ensure EventSystem exists
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            // Build Canvas
            GameObject canvasObj = CreateCanvasRoot("MainMenuCanvas");
            GameObject bg = CreatePanel("Background", canvasObj.transform, new Color(0.09f, 0.11f, 0.16f, 1f));
            StretchFull(bg.GetComponent<RectTransform>());

            TMP_Text title = CreateTMP("GameTitle", canvasObj.transform, "TAXI RUSH 2D", 72, TextAlignmentOptions.Center, new Vector2(0f, -110f), new Vector2(900f, 96f), new Vector2(0.5f, 1f));
            title.color = new Color(1f, 0.82f, 0.18f, 1f);
            CreateTMP("Subtitle", canvasObj.transform, "Select a City District to Start Your Shift", 26, TextAlignmentOptions.Center, new Vector2(0f, -195f), new Vector2(800f, 40f), new Vector2(0.5f, 1f));

            Button[] lvlButtons = new Button[3];
            TMP_Text[] lvlTexts = new TMP_Text[3];
            float[] yPositions = { 80f, -20f, -120f };

            for (int i = 0; i < 3; i++)
            {
                int levelNum = i + 1;
                Button btn = CreateButton($"Level{levelNum}Button", canvasObj.transform, $"Level {levelNum}", new Vector2(0f, yPositions[i]), new Vector2(520f, 82f), new Vector2(0.5f, 0.5f), new Color(0.18f, 0.25f, 0.38f, 1f));
                UnityEventTools.AddIntPersistentListener(btn.onClick, menuCtrl.OnPlayLevelClicked, levelNum);
                lvlButtons[i] = btn;
                lvlTexts[i] = btn.GetComponentInChildren<TMP_Text>();
            }

            Button resetBtn = CreateButton("ResetProgressButton", canvasObj.transform, "Reset Save", new Vector2(-140f, -245f), new Vector2(220f, 52f), new Vector2(0.5f, 0.5f), new Color(0.45f, 0.35f, 0.18f, 1f));
            Button quitBtn = CreateButton("QuitButton", canvasObj.transform, "Quit Game", new Vector2(140f, -245f), new Vector2(220f, 52f), new Vector2(0.5f, 0.5f), new Color(0.58f, 0.22f, 0.22f, 1f));
            UnityEventTools.AddPersistentListener(resetBtn.onClick, menuCtrl.OnResetProgressClicked);
            UnityEventTools.AddPersistentListener(quitBtn.onClick, menuCtrl.OnQuitClicked);

            SerializedObject so = new SerializedObject(menuCtrl);
            SerializedProperty btnsProp = so.FindProperty("levelButtons");
            SerializedProperty txtsProp = so.FindProperty("levelStatusTexts");
            btnsProp.arraySize = 3;
            txtsProp.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                btnsProp.GetArrayElementAtIndex(i).objectReferenceValue = lvlButtons[i];
                txtsProp.GetArrayElementAtIndex(i).objectReferenceValue = lvlTexts[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static GameObject CreateCanvasRoot(string name)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return obj;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static GameObject CreateOverlayPanel(string name, Transform parent, string headerText)
        {
            GameObject overlay = CreatePanel(name, parent, new Color(0.05f, 0.07f, 0.11f, 0.88f));
            StretchFull(overlay.GetComponent<RectTransform>());
            TMP_Text header = CreateTMP("HeaderText", overlay.transform, headerText, 54, TextAlignmentOptions.Center, new Vector2(0f, 160f), new Vector2(640f, 70f), new Vector2(0.5f, 0.5f));
            header.color = new Color(1f, 0.84f, 0.22f, 1f);
            return overlay;
        }

        private static TMP_Text CreateTMP(string name, Transform parent, string text, float fontSize, TextAlignmentOptions alignment, Vector2 pos, Vector2 size, Vector2 anchor)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            return tmp;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Vector2 anchor, Color bgColor)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            obj.GetComponent<Image>().color = bgColor;

            GameObject textObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObj.transform.SetParent(obj.transform, false);
            StretchFull(textObj.GetComponent<RectTransform>());
            TextMeshProUGUI tmp = textObj.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 24;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return obj.GetComponent<Button>();
        }

        private static Slider CreateSlider(string name, Transform parent, Vector2 pos, Vector2 size, Color fillColor)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Slider));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            GameObject bg = CreatePanel("Background", obj.transform, new Color(0.20f, 0.22f, 0.26f, 1f));
            StretchFull(bg.GetComponent<RectTransform>());

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(obj.transform, false);
            StretchFull(fillArea.GetComponent<RectTransform>());

            GameObject fill = CreatePanel("Fill", fillArea.transform, fillColor);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            StretchFull(fillRect);

            Slider slider = obj.GetComponent<Slider>();
            slider.fillRect = fillRect;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.interactable = false;
            return slider;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
