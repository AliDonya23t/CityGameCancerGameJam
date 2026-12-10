using UnityEngine;

namespace CancerGame.Core
{
    [CreateAssetMenu(fileName = "CancerProfile", menuName = "CancerGame/Cancer Profile")]
    public class CancerProfileSO : ScriptableObject
    {
        public CancerType cancerType;
        public string displayTitle;
        [TextArea(2, 3)] public string shortCardSummary;
        [TextArea(3, 6)] public string briefInfo;
        public Color accentColor = new Color(0.24f, 0.56f, 0.78f, 1f);

        [Header("Protocol Sequences")]
        public MinigameId[] initialSequence;
        public MinigameId[] highSeverityRepeatPool; // Used when diseaseLevel >= 7
        public MinigameId[] lowSeverityRepeatPool;  // Used when 2 <= diseaseLevel <= 6

        [Header("Character Dialogues (4 Levels: 0 Normal .. 3 Bald)")]
        [TextArea(2, 4)] public string[] dialogueBySideEffectLevel = new string[4];

        [Header("End-of-Cycle Monitoring Texts")]
        [TextArea(2, 4)] public string endCycleDialogue = "شدت بیماری بالاخره پایین اومد و به تعادل رسید. مسیر آسونی نبود، عوارضش هم واقعی بود، ولی نشون دادیم که میشه با امید ادامه داد.";
        [TextArea(2, 4)] public string endCycleNote = "درمان با رسیدن به کنترل بیماری وارد مرحله‌ی پایش و مراقبت می‌شود؛ بسیاری از عوارض پس از پایان دوره‌ها به تدریج برطرف می‌شوند.";

        public string GetDialogueForLevel(int spriteLevel)
        {
            if (dialogueBySideEffectLevel == null || dialogueBySideEffectLevel.Length == 0)
                return string.Empty;
            int idx = Mathf.Clamp(spriteLevel, 0, dialogueBySideEffectLevel.Length - 1);
            return dialogueBySideEffectLevel[idx];
        }
    }
}
