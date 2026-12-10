using CancerGame.Core;
using CancerGame.Minigames.MG5;
using CancerGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Editor
{
    public static class SceneBuilderM7
    {
        private const string ScenesDir = "Assets/_Project/Scenes";

        [MenuItem("CancerGame/Build M7 Scene (MG5 Beam Grid 6x6)")]
        public static void BuildM7Scene()
        {
            SceneBuilderM2.ConfigureAllSprites();
            Color darkBg = new Color(0.08f, 0.11f, 0.16f, 1f);
            var (_, safeRoot) = SceneBuilderM2.CreatePortraitCanvasScene(SceneNames.MG5_BeamGrid, darkBg);

            Sprite rounded = SceneBuilderM2.LoadSprite("UI_RoundedRect.png");
            Sprite arrowUp = SceneBuilderM2.LoadSprite("Sprite_ArrowUp.png");

            // Top HUD
            var hudBar = SceneBuilderM2.CreatePanel(safeRoot, "TopHud", new Color(0.11f, 0.15f, 0.21f, 1f), rounded);
            SceneBuilderM2.SetAnchors(hudBar, 0.03f, 0.88f, 0.97f, 0.985f);

            TMP_Text stageTxt = SceneBuilderM2.CreatePersianText(hudBar, "StageText", "مرحله ۱ از ۶", 38, true, new Color(1f, 0.86f, 0.36f, 1f), TextAlignmentOptions.Right,
                0.48f, 0.48f, 0.96f, 0.94f);
            TMP_Text misTxt = SceneBuilderM2.CreatePersianText(hudBar, "MistakesText", "اشتباهات: ۰", 34, true, new Color(0.96f, 0.62f, 0.56f, 1f), TextAlignmentOptions.Left,
                0.04f, 0.48f, 0.46f, 0.94f);
            TMP_Text instTxt = SceneBuilderM2.CreatePersianText(hudBar, "InstructionText", "به ۴ فلش روشن‌شده دقت کن...", 26, false, new Color(0.84f, 0.90f, 0.95f, 1f), TextAlignmentOptions.Center,
                0.04f, 0.05f, 0.96f, 0.44f);

            // Centered Square Board Container (960x960 inside 1080x1920)
            var boardObj = new GameObject("BeamBoardContainer", typeof(RectTransform));
            boardObj.transform.SetParent(safeRoot, false);
            var boardRect = boardObj.GetComponent<RectTransform>();
            boardRect.anchorMin = new Vector2(0.5f, 0.46f);
            boardRect.anchorMax = new Vector2(0.5f, 0.46f);
            boardRect.sizeDelta = new Vector2(960f, 960f);
            boardRect.anchoredPosition = Vector2.zero;

            // Grid layout math: 6 cells of 116px + 10px spacing = 746px square; arrows sit outside each edge!
            const float cellSize = 116f;
            const float gap = 10f;
            float gridSpan = 6 * cellSize + 5 * gap; // 746px
            float startLeft = -gridSpan * 0.5f + cellSize * 0.5f;
            float startTop = gridSpan * 0.5f - cellSize * 0.5f;
            float arrowOffset = gridSpan * 0.5f + 56f;

            Button[] buttons = new Button[36];
            Image[] cellImgs = new Image[36];

            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 6; c++)
                {
                    int flat = r * 6 + c;
                    float x = startLeft + c * (cellSize + gap);
                    float y = startTop - r * (cellSize + gap);

                    var cellRect = SceneBuilderM2.CreatePanel(boardRect, $"Cell_{r}_{c}", new Color(0.16f, 0.22f, 0.30f, 1f), rounded);
                    cellRect.anchorMin = new Vector2(0.5f, 0.5f);
                    cellRect.anchorMax = new Vector2(0.5f, 0.5f);
                    cellRect.sizeDelta = new Vector2(cellSize, cellSize);
                    cellRect.anchoredPosition = new Vector2(x, y);

                    var btn = cellRect.gameObject.AddComponent<Button>();
                    var img = cellRect.GetComponent<Image>();
                    btn.targetGraphic = img;

                    buttons[flat] = btn;
                    cellImgs[flat] = img;
                }
            }

            Image[] topArrows = new Image[6];
            Image[] bottomArrows = new Image[6];
            Image[] leftArrows = new Image[6];
            Image[] rightArrows = new Image[6];

            for (int i = 0; i < 6; i++)
            {
                float colX = startLeft + i * (cellSize + gap);
                float rowY = startTop - i * (cellSize + gap);

                // Top arrows point DOWN (180 deg)
                topArrows[i] = CreateArrow(boardRect, $"ArrowTop_{i}", arrowUp, new Vector2(colX, arrowOffset), 180f);
                // Bottom arrows point UP (0 deg)
                bottomArrows[i] = CreateArrow(boardRect, $"ArrowBottom_{i}", arrowUp, new Vector2(colX, -arrowOffset), 0f);
                // Left arrows point RIGHT (-90 deg)
                leftArrows[i] = CreateArrow(boardRect, $"ArrowLeft_{i}", arrowUp, new Vector2(-arrowOffset, rowY), -90f);
                // Right arrows point LEFT (90 deg)
                rightArrows[i] = CreateArrow(boardRect, $"ArrowRight_{i}", arrowUp, new Vector2(arrowOffset, rowY), 90f);
            }

            // Legend footnote at bottom
            SceneBuilderM2.CreatePersianText(safeRoot, "LegendText", "۰-۱ اشتباه: حداکثری | ۲-۳ اشتباه: متوسط | ۴+ اشتباه: ضعیف", 24, false, new Color(0.70f, 0.78f, 0.86f, 0.85f), TextAlignmentOptions.Center,
                0.05f, 0.04f, 0.95f, 0.10f);

            // Result overlay
            var resOverlay = SceneBuilderM2.CreatePanel(safeRoot, "ResultOverlay", new Color(0.06f, 0.09f, 0.14f, 0.78f), null);
            SceneBuilderM2.StretchFull(resOverlay);
            var resCard = SceneBuilderM2.CreatePanel(resOverlay, "ResultCard", Color.white, rounded);
            SceneBuilderM2.SetAnchors(resCard, 0.07f, 0.32f, 0.93f, 0.68f);

            TMP_Text resTitle = SceneBuilderM2.CreatePersianText(resCard, "ResultTitle", "پایان پرتودرمانی ۲", 46, true, new Color(0.16f, 0.21f, 0.27f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.70f, 0.94f, 0.92f);
            TMP_Text resDetail = SceneBuilderM2.CreatePersianText(resCard, "ResultDetail", "", 34, false, new Color(0.28f, 0.34f, 0.42f, 1f), TextAlignmentOptions.Center,
                0.06f, 0.32f, 0.94f, 0.68f);
            Button resBtn = SceneBuilderM2.CreateButton(resCard, "ResultContinueBtn", "بازگشت به وضعیت بیمار", new Color(0.18f, 0.54f, 0.64f, 1f), Color.white, 38, rounded,
                0.12f, 0.08f, 0.88f, 0.26f);
            resOverlay.gameObject.SetActive(false);

            MinigameTutorialOverlay tutOverlay = SceneBuilderM2.CreateTutorialOverlay(safeRoot, rounded);

            var mgrObj = new GameObject("BeamGridManager");
            var mgr = mgrObj.AddComponent<BeamGridManager>();
            mgr.WireReferences(
                buttons, cellImgs,
                topArrows, bottomArrows, leftArrows, rightArrows,
                stageTxt, misTxt, instTxt,
                tutOverlay,
                resOverlay.gameObject, resTitle, resDetail, resBtn);

            string scenePath = $"{ScenesDir}/{SceneNames.MG5_BeamGrid}.unity";
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            SceneBuilderM3.AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
        }

        private static Image CreateArrow(Transform parent, string name, Sprite sprite, Vector2 pos, float rotZ)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            var rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(72f, 72f);
            rt.anchoredPosition = pos;
            rt.localRotation = Quaternion.Euler(0f, 0f, rotZ);

            var img = obj.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = new Color(0.28f, 0.34f, 0.42f, 0.65f);
            return img;
        }
    }
}
