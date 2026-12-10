using CancerGame.Core;
using CancerGame.Minigames.MG4;
using CancerGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Editor
{
    public static class SceneBuilderM6
    {
        private const string ScenesDir = "Assets/_Project/Scenes";

        [MenuItem("CancerGame/Build M6 Scene (MG4 Mirror Light)")]
        public static void BuildM6Scene()
        {
            SceneBuilderM2.ConfigureAllSprites();
            Color darkOpticsBg = new Color(0.09f, 0.12f, 0.17f, 1f);
            var (canvas, safeRoot) = SceneBuilderM2.CreatePortraitCanvasScene(SceneNames.MG4_MirrorLight, darkOpticsBg);

            Transform bgTr = canvas.transform.Find("Background");
            if (bgTr != null) Object.DestroyImmediate(bgTr.gameObject);

            Sprite rounded = SceneBuilderM2.LoadSprite("UI_RoundedRect.png");

            // Top HUD
            var hudBar = SceneBuilderM2.CreatePanel(safeRoot, "TopHud", new Color(0.07f, 0.10f, 0.14f, 0.88f), rounded);
            SceneBuilderM2.SetAnchors(hudBar, 0.03f, 0.90f, 0.97f, 0.985f);

            SceneBuilderM2.CreatePersianText(hudBar, "TitleText", "پرتودرمانی ۱: آینه و نور", 34, true, new Color(1f, 0.86f, 0.42f, 1f), TextAlignmentOptions.Right,
                0.38f, 0.46f, 0.96f, 0.94f);
            TMP_Text timeTxt = SceneBuilderM2.CreatePersianText(hudBar, "TimerText", "زمان: ۰۰:۰۰", 34, true, Color.white, TextAlignmentOptions.Left,
                0.04f, 0.46f, 0.36f, 0.94f);
            TMP_Text statTxt = SceneBuilderM2.CreatePersianText(hudBar, "StatusText", "دستگیره آبی: حرکت در ردیف | دستگیره زرد: چرخش آینه", 24, false, new Color(0.80f, 0.88f, 0.94f, 1f), TextAlignmentOptions.Center,
                0.04f, 0.04f, 0.96f, 0.44f);

            // Result overlay
            var resOverlay = SceneBuilderM2.CreatePanel(safeRoot, "ResultOverlay", new Color(0.06f, 0.09f, 0.14f, 0.78f), null);
            SceneBuilderM2.StretchFull(resOverlay);
            var resCard = SceneBuilderM2.CreatePanel(resOverlay, "ResultCard", Color.white, rounded);
            SceneBuilderM2.SetAnchors(resCard, 0.07f, 0.32f, 0.93f, 0.68f);

            TMP_Text resTitle = SceneBuilderM2.CreatePersianText(resCard, "ResultTitle", "پرتو به تومور رسید!", 46, true, new Color(0.16f, 0.21f, 0.27f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.70f, 0.94f, 0.92f);
            TMP_Text resDetail = SceneBuilderM2.CreatePersianText(resCard, "ResultDetail", "", 34, false, new Color(0.28f, 0.34f, 0.42f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.32f, 0.94f, 0.68f);
            Button resBtn = SceneBuilderM2.CreateButton(resCard, "ResultContinueBtn", "بازگشت به وضعیت بیمار", new Color(0.18f, 0.54f, 0.64f, 1f), Color.white, 38, rounded,
                0.12f, 0.08f, 0.88f, 0.26f);
            resOverlay.gameObject.SetActive(false);

            Sprite blueHandle = SceneBuilderM2.LoadSprite("Sprite_HandleMoveBlue.png");
            Sprite yellowHandle = SceneBuilderM2.LoadSprite("Sprite_HandleRotateYellow.png");
            Sprite orbitRing = SceneBuilderM2.LoadSprite("Sprite_OrbitRing.png");

            MinigameTutorialOverlay tutOverlay = SceneBuilderM2.CreateTutorialOverlay(
                safeRoot, rounded,
                blueHandle, "دستگیره‌ی آبی:\nفقط بالا و پایین در ردیف",
                yellowHandle, "دستگیره‌ی زرد:\nچرخش حول آینه و تغییر جهت");

            var mgrObj = new GameObject("MirrorPuzzleManager");
            var mgr = mgrObj.AddComponent<MirrorPuzzleManager>();
            mgr.WireReferences(
                SceneBuilderM2.LoadSprite("Sprite_MirrorBar.png"),
                SceneBuilderM2.LoadSprite("Shape_Circle.png"),
                rounded,
                SceneBuilderM2.LoadSprite("Sprite_CellHealthyTissue.png"),
                SceneBuilderM2.LoadSprite("Sprite_CellCancerBubbly.png"),
                SceneBuilderM2.LoadSprite("Sprite_ArrowUp.png"),
                blueHandle, yellowHandle, orbitRing,
                timeTxt, statTxt,
                tutOverlay,
                resOverlay.gameObject, resTitle, resDetail, resBtn);

            string scenePath = $"{ScenesDir}/{SceneNames.MG4_MirrorLight}.unity";
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            SceneBuilderM3.AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
        }
    }
}
