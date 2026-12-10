using System;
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
        public const float CumulativeSideEffectEveryTwoTurns = 1.5f;
        public const float MaxSideEffectValue = 3.0f;

        public CancerProfileSO activeCancer;
        public int diseaseLevel;
        public float sideEffectValue;
        public int turnCount;
        public int protocolIndex;

        public bool hasLastResult;
        public MinigameId lastMinigame;
        public ImpactTier lastImpactTier;
        public int lastScore;
        public int lastDiseaseDelta;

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
        }

        public void ApplyMinigameResult(MinigameId minigameId, int rawScore, ImpactTier tier)
        {
            turnCount++;

            int previousDisease = diseaseLevel;
            int treatmentDrop = GetTreatmentDrop(tier);
            diseaseLevel = Mathf.Clamp(diseaseLevel + NaturalProgressionPerTurn - treatmentDrop, MinDiseaseLevel, MaxDiseaseLevel);

            float immediateEffect = GetImmediateSideEffect(tier);
            float cumulativeEffect = (turnCount % 2 == 0) ? CumulativeSideEffectEveryTwoTurns : 0f;
            sideEffectValue = Mathf.Clamp(sideEffectValue + immediateEffect + cumulativeEffect, 0f, MaxSideEffectValue);

            hasLastResult = true;
            lastMinigame = minigameId;
            lastImpactTier = tier;
            lastScore = rawScore;
            lastDiseaseDelta = diseaseLevel - previousDisease;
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

        public int GetCharacterSpriteIndex()
        {
            return Mathf.Clamp(Mathf.FloorToInt(sideEffectValue), 0, 3);
        }

        public bool IsCourseCompleted()
        {
            return diseaseLevel <= 1;
        }
    }
}
