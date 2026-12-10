using System;
using System.Collections.Generic;
using UnityEngine;

namespace CancerGame.Core
{
    [Serializable]
    public class GameState
    {
        public const int MinStartDiseaseLevel = 4;
        public const int MaxStartDiseaseLevel = 7;
        public const int MinDiseaseLevel = 0;
        public const int MaxDiseaseLevel = 10;
        public const int NaturalProgressionPerTurn = 2;

        // 0..10 Side-Effect Scale (no periodic reduction; shows up gradually over treatment turns)
        // 0.00..2.49 -> Normal (Sprite 0)
        // 2.50..4.99 -> Pale (Sprite 1)
        // 5.00..7.49 -> Hair Loss (Sprite 2)
        // 7.50..10.0 -> Complete Baldness (Sprite 3)
        public const float MaxSideEffectValue = 10.0f;
        public const float BaseTimeSideEffectPerTurn = 1.5f;

        public CancerProfileSO activeCancer;
        public int diseaseLevel;
        public float sideEffectValue;
        public int turnCount;
        public int protocolIndex;
        public string currentDialogue;

        public bool hasLastResult;
        public MinigameId lastMinigame;
        public ImpactTier lastImpactTier;
        public int lastScore;
        public int lastDiseaseDelta;

        private readonly HashSet<string> _shownDialogues = new HashSet<string>();

        public void StartNewRun(CancerProfileSO profile, int? fixedInitialDiseaseLevel = null)
        {
            activeCancer = profile;
            diseaseLevel = fixedInitialDiseaseLevel.HasValue
                ? Mathf.Clamp(fixedInitialDiseaseLevel.Value, MinDiseaseLevel, MaxDiseaseLevel)
                : UnityEngine.Random.Range(MinStartDiseaseLevel, MaxStartDiseaseLevel + 1);
            sideEffectValue = 0f;
            turnCount = 0;
            protocolIndex = 0;
            hasLastResult = false;
            lastScore = 0;
            lastDiseaseDelta = 0;
            _shownDialogues.Clear();

            currentDialogue = activeCancer != null
                ? activeCancer.PickNonRepeatingDialogue(GetCharacterSpriteIndex(), _shownDialogues)
                : string.Empty;
        }

        public void ApplyMinigameResult(MinigameId minigameId, int rawScore, ImpactTier tier)
        {
            turnCount++;

            int previousDisease = diseaseLevel;
            int treatmentDrop = GetTreatmentDrop(tier);
            diseaseLevel = Mathf.Clamp(diseaseLevel + NaturalProgressionPerTurn - treatmentDrop, MinDiseaseLevel, MaxDiseaseLevel);

            // Gradual accumulation over treatment turns (+1.5 base) + minigame impact (+1.0 / +0.5 / +0.0); never decreases
            float immediateEffect = GetImmediateSideEffect(tier);
            sideEffectValue = Mathf.Clamp(sideEffectValue + BaseTimeSideEffectPerTurn + immediateEffect, 0f, MaxSideEffectValue);

            hasLastResult = true;
            lastMinigame = minigameId;
            lastImpactTier = tier;
            lastScore = rawScore;
            lastDiseaseDelta = diseaseLevel - previousDisease;

            if (activeCancer != null)
            {
                currentDialogue = IsCourseCompleted()
                    ? activeCancer.endCycleDialogue
                    : activeCancer.PickNonRepeatingDialogue(GetCharacterSpriteIndex(), _shownDialogues);
            }
        }

        public static int GetTreatmentDrop(ImpactTier tier)
        {
            switch (tier)
            {
                case ImpactTier.Weak: return 1;
                case ImpactTier.Medium: return 3;
                case ImpactTier.Max: return 4;
                default: return 1;
            }
        }

        public static float GetImmediateSideEffect(ImpactTier tier)
        {
            switch (tier)
            {
                case ImpactTier.Weak: return 0.0f;
                case ImpactTier.Medium: return 0.5f;
                case ImpactTier.Max: return 1.0f;
                default: return 0.0f;
            }
        }

        /// <summary>
        /// Maps 0..10 side-effect score to the 4 character sprites:
        /// [0.00..2.49] -> 0 (Normal), [2.50..4.99] -> 1 (Pale),
        /// [5.00..7.49] -> 2 (Hair Loss), [7.50..10.0] -> 3 (Bald).
        /// </summary>
        public int GetCharacterSpriteIndex()
        {
            float clamped = Mathf.Clamp(sideEffectValue, 0f, MaxSideEffectValue);
            if (clamped < 2.5f) return 0;
            if (clamped < 5.0f) return 1;
            if (clamped < 7.5f) return 2;
            return 3;
        }

        public bool IsCourseCompleted()
        {
            return diseaseLevel <= 1;
        }
    }
}
