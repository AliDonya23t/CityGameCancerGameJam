using CancerGame.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CancerGame.UI
{
    /// <summary>
    /// Renders the 10-level disease battery indicator (1 = Green .. 10 = Deep Red)
    /// with smooth color interpolation matching GDD Section 3.
    /// </summary>
    public class DiseaseBatteryView : MonoBehaviour
    {
        [SerializeField] private Image[] segmentBars = new Image[10];
        [SerializeField] private TMP_Text statusLabel;

        private static readonly Color EmptyBarColor = new Color(0.86f, 0.88f, 0.90f, 0.7f);
        private static readonly Color Level1Green = new Color(0.22f, 0.72f, 0.44f, 1f);
        private static readonly Color Level4YellowGreen = new Color(0.68f, 0.78f, 0.24f, 1f);
        private static readonly Color Level6Orange = new Color(0.92f, 0.58f, 0.18f, 1f);
        private static readonly Color Level10Red = new Color(0.84f, 0.22f, 0.24f, 1f);

        public void SetReferences(Image[] bars, TMP_Text label)
        {
            segmentBars = bars;
            statusLabel = label;
        }

        public void UpdateLevel(int diseaseLevel)
        {
            int clamped = Mathf.Clamp(diseaseLevel, 0, 10);
            Color activeColor = GetColorForLevel(clamped);

            if (segmentBars != null)
            {
                for (int i = 0; i < segmentBars.Length; i++)
                {
                    if (segmentBars[i] == null) continue;
                    bool lit = i < clamped;
                    segmentBars[i].color = lit ? activeColor : EmptyBarColor;
                }
            }

            if (statusLabel != null)
            {
                string moodText = clamped <= 1
                    ? "وضعیت کنترل‌شده و پایدار"
                    : (clamped <= 4 ? "شدت ملایم" : (clamped <= 7 ? "شدت متوسط" : "شدت بالا"));
                RtlTextMeshPro.SetPersianText(statusLabel, $"سطح بیماری: {clamped} از ۱۰ ({moodText})");
                statusLabel.color = clamped <= 1 ? Level1Green : new Color(0.22f, 0.27f, 0.34f, 1f);
            }
        }

        public static Color GetColorForLevel(int level)
        {
            if (level <= 1) return Level1Green;
            if (level <= 4) return Color.Lerp(Level1Green, Level4YellowGreen, (level - 1) / 3f);
            if (level <= 6) return Color.Lerp(Level4YellowGreen, Level6Orange, (level - 4) / 2f);
            return Color.Lerp(Level6Orange, Level10Red, (level - 6) / 4f);
        }
    }
}
