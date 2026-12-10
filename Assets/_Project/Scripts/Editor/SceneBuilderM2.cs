using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Input;
using CancerGame.Localization;
using CancerGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Editor
{
    public static class SceneBuilderM2
    {
        private const string ScenesDir = "Assets/_Project/Scenes";
        private const string SpritesDir = "Assets/_Project/Art/Sprites";
        private const string DataDir = "Assets/_Project/Data";

        private static readonly Color WarmBg = new Color(0.968f, 0.957f, 0.933f, 1f);
        private static readonly Color CardBg = new Color(1f, 1f, 1f, 0.97f);
        private static readonly Color SoftSlate = new Color(0.16f, 0.21f, 0.27f, 1f);
        private static readonly Color MutedSlate = new Color(0.38f, 0.44f, 0.52f, 1f);
        private static readonly Color PrimaryTeal = new Color(0.18f, 0.54f, 0.64f, 1f);
        private static readonly Color SoftBorder = new Color(0.86f, 0.88f, 0.90f, 1f);

        [MenuItem("CancerGame/Build M2 Scenes (Menu + OutsideHub)")]
        public static void BuildM2Scenes()
        {
            GameDataBootstrap.EnsureFolder("Assets/_Project", "Scenes");
            ConfigureAllSprites();

            BuildBootAndMenuScene();
            BuildOutsideHubScene();
            UpdateBuildSettings(new[]
            {
                $"{ScenesDir}/{SceneNames.BootAndMenu}.unity",
                $"{ScenesDir}/{SceneNames.OutsideHub}.unity"
            });

            EditorSceneManager.OpenScene($"{ScenesDir}/{SceneNames.BootAndMenu}.unity", OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static void ConfigureAllSprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesDir });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    changed = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    changed = true;
                }
                if (path.EndsWith("UI_RoundedRect.png") && importer.spriteBorder != new Vector4(24, 24, 24, 24))
                {
                    importer.spriteBorder = new Vector4(24, 24, 24, 24);
                    changed = true;
                }

                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }
        }

        public static Sprite LoadSprite(string fileName) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{fileName}");

        public static TMP_FontAsset LoadFont(bool bold = false) =>
            AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(bold
                ? "Assets/_Project/Fonts/Vazirmatn-Bold SDF.asset"
                : "Assets/_Project/Fonts/Vazirmatn-Regular SDF.asset");

        public static (Canvas canvas, RectTransform safeRoot) CreatePortraitCanvasScene(string sceneName, Color bgColor)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = sceneName;

            var camObj = new GameObject("Main Camera");
            var cam = camObj.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            camObj.AddComponent<AudioListener>();

            var esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();

            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            // Full background image
            var bgPanel = CreatePanel(canvasObj.transform, "Background", bgColor, null);
            StretchFull(bgPanel);

            // Safe area root
            var safeObj = new GameObject("SafeAreaRoot", typeof(RectTransform));
            safeObj.transform.SetParent(canvasObj.transform, false);
            var safeRect = safeObj.GetComponent<RectTransform>();
            StretchFull(safeRect);
            safeObj.AddComponent<SafeAreaFitter>();

            return (canvas, safeRect);
        }

        private static void BuildBootAndMenuScene()
        {
            var (_, safeRoot) = CreatePortraitCanvasScene(SceneNames.BootAndMenu, WarmBg);
            Sprite rounded = LoadSprite("UI_RoundedRect.png");

            // Persistent GameManager wired with all GDD assets
            var gmObj = new GameObject("GameManager");
            var gm = gmObj.AddComponent<GameManager>();
            gm.cancerProfiles = new[]
            {
                AssetDatabase.LoadAssetAtPath<CancerProfileSO>($"{DataDir}/Cancer_Lung.asset"),
                AssetDatabase.LoadAssetAtPath<CancerProfileSO>($"{DataDir}/Cancer_Colon.asset"),
                AssetDatabase.LoadAssetAtPath<CancerProfileSO>($"{DataDir}/Cancer_Leukemia.asset")
            };
            gm.treatmentBriefs = new[]
            {
                AssetDatabase.LoadAssetAtPath<TreatmentBriefSO>($"{DataDir}/Brief_MG1.asset"),
                AssetDatabase.LoadAssetAtPath<TreatmentBriefSO>($"{DataDir}/Brief_MG2.asset"),
                AssetDatabase.LoadAssetAtPath<TreatmentBriefSO>($"{DataDir}/Brief_MG3.asset"),
                AssetDatabase.LoadAssetAtPath<TreatmentBriefSO>($"{DataDir}/Brief_MG4.asset"),
                AssetDatabase.LoadAssetAtPath<TreatmentBriefSO>($"{DataDir}/Brief_MG5.asset")
            };
            gm.characterSprites = new[]
            {
                LoadSprite("Character_0_Normal.png"),
                LoadSprite("Character_1_Pale.png"),
                LoadSprite("Character_2_HairLoss.png"),
                LoadSprite("Character_3_Bald.png")
            };

            // 1. Title Panel
            var titlePanel = CreatePanel(safeRoot, "TitlePanel", Color.clear, null);
            StretchFull(titlePanel);

            // Character preview on title screen
            var heroImgObj = new GameObject("HeroPreview", typeof(RectTransform), typeof(Image));
            heroImgObj.transform.SetParent(titlePanel, false);
            var heroRect = heroImgObj.GetComponent<RectTransform>();
            SetAnchors(heroRect, 0.2f, 0.44f, 0.8f, 0.82f);
            var heroImg = heroImgObj.GetComponent<Image>();
            heroImg.sprite = LoadSprite("Character_0_Normal.png");
            heroImg.preserveAspect = true;

            CreatePersianText(titlePanel, "TitleHeading", "مسیر درمان", 82, true, SoftSlate, TextAlignmentOptions.Center,
                0.08f, 0.83f, 0.92f, 0.93f);
            CreatePersianText(titlePanel, "SubtitleText", "روایت همدلانه و واقعی همراهی در مسیر درمان سرطان", 36, false, MutedSlate, TextAlignmentOptions.Center,
                0.08f, 0.34f, 0.92f, 0.43f);

            var startBtn = CreateButton(titlePanel, "StartButton", "شروع مسیر", PrimaryTeal, Color.white, 48, rounded,
                0.14f, 0.16f, 0.86f, 0.26f);

            CreatePersianText(titlePanel, "EmpathyFootnote", "بدون باخت، بدون استرس؛ فقط همراهی با روند واقعی درمان", 28, false, MutedSlate, TextAlignmentOptions.Center,
                0.08f, 0.08f, 0.92f, 0.14f);

            // 2. Cancer Select Panel
            var selectPanel = CreatePanel(safeRoot, "CancerSelectPanel", Color.clear, null);
            StretchFull(selectPanel);
            selectPanel.gameObject.SetActive(false);

            CreatePersianText(selectPanel, "SelectHeading", "انتخاب نوع سرطان", 62, true, SoftSlate, TextAlignmentOptions.Center,
                0.08f, 0.84f, 0.92f, 0.94f);
            CreatePersianText(selectPanel, "SelectHint", "هر سرطان مسیر درمانی و عوارض واقعی خودش را دارد", 32, false, MutedSlate, TextAlignmentOptions.Center,
                0.08f, 0.77f, 0.92f, 0.84f);

            var lungProfile = gm.cancerProfiles[0];
            var colonProfile = gm.cancerProfiles[1];
            var leukemiaProfile = gm.cancerProfiles[2];

            Button lungBtn = CreateCancerCard(selectPanel, "LungCard", lungProfile, rounded, 0.08f, 0.54f, 0.92f, 0.73f);
            Button colonBtn = CreateCancerCard(selectPanel, "ColonCard", colonProfile, rounded, 0.08f, 0.32f, 0.92f, 0.51f);
            Button leukemiaBtn = CreateCancerCard(selectPanel, "LeukemiaCard", leukemiaProfile, rounded, 0.08f, 0.10f, 0.92f, 0.29f);

            // 3. Cancer Brief Panel
            var briefPanel = CreatePanel(safeRoot, "CancerBriefPanel", Color.clear, null);
            StretchFull(briefPanel);
            briefPanel.gameObject.SetActive(false);

            var briefCard = CreatePanel(briefPanel, "BriefCard", CardBg, rounded);
            SetAnchors(briefCard, 0.07f, 0.24f, 0.93f, 0.82f);

            var briefAccent = CreatePanel(briefCard, "AccentBar", PrimaryTeal, rounded).GetComponent<Image>();
            SetAnchors(briefAccent.rectTransform, 0.05f, 0.92f, 0.95f, 0.96f);

            TMP_Text briefTitle = CreatePersianText(briefCard, "BriefTitle", "تومور ریه", 56, true, SoftSlate, TextAlignmentOptions.Center,
                0.06f, 0.76f, 0.94f, 0.90f);
            TMP_Text briefBody = CreatePersianText(briefCard, "BriefBody", "", 38, false, SoftSlate, TextAlignmentOptions.Right,
                0.08f, 0.18f, 0.92f, 0.74f);
            briefBody.enableWordWrapping = true;

            Button briefConfirmBtn = CreateButton(briefPanel, "BriefConfirmButton", "ورود به مسیر درمان", PrimaryTeal, Color.white, 44, rounded,
                0.12f, 0.12f, 0.88f, 0.21f);
            Button briefBackBtn = CreateButton(briefPanel, "BriefBackButton", "بازگشت", SoftBorder, SoftSlate, 36, rounded,
                0.28f, 0.04f, 0.72f, 0.10f);

            // Wire MenuController
            var controllerObj = new GameObject("MenuController");
            var menuCtrl = controllerObj.AddComponent<MenuController>();
            menuCtrl.WireReferences(
                titlePanel.gameObject, selectPanel.gameObject, briefPanel.gameObject,
                startBtn, lungBtn, colonBtn, leukemiaBtn,
                briefTitle, briefBody, briefAccent, briefBackBtn, briefConfirmBtn);

            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesDir}/{SceneNames.BootAndMenu}.unity");
        }

        private static void BuildOutsideHubScene()
        {
            var (_, safeRoot) = CreatePortraitCanvasScene(SceneNames.OutsideHub, WarmBg);
            Sprite rounded = LoadSprite("UI_RoundedRect.png");

            // Top 15%: Header + 10-bar Battery
            var topCard = CreatePanel(safeRoot, "TopHudCard", CardBg, rounded);
            SetAnchors(topCard, 0.04f, 0.83f, 0.96f, 0.985f);

            TMP_Text cancerTitle = CreatePersianText(topCard, "CancerTitle", "تومور ریه", 42, true, SoftSlate, TextAlignmentOptions.Right,
                0.38f, 0.62f, 0.95f, 0.94f);
            TMP_Text turnBadge = CreatePersianText(topCard, "TurnBadge", "آغاز دوره", 30, true, PrimaryTeal, TextAlignmentOptions.Left,
                0.05f, 0.64f, 0.36f, 0.92f);

            // Battery container (10 segments)
            var batFrame = CreatePanel(topCard, "DiseaseBattery", new Color(0.93f, 0.94f, 0.95f, 1f), rounded);
            SetAnchors(batFrame, 0.05f, 0.28f, 0.95f, 0.58f);
            var hlg = batFrame.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 8, 8);
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            Image[] bars = new Image[10];
            for (int i = 0; i < 10; i++)
            {
                var barRect = CreatePanel(batFrame, $"Bar_{i + 1}", Color.white, rounded);
                bars[i] = barRect.GetComponent<Image>();
            }

            TMP_Text batteryStatus = CreatePersianText(topCard, "BatteryStatus", "سطح بیماری: ۶ از ۱۰", 26, false, MutedSlate, TextAlignmentOptions.Center,
                0.05f, 0.03f, 0.95f, 0.26f);

            var batView = batFrame.gameObject.AddComponent<DiseaseBatteryView>();
            batView.SetReferences(bars, batteryStatus);

            // Upper-mid 15%: Character Dialogue Bubble + Outcome Badge
            var dlgCard = CreatePanel(safeRoot, "DialogueBubble", CardBg, rounded);
            SetAnchors(dlgCard, 0.04f, 0.65f, 0.96f, 0.815f);
            TMP_Text dlgText = CreatePersianText(dlgCard, "DialogueText", "", 34, false, SoftSlate, TextAlignmentOptions.Center,
                0.05f, 0.24f, 0.95f, 0.92f);
            dlgText.enableWordWrapping = true;

            var outcomeBadge = CreatePanel(dlgCard, "LastOutcomeBadge", new Color(0.91f, 0.95f, 0.97f, 1f), rounded);
            SetAnchors(outcomeBadge, 0.06f, 0.04f, 0.94f, 0.23f);
            TMP_Text outcomeTxt = CreatePersianText(outcomeBadge, "LastOutcomeText", "", 24, true, PrimaryTeal, TextAlignmentOptions.Center,
                0.03f, 0.05f, 0.97f, 0.95f);
            outcomeBadge.gameObject.SetActive(false);

            // Center 50%: Head-to-Toe Full Character Figure
            var charZone = CreatePanel(safeRoot, "CharacterZone", Color.clear, null);
            SetAnchors(charZone, 0.08f, 0.19f, 0.92f, 0.64f);

            var charObj = new GameObject("CharacterImage", typeof(RectTransform), typeof(Image));
            charObj.transform.SetParent(charZone, false);
            var charRect = charObj.GetComponent<RectTransform>();
            SetAnchors(charRect, 0.08f, 0.10f, 0.92f, 0.98f);
            var charImg = charObj.GetComponent<Image>();
            charImg.sprite = LoadSprite("Character_0_Normal.png");
            charImg.preserveAspect = true;

            TMP_Text stageTxt = CreatePersianText(charZone, "SideEffectStageText", "وضعیت ظاهری: عادی (بدون عارضه)", 28, false, MutedSlate, TextAlignmentOptions.Center,
                0.05f, 0.00f, 0.95f, 0.10f);

            // Bottom 20%: Continue Treatment & Menu buttons
            var continueBtn = CreateButton(safeRoot, "ContinueTreatmentButton", "ادامه‌ی درمان", PrimaryTeal, Color.white, 46, rounded,
                0.08f, 0.085f, 0.92f, 0.17f);
            TMP_Text continueLbl = continueBtn.GetComponentInChildren<TMP_Text>();

            var menuBtn = CreateButton(safeRoot, "MenuButton", "بازگشت به انتخاب سرطان", SoftBorder, SoftSlate, 30, rounded,
                0.24f, 0.02f, 0.76f, 0.072f);

            // Treatment Brief Modal
            var modalOverlay = CreatePanel(safeRoot, "TreatmentBriefModal", new Color(0.10f, 0.14f, 0.18f, 0.62f), null);
            StretchFull(modalOverlay);

            var modalCard = CreatePanel(modalOverlay, "ModalCard", CardBg, rounded);
            SetAnchors(modalCard, 0.06f, 0.22f, 0.94f, 0.80f);

            Image modalAccent = CreatePanel(modalCard, "ModalAccent", PrimaryTeal, rounded).GetComponent<Image>();
            SetAnchors(modalAccent.rectTransform, 0.05f, 0.92f, 0.95f, 0.96f);

            TMP_Text modalTitle = CreatePersianText(modalCard, "ModalTitle", "دوره‌ی درمان", 48, true, SoftSlate, TextAlignmentOptions.Center,
                0.06f, 0.78f, 0.94f, 0.90f);
            TMP_Text modalBody = CreatePersianText(modalCard, "ModalBody", "", 34, false, SoftSlate, TextAlignmentOptions.Right,
                0.07f, 0.44f, 0.93f, 0.76f);
            modalBody.enableWordWrapping = true;

            var hintBox = CreatePanel(modalCard, "ControlHintBox", new Color(0.95f, 0.96f, 0.97f, 1f), rounded);
            SetAnchors(hintBox, 0.07f, 0.27f, 0.93f, 0.42f);
            TMP_Text modalHint = CreatePersianText(hintBox, "ModalControlHint", "", 28, false, MutedSlate, TextAlignmentOptions.Center,
                0.04f, 0.06f, 0.96f, 0.94f);
            modalHint.enableWordWrapping = true;

            Button enterBtn = CreateButton(modalCard, "EnterMinigameButton", "ورود به مینی‌گیم", PrimaryTeal, Color.white, 42, rounded,
                0.10f, 0.12f, 0.90f, 0.23f);

            // Fallback M2 simulator panel (only shown if next minigame scene isn't built yet)
            var simPanel = CreatePanel(modalCard, "SandboxSimPanel", Color.clear, null);
            SetAnchors(simPanel, 0.06f, 0.11f, 0.94f, 0.25f);
            CreatePersianText(simPanel, "SimCaption", "شبیه‌ساز تست موقت (تا پیش از ساخت این مینی‌گیم):", 22, false, MutedSlate, TextAlignmentOptions.Center,
                0.02f, 0.66f, 0.98f, 1.0f);
            Button simWeak = CreateButton(simPanel, "SimWeakBtn", "ضعیف", new Color(0.82f, 0.36f, 0.34f, 1f), Color.white, 28, rounded,
                0.02f, 0.05f, 0.32f, 0.62f);
            Button simMed = CreateButton(simPanel, "SimMedBtn", "متوسط", new Color(0.88f, 0.62f, 0.20f, 1f), Color.white, 28, rounded,
                0.35f, 0.05f, 0.65f, 0.62f);
            Button simMax = CreateButton(simPanel, "SimMaxBtn", "حداکثری", new Color(0.22f, 0.68f, 0.44f, 1f), Color.white, 28, rounded,
                0.68f, 0.05f, 0.98f, 0.62f);
            simPanel.gameObject.SetActive(false);

            Button closeBtn = CreateButton(modalCard, "CloseModalButton", "بستن", SoftBorder, SoftSlate, 30, rounded,
                0.30f, 0.025f, 0.70f, 0.095f);
            modalOverlay.gameObject.SetActive(false);

            // Cycle End Monitoring Modal
            var endOverlay = CreatePanel(safeRoot, "CycleEndModal", new Color(0.10f, 0.14f, 0.18f, 0.66f), null);
            StretchFull(endOverlay);
            var endCard = CreatePanel(endOverlay, "EndCard", CardBg, rounded);
            SetAnchors(endCard, 0.06f, 0.24f, 0.94f, 0.78f);

            var greenBar = CreatePanel(endCard, "GreenBar", new Color(0.22f, 0.72f, 0.44f, 1f), rounded);
            SetAnchors(greenBar, 0.05f, 0.91f, 0.95f, 0.95f);
            CreatePersianText(endCard, "EndTitle", "رسیدن به تعادل و پایش", 50, true, new Color(0.16f, 0.56f, 0.34f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.77f, 0.94f, 0.89f);
            TMP_Text endDlg = CreatePersianText(endCard, "EndDialogue", "", 34, false, SoftSlate, TextAlignmentOptions.Center,
                0.07f, 0.45f, 0.93f, 0.75f);
            endDlg.enableWordWrapping = true;
            TMP_Text endNote = CreatePersianText(endCard, "EndNote", "", 28, false, MutedSlate, TextAlignmentOptions.Center,
                0.07f, 0.22f, 0.93f, 0.43f);
            endNote.enableWordWrapping = true;
            Button endMenuBtn = CreateButton(endCard, "EndMenuButton", "انتخاب سرطان دیگر", PrimaryTeal, Color.white, 40, rounded,
                0.14f, 0.06f, 0.86f, 0.18f);
            endOverlay.gameObject.SetActive(false);

            // Wire OutsideHubController
            var hubObj = new GameObject("OutsideHubController");
            var hubCtrl = hubObj.AddComponent<OutsideHubController>();
            hubCtrl.WireReferences(
                cancerTitle, turnBadge, batView,
                dlgText, outcomeBadge.gameObject, outcomeTxt,
                charImg, stageTxt,
                continueBtn, continueLbl, menuBtn,
                modalOverlay.gameObject, modalTitle, modalBody, modalHint, modalAccent,
                enterBtn, closeBtn,
                simPanel.gameObject, simWeak, simMed, simMax,
                endOverlay.gameObject, endDlg, endNote, endMenuBtn);

            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesDir}/{SceneNames.OutsideHub}.unity");
        }

        private static Button CreateCancerCard(Transform parent, string name, CancerProfileSO profile, Sprite rounded,
            float minX, float minY, float maxX, float maxY)
        {
            var cardRect = CreatePanel(parent, name, CardBg, rounded);
            SetAnchors(cardRect, minX, minY, maxX, maxY);

            var btn = cardRect.gameObject.AddComponent<Button>();
            btn.targetGraphic = cardRect.GetComponent<Image>();

            var stripe = CreatePanel(cardRect, "AccentStripe", profile != null ? profile.accentColor : PrimaryTeal, rounded);
            SetAnchors(stripe, 0.955f, 0.12f, 0.985f, 0.88f);

            string title = profile != null ? profile.displayTitle : name;
            string summary = profile != null ? profile.shortCardSummary : "";

            CreatePersianText(cardRect, "CardTitle", title, 44, true, SoftSlate, TextAlignmentOptions.Right,
                0.06f, 0.52f, 0.92f, 0.88f);
            TMP_Text sub = CreatePersianText(cardRect, "CardSummary", summary, 28, false, MutedSlate, TextAlignmentOptions.Right,
                0.06f, 0.12f, 0.92f, 0.50f);
            sub.enableWordWrapping = true;

            return btn;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color color, Sprite sprite)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            var img = obj.GetComponent<Image>();
            img.color = color;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
            }
            return obj.GetComponent<RectTransform>();
        }

        public static TMP_Text CreatePersianText(Transform parent, string name, string persianText, float fontSize, bool bold,
            Color color, TextAlignmentOptions align, float minX, float minY, float maxX, float maxY)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            SetAnchors(rect, minX, minY, maxX, maxY);

            var tmp = obj.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset font = LoadFont(bold);
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            RtlTextMeshPro.SetPersianText(tmp, persianText);
            return tmp;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, Color textColor,
            float fontSize, Sprite rounded, float minX, float minY, float maxX, float maxY)
        {
            var rect = CreatePanel(parent, name, bgColor, rounded);
            SetAnchors(rect, minX, minY, maxX, maxY);
            var btn = rect.gameObject.AddComponent<Button>();
            btn.targetGraphic = rect.GetComponent<Image>();

            CreatePersianText(rect, "Label", label, fontSize, true, textColor, TextAlignmentOptions.Center,
                0.04f, 0.05f, 0.96f, 0.95f);
            return btn;
        }

        public static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static void SetAnchors(RectTransform rect, float minX, float minY, float maxX, float maxY)
        {
            rect.anchorMin = new Vector2(minX, minY);
            rect.anchorMax = new Vector2(maxX, maxY);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static void UpdateBuildSettings(string[] scenePaths)
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (string path in scenePaths)
            {
                if (System.IO.File.Exists(path))
                    list.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
