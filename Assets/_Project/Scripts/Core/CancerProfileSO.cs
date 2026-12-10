using System;
using System.Collections.Generic;
using UnityEngine;

namespace CancerGame.Core
{
    [Serializable]
    public class DialogueTierPool
    {
        [TextArea(2, 4)]
        public string[] lines;
    }

    [CreateAssetMenu(fileName = "CancerProfile", menuName = "CancerGame/Cancer Profile")]
    public class CancerProfileSO : ScriptableObject
    {
        public CancerType cancerType;
        public string displayTitle;
        [TextArea(2, 3)] public string shortCardSummary;
        [TextArea(3, 6)] public string briefInfo;
        public Color accentColor = new Color(0.24f, 0.56f, 0.78f, 1f);

        [Header("Protocol Sequences (Pill is Final / Maintenance Stage)")]
        public MinigameId[] initialSequence;
        public MinigameId[] highSeverityRepeatPool; // Used when diseaseLevel >= 7
        public MinigameId[] lowSeverityRepeatPool;  // Used when 2 <= diseaseLevel <= 6

        [Header("Rich Non-Repeating Dialogues (4 Levels x Multiple Unique Lines)")]
        public DialogueTierPool[] dialoguePools = new DialogueTierPool[4];

        [Header("Legacy Fallback Single Dialogues")]
        [TextArea(2, 4)] public string[] dialogueBySideEffectLevel = new string[4];

        [Header("End-of-Cycle Monitoring Texts")]
        [TextArea(2, 4)] public string endCycleDialogue = "شدت بیماری بالاخره پایین اومد و به تعادل رسید. مسیر آسونی نبود، عوارضش هم واقعی بود، اما با روحیه‌ی بالا و امید از پسش برآمدیم.";
        [TextArea(2, 4)] public string endCycleNote = "بخش بزرگی از بهبودی از درون و با آرامش ذهنی ادامه پیدا می‌کند؛ درمان وارد مرحله‌ی پایش می‌شود و بسیاری از عوارض به تدریج برطرف می‌شوند.";

        public string PickNonRepeatingDialogue(int spriteLevel, HashSet<string> usedDialogues, System.Random rng = null)
        {
            int level = Mathf.Clamp(spriteLevel, 0, 3);
            var candidates = new List<string>();

            // 1. Prefer unused lines from the exact current side-effect tier
            CollectUnusedFromTier(level, usedDialogues, candidates);

            // 2. If all lines in exact tier were seen, borrow unused lines from nearest tiers
            if (candidates.Count == 0)
            {
                for (int offset = 1; offset <= 3 && candidates.Count == 0; offset++)
                {
                    if (level - offset >= 0) CollectUnusedFromTier(level - offset, usedDialogues, candidates);
                    if (level + offset <= 3) CollectUnusedFromTier(level + offset, usedDialogues, candidates);
                }
            }

            // 3. If literally all lines of this cancer were exhausted, reset pool for this cancer and re-collect
            if (candidates.Count == 0)
            {
                usedDialogues?.Clear();
                CollectUnusedFromTier(level, usedDialogues, candidates);
            }

            if (candidates.Count > 0)
            {
                int pick = rng != null ? rng.Next(0, candidates.Count) : UnityEngine.Random.Range(0, candidates.Count);
                string chosen = candidates[pick];
                usedDialogues?.Add(chosen);
                return chosen;
            }

            // Fallback to legacy single array if pools are empty
            if (dialogueBySideEffectLevel != null && dialogueBySideEffectLevel.Length > 0)
            {
                int idx = Mathf.Clamp(level, 0, dialogueBySideEffectLevel.Length - 1);
                return dialogueBySideEffectLevel[idx];
            }

            return string.Empty;
        }

        private void CollectUnusedFromTier(int tierIndex, HashSet<string> used, List<string> output)
        {
            if (dialoguePools == null || tierIndex < 0 || tierIndex >= dialoguePools.Length)
                return;

            var pool = dialoguePools[tierIndex];
            if (pool == null || pool.lines == null) return;

            for (int i = 0; i < pool.lines.Length; i++)
            {
                string line = pool.lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (used != null && used.Contains(line)) continue;
                output.Add(line);
            }
        }
    }
}
