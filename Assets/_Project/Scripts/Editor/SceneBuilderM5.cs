using CancerGame.Core;
using CancerGame.Minigames.MG3;
using CancerGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Editor
{
    public static class SceneBuilderM5
    {
        private const string ScenesDir = "Assets/_Project/Scenes";

        [MenuItem("CancerGame/Build M5 Scene (MG3 Cell Sort)")]
        public static void BuildM5Scene()
        {
            SceneBuilderM2.ConfigureAllSprites();
            Color warmLabBg = new Color(0.955f, 0.945f, 0.925f, 1f);
            Color darkSlate = new Color(0.16f, 0.21f, 0.27f, 1f);
            var (canvas, safeRoot) = SceneBuilderM2.CreatePortraitCanvasScene(SceneNames.MG3_CellSort, warmLabBg);
            Sprite rounded = SceneBuilderM2.LoadSprite("UI_RoundedRect.png");

            // Top HUD
            var hudBar = SceneBuilderM2.CreatePanel(safeRoot, "TopHud", Color.white, rounded);
            SceneBuilderM2.SetAnchors(hudBar, 0.03f, 0.89f, 0.97f, 0.985f);

            TMP_Text remTxt = SceneBuilderM2.CreatePersianText(hudBar, "RemainingText", "باقیمانده: ۳۰", 34, true, darkSlate, TextAlignmentOptions.Right,
                0.56f, 0.46f, 0.96f, 0.92f);
            TMP_Text timeTxt = SceneBuilderM2.CreatePersianText(hudBar, "TimerText", "زمان: ۰۰:۰۰", 34, true, new Color(0.18f, 0.54f, 0.64f, 1f), TextAlignmentOptions.Left,
                0.04f, 0.46f, 0.50f, 0.92f);
            TMP_Text scoreTxt = SceneBuilderM2.CreatePersianText(hudBar, "LiveScoreText", "امتیاز فعلی: ۳۶۰۰۰", 26, false, new Color(0.36f, 0.42f, 0.50f, 1f), TextAlignmentOptions.Center,
                0.04f, 0.06f, 0.96f, 0.44f);

            // Mixing dish tray for 30 cells
            var trayRect = SceneBuilderM2.CreatePanel(safeRoot, "CellTray", new Color(0.99f, 0.985f, 0.975f, 1f), rounded);
            SceneBuilderM2.SetAnchors(trayRect, 0.03f, 0.275f, 0.97f, 0.875f);

            // Bottom 3 target jars
            var jarContainer = SceneBuilderM2.CreatePanel(safeRoot, "JarsArea", Color.clear, null);
            SceneBuilderM2.SetAnchors(jarContainer, 0.03f, 0.03f, 0.97f, 0.255f);

            string[] jarNames = { "گلبول سفید", "قرمز سالم", "سرطانی حباب‌دار" };
            string[] iconFiles = { "Sprite_CellWhite.png", "Sprite_CellRedHealthy.png", "Sprite_CellCancerBubbly.png" };
            Color[] jarColors =
            {
                new Color(0.84f, 0.91f, 0.98f, 1f),
                new Color(0.98f, 0.86f, 0.87f, 1f),
                new Color(0.92f, 0.76f, 0.80f, 1f)
            };

            RectTransform[] jarRects = new RectTransform[3];
            TMP_Text[] jarCounts = new TMP_Text[3];

            for (int i = 0; i < 3; i++)
            {
                float minX = i * 0.34f;
                float maxX = minX + 0.32f;
                var jar = SceneBuilderM2.CreatePanel(jarContainer, $"Jar_{i}", jarColors[i], rounded);
                SceneBuilderM2.SetAnchors(jar, minX, 0.02f, maxX, 0.98f);
                jarRects[i] = jar;

                // Preview icon inside jar
                var iconObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconObj.transform.SetParent(jar, false);
                var iconRect = iconObj.GetComponent<RectTransform>();
                SceneBuilderM2.SetAnchors(iconRect, 0.24f, 0.44f, 0.76f, 0.90f);
                var iconImg = iconObj.GetComponent<Image>();
                iconImg.sprite = SceneBuilderM2.LoadSprite(iconFiles[i]);
                iconImg.preserveAspect = true;

                SceneBuilderM2.CreatePersianText(jar, "JarTitle", jarNames[i], 26, true, darkSlate, TextAlignmentOptions.Center,
                    0.04f, 0.20f, 0.96f, 0.44f);
                jarCounts[i] = SceneBuilderM2.CreatePersianText(jar, "JarCount", "۰ از ۱۰", 24, false, new Color(0.30f, 0.36f, 0.44f, 1f), TextAlignmentOptions.Center,
                    0.04f, 0.03f, 0.96f, 0.21f);
            }

            // Result overlay
            var resOverlay = SceneBuilderM2.CreatePanel(safeRoot, "ResultOverlay", new Color(0.08f, 0.11f, 0.15f, 0.74f), null);
            SceneBuilderM2.StretchFull(resOverlay);
            var resCard = SceneBuilderM2.CreatePanel(resOverlay, "ResultCard", Color.white, rounded);
            SceneBuilderM2.SetAnchors(resCard, 0.07f, 0.31f, 0.93f, 0.69f);

            TMP_Text resTitle = SceneBuilderM2.CreatePersianText(resCard, "ResultTitle", "پایان تفکیک سلولی", 44, true, darkSlate, TextAlignmentOptions.Center,
                0.06f, 0.70f, 0.94f, 0.92f);
            TMP_Text resDetail = SceneBuilderM2.CreatePersianText(resCard, "ResultDetail", "", 34, false, new Color(0.28f, 0.34f, 0.42f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.32f, 0.94f, 0.68f);
            Button resBtn = SceneBuilderM2.CreateButton(resCard, "ResultContinueBtn", "بازگشت به وضعیت بیمار", new Color(0.18f, 0.54f, 0.64f, 1f), Color.white, 38, rounded,
                0.12f, 0.08f, 0.88f, 0.26f);
            resOverlay.gameObject.SetActive(false);

            MinigameTutorialOverlay tutOverlay = SceneBuilderM2.CreateTutorialOverlay(safeRoot, rounded);

            var mgrObj = new GameObject("CellSortManager");
            var mgr = mgrObj.AddComponent<CellSortManager>();
            mgr.WireReferences(
                SceneBuilderM2.LoadSprite("Sprite_CellWhite.png"),
                SceneBuilderM2.LoadSprite("Sprite_CellRedHealthy.png"),
                SceneBuilderM2.LoadSprite("Sprite_CellCancerBubbly.png"),
                canvas, trayRect, jarRects, jarCounts,
                remTxt, timeTxt, scoreTxt,
                tutOverlay,
                resOverlay.gameObject, resTitle, resDetail, resBtn);

            string scenePath = $"{ScenesDir}/{SceneNames.MG3_CellSort}.unity";
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            SceneBuilderM3.AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
        }
    }
}
