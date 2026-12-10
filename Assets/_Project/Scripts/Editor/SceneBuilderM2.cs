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
            camObj.AddComponent<PortraitAspectEnforcer>();

            var esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();

            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5f;
            canvas.sortingOrder = 20;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            var bgPanel = CreatePanel(canvasObj.transform, "Background", bgColor, null);
            StretchFull(bgPanel);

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

            // 0. Intro 5-Second Reading Notice Splash Panel
            var introPanel = CreatePanel(safeRoot, "IntroSplashPanel", WarmBg, null);
            StretchFull(introPanel);

            var introCard = CreatePanel(introPanel, "IntroCard", CardBg, rounded);
            SetAnchors(introCard, 0.08f, 0.32f, 0.92f, 0.72f);

            var introAccent = CreatePanel(introCard, "IntroAccent", PrimaryTeal, rounded);
            SetAnchors(introAccent, 0.08f, 0.89f, 0.92f, 0.93f);

            CreatePersianText(introCard, "IntroHeading", "پیش از شروع", 44, true, PrimaryTeal, TextAlignmentOptions.Center,
                0.08f, 0.72f, 0.92f, 0.86f);
            CreatePersianText(introCard, "IntroMessage",
                "دوست عزیزم برای تجربه‌ی بهتر لطفاً متن‌های کوتاه فارسی ای که می‌بینی رو مطالعه کن",
                40, false, SoftSlate, TextAlignmentOptions.Center,
                0.08f, 0.28f, 0.92f, 0.70f);

            var progBg = CreatePanel(introCard, "ProgressBg", SoftBorder, rounded);
            SetAnchors(progBg, 0.14f, 0.12f, 0.86f, 0.17f);
            var progFillRect = CreatePanel(progBg, "ProgressFill", PrimaryTeal, rounded);
            StretchFull(progFillRect);
            Image progFillImg = progFillRect.GetComponent<Image>();
            progFillImg.type = Image.Type.Filled;
            progFillImg.fillMethod = Image.FillMethod.Horizontal;
            progFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            progFillImg.fillAmount = 0f;

            // 1. Title Panel (NO character picture; morale & hope informational card instead)
            var titlePanel = CreatePanel(safeRoot, "TitlePanel", Color.clear, null);
            StretchFull(titlePanel);
            titlePanel.gameObject.SetActive(false);

            CreatePersianText(titlePanel, "TitleHeading", "مسیر درمان", 82, true, SoftSlate, TextAlignmentOptions.Center,
                0.08f, 0.82f, 0.92f, 0.93f);
            CreatePersianText(titlePanel, "SubtitleText", "به امید روزی که دیو سرطان شکست بخورد", 38, true, PrimaryTeal, TextAlignmentOptions.Center,
                0.08f, 0.72f, 0.92f, 0.81f);

            // Morale & Cancer Overview Card (replaces character picture)
            var infoCard = CreatePanel(titlePanel, "CancerMoraleInfoCard", CardBg, rounded);
            SetAnchors(infoCard, 0.07f, 0.34f, 0.93f, 0.69f);
            var infoAccent = CreatePanel(infoCard, "InfoAccent", PrimaryTeal, rounded);
            SetAnchors(infoAccent, 0.06f, 0.91f, 0.94f, 0.95f);

            CreatePersianText(infoCard, "InfoTitle", "نقش روحیه در درمان سرطان", 40, true, SoftSlate, TextAlignmentOptions.Center,
                0.06f, 0.74f, 0.94f, 0.89f);
            CreatePersianText(infoCard, "InfoBody",
                "سرطان در بسیاری از موارد در آغاز پنهان است و درمان آن با دارو و پرتو همراه با عوارض طبیعی و گذرا پیش می‌رود. اما پژوهش‌ها و تجربه‌ی بیماران نشان می‌دهد هرچه روحیه‌ی فرد بالاتر و امیدش زنده‌تر باشد، بدن آرام‌تر با درمان همراه می‌شود و مسیر مبارزه آسان‌تر پیش می‌رود.",
                32, false, MutedSlate, TextAlignmentOptions.Center,
                0.07f, 0.08f, 0.93f, 0.72f);

            var startBtn = CreateButton(titlePanel, "StartButton", "شروع مسیر", PrimaryTeal, Color.white, 48, rounded,
                0.14f, 0.18f, 0.86f, 0.28f);

            CreatePersianText(titlePanel, "EmpathyFootnote",
                "بخش بزرگی از درمان سرطان با روحیه‌ی بالا و از درون اتفاق می‌افتد",
                28, false, MutedSlate, TextAlignmentOptions.Center,
                0.06f, 0.07f, 0.94f, 0.15f);

            // 2. Cancer Select Panel (NO character picture; updated heading + morale note)
            var selectPanel = CreatePanel(safeRoot, "CancerSelectPanel", Color.clear, null);
            StretchFull(selectPanel);
            selectPanel.gameObject.SetActive(false);

            CreatePersianText(selectPanel, "SelectHeading", "با کدوم سرطان می‌خوای بجنگی؟", 54, true, SoftSlate, TextAlignmentOptions.Center,
                0.06f, 0.86f, 0.94f, 0.95f);

            var selectInfoBox = CreatePanel(selectPanel, "SelectMoraleBox", new Color(0.92f, 0.96f, 0.97f, 1f), rounded);
            SetAnchors(selectInfoBox, 0.07f, 0.71f, 0.93f, 0.845f);
            CreatePersianText(selectInfoBox, "SelectHint",
                "هر سرطان مسیر درمانی و عوارض خودش را دارد، اما در همه‌ی آن‌ها هرچه روحیه‌ات بالاتر باشد، درمان آسان‌تر و مؤثرتر پیش می‌رود.",
                27, false, SoftSlate, TextAlignmentOptions.Center,
                0.05f, 0.08f, 0.95f, 0.92f);

            var lungProfile = gm.cancerProfiles[0];
            var colonProfile = gm.cancerProfiles[1];
            var leukemiaProfile = gm.cancerProfiles[2];

            Button lungBtn = CreateCancerCard(selectPanel, "LungCard", lungProfile, rounded, 0.07f, 0.50f, 0.93f, 0.68f);
            Button colonBtn = CreateCancerCard(selectPanel, "ColonCard", colonProfile, rounded, 0.07f, 0.29f, 0.93f, 0.47f);
            Button leukemiaBtn = CreateCancerCard(selectPanel, "LeukemiaCard", leukemiaProfile, rounded, 0.07f, 0.08f, 0.93f, 0.26f);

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
            TMP_Text briefBody = CreatePersianText(briefCard, "BriefBody", "", 36, false, SoftSlate, TextAlignmentOptions.Right,
                0.08f, 0.16f, 0.92f, 0.74f);

            Button briefConfirmBtn = CreateButton(briefPanel, "BriefConfirmButton", "ورود به مسیر درمان", PrimaryTeal, Color.white, 44, rounded,
                0.12f, 0.12f, 0.88f, 0.21f);
            Button briefBackBtn = CreateButton(briefPanel, "BriefBackButton", "بازگشت", SoftBorder, SoftSlate, 36, rounded,
                0.28f, 0.04f, 0.72f, 0.10f);

            // Wire MenuController
            var controllerObj = new GameObject("MenuController");
            var menuCtrl = controllerObj.AddComponent<MenuController>();
            menuCtrl.WireReferences(
                introPanel.gameObject, progFillImg,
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

            // Upper-mid 17%: Character Dialogue Bubble + Outcome Badge
            var dlgCard = CreatePanel(safeRoot, "DialogueBubble", CardBg, rounded);
            SetAnchors(dlgCard, 0.04f, 0.64f, 0.96f, 0.818f);
            TMP_Text dlgText = CreatePersianText(dlgCard, "DialogueText", "", 31, false, SoftSlate, TextAlignmentOptions.Center,
                0.05f, 0.24f, 0.95f, 0.94f);

            var outcomeBadge = CreatePanel(dlgCard, "LastOutcomeBadge", new Color(0.91f, 0.95f, 0.97f, 1f), rounded);
            SetAnchors(outcomeBadge, 0.06f, 0.04f, 0.94f, 0.22f);
            TMP_Text outcomeTxt = CreatePersianText(outcomeBadge, "LastOutcomeText", "", 24, true, PrimaryTeal, TextAlignmentOptions.Center,
                0.03f, 0.05f, 0.97f, 0.95f);
            outcomeBadge.gameObject.SetActive(false);

            // Center 45%: Head-to-Toe Full Character Figure
            var charZone = CreatePanel(safeRoot, "CharacterZone", Color.clear, null);
            SetAnchors(charZone, 0.08f, 0.185f, 0.92f, 0.63f);

            var charObj = new GameObject("CharacterImage", typeof(RectTransform), typeof(Image));
            charObj.transform.SetParent(charZone, false);
            var charRect = charObj.GetComponent<RectTransform>();
            SetAnchors(charRect, 0.08f, 0.11f, 0.92f, 0.98f);
            var charImg = charObj.GetComponent<Image>();
            charImg.sprite = LoadSprite("Character_0_Normal.png");
            charImg.preserveAspect = true;

            TMP_Text stageTxt = CreatePersianText(charZone, "SideEffectStageText", "وضعیت ظاهری: بدون عوارض ظاهری", 27, false, MutedSlate, TextAlignmentOptions.Center,
                0.03f, 0.00f, 0.97f, 0.105f);

            // Bottom: Continue Treatment & Menu buttons
            var continueBtn = CreateButton(safeRoot, "ContinueTreatmentButton", "ادامه‌ی درمان", PrimaryTeal, Color.white, 46, rounded,
                0.08f, 0.085f, 0.92f, 0.17f);
            TMP_Text continueLbl = continueBtn.GetComponentInChildren<TMP_Text>();

            var menuBtn = CreateButton(safeRoot, "MenuButton", "بازگشت به صفحه‌ی اصلی", SoftBorder, SoftSlate, 30, rounded,
                0.24f, 0.02f, 0.76f, 0.072f);

            // Treatment Brief Modal
            var modalOverlay = CreatePanel(safeRoot, "TreatmentBriefModal", new Color(0.10f, 0.14f, 0.18f, 0.62f), null);
            StretchFull(modalOverlay);

            var modalCard = CreatePanel(modalOverlay, "ModalCard", CardBg, rounded);
            SetAnchors(modalCard, 0.06f, 0.22f, 0.94f, 0.80f);

            Image modalAccent = CreatePanel(modalCard, "ModalAccent", PrimaryTeal, rounded).GetComponent<Image>();
            SetAnchors(modalAccent.rectTransform, 0.05f, 0.92f, 0.95f, 0.96f);

            TMP_Text modalTitle = CreatePersianText(modalCard, "ModalTitle", "دوره‌ی درمان", 46, true, SoftSlate, TextAlignmentOptions.Center,
                0.06f, 0.78f, 0.94f, 0.90f);
            TMP_Text modalBody = CreatePersianText(modalCard, "ModalBody", "", 33, false, SoftSlate, TextAlignmentOptions.Right,
                0.07f, 0.44f, 0.93f, 0.76f);

            var hintBox = CreatePanel(modalCard, "ControlHintBox", new Color(0.95f, 0.96f, 0.97f, 1f), rounded);
            SetAnchors(hintBox, 0.07f, 0.27f, 0.93f, 0.42f);
            TMP_Text modalHint = CreatePersianText(hintBox, "ModalControlHint", "", 27, false, MutedSlate, TextAlignmentOptions.Center,
                0.04f, 0.06f, 0.96f, 0.94f);

            Button enterBtn = CreateButton(modalCard, "EnterMinigameButton", "ورود به مینی‌گیم", PrimaryTeal, Color.white, 42, rounded,
                0.10f, 0.12f, 0.90f, 0.23f);

            var simPanel = CreatePanel(modalCard, "SandboxSimPanel", Color.clear, null);
            SetAnchors(simPanel, 0.06f, 0.11f, 0.94f, 0.25f);
            CreatePersianText(simPanel, "SimCaption", "شبیه‌ساز تست موقت:", 22, false, MutedSlate, TextAlignmentOptions.Center,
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

            // Cycle End Monitoring Modal (respectful closure; NO pushing to test other cancers!)
            var endOverlay = CreatePanel(safeRoot, "CycleEndModal", new Color(0.10f, 0.14f, 0.18f, 0.66f), null);
            StretchFull(endOverlay);
            var endCard = CreatePanel(endOverlay, "EndCard", CardBg, rounded);
            SetAnchors(endCard, 0.06f, 0.20f, 0.94f, 0.80f);

            var greenBar = CreatePanel(endCard, "GreenBar", new Color(0.22f, 0.72f, 0.44f, 1f), rounded);
            SetAnchors(greenBar, 0.05f, 0.92f, 0.95f, 0.96f);
            CreatePersianText(endCard, "EndTitle", "رسیدن به تعادل و آرامش", 48, true, new Color(0.16f, 0.56f, 0.34f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.78f, 0.94f, 0.90f);
            TMP_Text endDlg = CreatePersianText(endCard, "EndDialogue", "", 33, false, SoftSlate, TextAlignmentOptions.Center,
                0.07f, 0.48f, 0.93f, 0.76f);
            TMP_Text endNote = CreatePersianText(endCard, "EndNote", "", 28, false, MutedSlate, TextAlignmentOptions.Center,
                0.07f, 0.26f, 0.93f, 0.46f);
            Button endMenuBtn = CreateButton(endCard, "EndMenuButton", "بازگشت به صفحه‌ی اصلی", PrimaryTeal, Color.white, 38, rounded,
                0.14f, 0.13f, 0.86f, 0.23f);
            Button endQuitBtn = CreateButton(endCard, "EndQuitButton", "خروج از بازی", SoftBorder, SoftSlate, 32, rounded,
                0.26f, 0.03f, 0.74f, 0.11f);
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
                endOverlay.gameObject, endDlg, endNote, endMenuBtn, endQuitBtn);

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

            CreatePersianText(cardRect, "CardTitle", title, 42, true, SoftSlate, TextAlignmentOptions.Right,
                0.06f, 0.54f, 0.92f, 0.88f);
            CreatePersianText(cardRect, "CardSummary", summary, 27, false, MutedSlate, TextAlignmentOptions.Right,
                0.06f, 0.10f, 0.92f, 0.52f);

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
            tmp.textWrappingMode = TextWrappingModes.Normal;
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

        /// <summary>
        /// Builds the standardized auto-opening pre-minigame slide tutorial modal with Next, Back, and Skip controls.
        /// Optional dual-handle icon row is displayed on slide 2 (used by MG4 Mirror Light).
        /// </summary>
        public static MinigameTutorialOverlay CreateTutorialOverlay(
            Transform safeRoot, Sprite rounded,
            Sprite optBlueIcon = null, string optBlueLabel = null,
            Sprite optYellowIcon = null, string optYellowLabel = null)
        {
            var overlay = CreatePanel(safeRoot, "TutorialOverlay", new Color(0.06f, 0.09f, 0.14f, 0.80f), null);
            StretchFull(overlay);

            var card = CreatePanel(overlay, "TutorialCard", CardBg, rounded);
            SetAnchors(card, 0.06f, 0.18f, 0.94f, 0.84f);

            var accent = CreatePanel(card, "AccentBar", PrimaryTeal, rounded);
            SetAnchors(accent, 0.05f, 0.935f, 0.95f, 0.965f);

            TMP_Text counterTxt = CreatePersianText(card, "SlideCounterText", "آموزش ۱ از ۳", 28, true, PrimaryTeal, TextAlignmentOptions.Right,
                0.42f, 0.845f, 0.94f, 0.92f);

            Button skipBtn = CreateButton(card, "SkipButton", "رد کردن", SoftBorder, SoftSlate, 28, rounded,
                0.05f, 0.845f, 0.36f, 0.92f);

            TMP_Text titleTxt = CreatePersianText(card, "SlideTitleText", "راهنمای مینی‌گیم", 40, true, SoftSlate, TextAlignmentOptions.Center,
                0.06f, 0.72f, 0.94f, 0.835f);

            bool hasVisualRow = optBlueIcon != null || optYellowIcon != null;
            float bodyMinY = hasVisualRow ? 0.435f : 0.22f;
            TMP_Text bodyTxt = CreatePersianText(card, "SlideBodyText", "", 31, false, MutedSlate, TextAlignmentOptions.Center,
                0.07f, bodyMinY, 0.93f, 0.71f);

            GameObject visualRowObj = null;
            if (hasVisualRow)
            {
                var visualRow = CreatePanel(card, "HandleVisualRow", Color.clear, null);
                SetAnchors(visualRow, 0.05f, 0.195f, 0.95f, 0.425f);
                visualRowObj = visualRow.gameObject;

                if (optBlueIcon != null)
                {
                    var blueBox = CreatePanel(visualRow, "BlueHandleBox", new Color(0.89f, 0.94f, 0.99f, 1f), rounded);
                    SetAnchors(blueBox, 0.52f, 0.04f, 0.99f, 0.96f);

                    var iconObj = new GameObject("BlueIcon", typeof(RectTransform), typeof(Image));
                    iconObj.transform.SetParent(blueBox, false);
                    SetAnchors(iconObj.GetComponent<RectTransform>(), 0.28f, 0.42f, 0.72f, 0.94f);
                    var iconImg = iconObj.GetComponent<Image>();
                    iconImg.sprite = optBlueIcon;
                    iconImg.preserveAspect = true;

                    CreatePersianText(blueBox, "BlueLabel", optBlueLabel ?? "دستگیره آبی: بالا و پایین در ردیف", 23, true,
                        new Color(0.11f, 0.36f, 0.66f, 1f), TextAlignmentOptions.Center,
                        0.04f, 0.04f, 0.96f, 0.40f);
                }

                if (optYellowIcon != null)
                {
                    var yellowBox = CreatePanel(visualRow, "YellowHandleBox", new Color(0.99f, 0.96f, 0.85f, 1f), rounded);
                    SetAnchors(yellowBox, 0.01f, 0.04f, 0.48f, 0.96f);

                    var iconObj = new GameObject("YellowIcon", typeof(RectTransform), typeof(Image));
                    iconObj.transform.SetParent(yellowBox, false);
                    SetAnchors(iconObj.GetComponent<RectTransform>(), 0.28f, 0.42f, 0.72f, 0.94f);
                    var iconImg = iconObj.GetComponent<Image>();
                    iconImg.sprite = optYellowIcon;
                    iconImg.preserveAspect = true;

                    CreatePersianText(yellowBox, "YellowLabel", optYellowLabel ?? "دستگیره زرد: چرخش حول آینه", 23, true,
                        new Color(0.58f, 0.38f, 0.04f, 1f), TextAlignmentOptions.Center,
                        0.04f, 0.04f, 0.96f, 0.40f);
                }

                visualRowObj.SetActive(false);
            }

            Button prevBtn = CreateButton(card, "PrevButton", "قبلی", SoftBorder, SoftSlate, 32, rounded,
                0.06f, 0.05f, 0.36f, 0.165f);
            Button nextBtn = CreateButton(card, "NextButton", "صفحه‌ی بعد", PrimaryTeal, Color.white, 36, rounded,
                0.40f, 0.05f, 0.94f, 0.165f);
            TMP_Text nextLbl = nextBtn.GetComponentInChildren<TMP_Text>();

            var tutComp = overlay.gameObject.AddComponent<MinigameTutorialOverlay>();
            tutComp.WireReferences(counterTxt, titleTxt, bodyTxt, visualRowObj, prevBtn, nextBtn, nextLbl, skipBtn);
            overlay.gameObject.SetActive(false);
            return tutComp;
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
