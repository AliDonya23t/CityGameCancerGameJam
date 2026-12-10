using CancerGame.Core;
using CancerGame.Minigames.MG2;
using CancerGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Editor
{
    public static class SceneBuilderM4
    {
        private const string ScenesDir = "Assets/_Project/Scenes";

        [MenuItem("CancerGame/Build M4 Scene (MG2 Drug Runner)")]
        public static void BuildM4Scene()
        {
            SceneBuilderM2.ConfigureAllSprites();
            Color bgCol = new Color(0.08f, 0.13f, 0.19f, 1f);
            var (canvas, safeRoot) = SceneBuilderM2.CreatePortraitCanvasScene(SceneNames.MG2_DrugRunner, bgCol);

            Transform bgTr = canvas.transform.Find("Background");
            if (bgTr != null) Object.DestroyImmediate(bgTr.gameObject);

            Sprite rounded = SceneBuilderM2.LoadSprite("UI_RoundedRect.png");

            // Top HUD
            var hudBar = SceneBuilderM2.CreatePanel(safeRoot, "TopHud", new Color(0.06f, 0.10f, 0.15f, 0.88f), rounded);
            SceneBuilderM2.SetAnchors(hudBar, 0.03f, 0.885f, 0.97f, 0.985f);

            TMP_Text obsTxt = SceneBuilderM2.CreatePersianText(hudBar, "ObstaclesText", "موانع ردشده: ۰", 36, true, Color.white, TextAlignmentOptions.Right,
                0.42f, 0.48f, 0.96f, 0.94f);
            TMP_Text spdTxt = SceneBuilderM2.CreatePersianText(hudBar, "SpeedText", "سرعت: ۵.۰", 30, false, new Color(0.58f, 0.88f, 0.96f, 1f), TextAlignmentOptions.Left,
                0.04f, 0.48f, 0.40f, 0.94f);
            TMP_Text progTxt = SceneBuilderM2.CreatePersianText(hudBar, "TierProgressText", "هدف حد نصاب: ۳۰ مانع", 26, false, new Color(0.82f, 0.90f, 0.94f, 1f), TextAlignmentOptions.Center,
                0.04f, 0.06f, 0.96f, 0.44f);

            // Subtle bottom control hint
            SceneBuilderM2.CreatePersianText(safeRoot, "ControlHint", "لمس یا کشیدن به چپ و راست برای تغییر مسیر", 24, false, new Color(0.75f, 0.84f, 0.90f, 0.7f), TextAlignmentOptions.Center,
                0.06f, 0.02f, 0.94f, 0.065f);

            // Result overlay
            var resOverlay = SceneBuilderM2.CreatePanel(safeRoot, "ResultOverlay", new Color(0.06f, 0.09f, 0.14f, 0.78f), null);
            SceneBuilderM2.StretchFull(resOverlay);
            var resCard = SceneBuilderM2.CreatePanel(resOverlay, "ResultCard", Color.white, rounded);
            SceneBuilderM2.SetAnchors(resCard, 0.08f, 0.32f, 0.92f, 0.68f);

            TMP_Text resTitle = SceneBuilderM2.CreatePersianText(resCard, "ResultTitle", "پایان دارودرمانی ۱", 48, true, new Color(0.16f, 0.21f, 0.27f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.70f, 0.94f, 0.92f);
            TMP_Text resDetail = SceneBuilderM2.CreatePersianText(resCard, "ResultDetail", "", 34, false, new Color(0.28f, 0.34f, 0.42f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.32f, 0.94f, 0.68f);
            Button resBtn = SceneBuilderM2.CreateButton(resCard, "ResultContinueBtn", "بازگشت به وضعیت بیمار", new Color(0.18f, 0.54f, 0.64f, 1f), Color.white, 38, rounded,
                0.12f, 0.08f, 0.88f, 0.26f);
            resOverlay.gameObject.SetActive(false);

            MinigameTutorialOverlay tutOverlay = SceneBuilderM2.CreateTutorialOverlay(safeRoot, rounded);

            var mgrObj = new GameObject("DrugRunnerManager");
            var mgr = mgrObj.AddComponent<DrugRunnerManager>();
            mgr.WireReferences(
                SceneBuilderM2.LoadSprite("Sprite_Pill.png"),
                SceneBuilderM2.LoadSprite("Sprite_CellHealthyTissue.png"),
                rounded,
                obsTxt, spdTxt, progTxt,
                tutOverlay,
                resOverlay.gameObject, resTitle, resDetail, resBtn);

            string scenePath = $"{ScenesDir}/{SceneNames.MG2_DrugRunner}.unity";
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            SceneBuilderM3.AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
        }
    }
}
