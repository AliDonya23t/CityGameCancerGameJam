using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Minigames.MG1;
using CancerGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Editor
{
    public static class SceneBuilderM3
    {
        private const string ScenesDir = "Assets/_Project/Scenes";

        [MenuItem("CancerGame/Build M3 Scene (MG1 Pill River)")]
        public static void BuildM3Scene()
        {
            SceneBuilderM2.ConfigureAllSprites();
            Color vesselBg = new Color(0.16f, 0.11f, 0.15f, 1f);
            var (canvas, safeRoot) = SceneBuilderM2.CreatePortraitCanvasScene(SceneNames.MG1_PillRiver, vesselBg);

            // Remove full-screen opaque UI background image so 2D sprites in camera render visibly!
            Transform bgTr = canvas.transform.Find("Background");
            if (bgTr != null) Object.DestroyImmediate(bgTr.gameObject);

            Sprite rounded = SceneBuilderM2.LoadSprite("UI_RoundedRect.png");

            // Top HUD bar
            var hudBar = SceneBuilderM2.CreatePanel(safeRoot, "TopHud", new Color(0.10f, 0.13f, 0.18f, 0.85f), rounded);
            SceneBuilderM2.SetAnchors(hudBar, 0.03f, 0.89f, 0.97f, 0.985f);

            TMP_Text scoreTxt = SceneBuilderM2.CreatePersianText(hudBar, "ScoreText", "امتیاز: ۰", 36, true, Color.white, TextAlignmentOptions.Right,
                0.52f, 0.45f, 0.96f, 0.92f);
            TMP_Text heartsTxt = SceneBuilderM2.CreatePersianText(hudBar, "HeartsText", "جان: ۲", 34, true, new Color(0.98f, 0.56f, 0.58f, 1f), TextAlignmentOptions.Left,
                0.04f, 0.45f, 0.48f, 0.92f);

            SceneBuilderM2.CreatePersianText(hudBar, "FuelLabel", "سوخت:", 24, false, new Color(0.96f, 0.84f, 0.48f, 1f), TextAlignmentOptions.Right,
                0.76f, 0.06f, 0.96f, 0.44f);
            var fuelBg = SceneBuilderM2.CreatePanel(hudBar, "FuelBg", new Color(0.24f, 0.28f, 0.34f, 1f), rounded);
            SceneBuilderM2.SetAnchors(fuelBg, 0.05f, 0.14f, 0.74f, 0.36f);

            var fuelFillRect = SceneBuilderM2.CreatePanel(fuelBg, "FuelFill", new Color(0.95f, 0.74f, 0.22f, 1f), rounded);
            SceneBuilderM2.StretchFull(fuelFillRect);
            Image fuelFill = fuelFillRect.GetComponent<Image>();
            fuelFill.type = Image.Type.Filled;
            fuelFill.fillMethod = Image.FillMethod.Horizontal;
            fuelFill.fillOrigin = (int)Image.OriginHorizontal.Left;

            // Result overlay modal
            var resOverlay = SceneBuilderM2.CreatePanel(safeRoot, "ResultOverlay", new Color(0.08f, 0.10f, 0.14f, 0.75f), null);
            SceneBuilderM2.StretchFull(resOverlay);
            var resCard = SceneBuilderM2.CreatePanel(resOverlay, "ResultCard", Color.white, rounded);
            SceneBuilderM2.SetAnchors(resCard, 0.08f, 0.32f, 0.92f, 0.68f);

            TMP_Text resTitle = SceneBuilderM2.CreatePersianText(resCard, "ResultTitle", "پایان دوره‌ی قرص", 48, true, new Color(0.16f, 0.21f, 0.27f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.70f, 0.94f, 0.92f);
            TMP_Text resDetail = SceneBuilderM2.CreatePersianText(resCard, "ResultDetail", "", 36, false, new Color(0.28f, 0.34f, 0.42f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.32f, 0.94f, 0.68f);
            Button resBtn = SceneBuilderM2.CreateButton(resCard, "ResultContinueBtn", "بازگشت به وضعیت بیمار", new Color(0.18f, 0.54f, 0.64f, 1f), Color.white, 38, rounded,
                0.12f, 0.08f, 0.88f, 0.26f);
            resOverlay.gameObject.SetActive(false);

            // Auto-opening slide tutorial overlay
            MinigameTutorialOverlay tutOverlay = SceneBuilderM2.CreateTutorialOverlay(safeRoot, rounded);

            // Manager GameObject
            var mgrObj = new GameObject("PillRiverManager");
            var mgr = mgrObj.AddComponent<PillRiverManager>();
            mgr.WireReferences(
                SceneBuilderM2.LoadSprite("Sprite_Pill.png"),
                SceneBuilderM2.LoadSprite("Sprite_CellCancerBubbly.png"),
                SceneBuilderM2.LoadSprite("Sprite_CellHealthyTissue.png"),
                SceneBuilderM2.LoadSprite("Sprite_FuelCapsule.png"),
                SceneBuilderM2.LoadSprite("Shape_Circle.png"),
                SceneBuilderM2.LoadSprite("UI_RoundedRect.png"),
                scoreTxt, heartsTxt, fuelFill,
                tutOverlay,
                resOverlay.gameObject, resTitle, resDetail, resBtn);

            string scenePath = $"{ScenesDir}/{SceneNames.MG1_PillRiver}.unity";
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
        }

        public static void AddSceneToBuildSettings(string scenePath)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list)
            {
                if (s.path == scenePath) return;
            }
            list.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
