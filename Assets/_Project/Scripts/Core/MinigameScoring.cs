using UnityEngine;

namespace CancerGame.Core
{
    /// <summary>
    /// Centralized pure scoring and impact-tier threshold evaluators matching GDD Section 4.
    /// </summary>
    public static class MinigameScoring
    {
        // MG1: Pill River Raid (10 pts per cancer cell)
        public const int MG1_MediumThreshold = 150;
        public const int MG1_MaxThreshold = 300;

        // MG2: 3-Lane Endless Runner (obstacles passed)
        public const int MG2_MediumThreshold = 30;
        public const int MG2_MaxThreshold = 60;

        // MG3: 30-Cell Sorting (time-based curve: 0s -> 36000, 3600s -> 100)
        public const float MG3_TimeDecayK = 0.09972222f;
        public const float MG3_MaxTimeSeconds = 35f;
        public const float MG3_MediumTimeSeconds = 75f;

        // MG4: 5-Row Mirror Puzzle (time-based)
        public const float MG4_MaxTimeSeconds = 30f;
        public const float MG4_MediumTimeSeconds = 70f;

        // MG5: 6x6 4-Arrow Memory (mistake-based)
        public const int MG5_MaxMistakesLimit = 1;
        public const int MG5_MediumMistakesLimit = 3;

        public static ImpactTier EvaluateMG1(int score)
        {
            if (score >= MG1_MaxThreshold) return ImpactTier.Max;
            if (score >= MG1_MediumThreshold) return ImpactTier.Medium;
            return ImpactTier.Weak;
        }

        public static ImpactTier EvaluateMG2(int obstaclesPassed)
        {
            if (obstaclesPassed >= MG2_MaxThreshold) return ImpactTier.Max;
            if (obstaclesPassed >= MG2_MediumThreshold) return ImpactTier.Medium;
            return ImpactTier.Weak;
        }

        public static int CalculateMG3Score(float elapsedSeconds)
        {
            float t = Mathf.Max(0f, elapsedSeconds);
            int score = Mathf.RoundToInt(36000f / (1f + MG3_TimeDecayK * t));
            return Mathf.Max(100, score);
        }

        public static ImpactTier EvaluateMG3(float elapsedSeconds)
        {
            if (elapsedSeconds <= MG3_MaxTimeSeconds) return ImpactTier.Max;
            if (elapsedSeconds <= MG3_MediumTimeSeconds) return ImpactTier.Medium;
            return ImpactTier.Weak;
        }

        public static int CalculateMG4Score(float elapsedSeconds)
        {
            float t = Mathf.Max(0f, elapsedSeconds);
            return Mathf.Max(100, Mathf.RoundToInt(10000f / (1f + 0.08f * t)));
        }

        public static ImpactTier EvaluateMG4(float elapsedSeconds)
        {
            if (elapsedSeconds <= MG4_MaxTimeSeconds) return ImpactTier.Max;
            if (elapsedSeconds <= MG4_MediumTimeSeconds) return ImpactTier.Medium;
            return ImpactTier.Weak;
        }

        public static int CalculateMG5Score(int mistakes)
        {
            int m = Mathf.Max(0, mistakes);
            return Mathf.Max(100, 2000 - m * 400);
        }

        public static ImpactTier EvaluateMG5(int mistakes)
        {
            if (mistakes <= MG5_MaxMistakesLimit) return ImpactTier.Max;
            if (mistakes <= MG5_MediumMistakesLimit) return ImpactTier.Medium;
            return ImpactTier.Weak;
        }

        public static string GetTierPersianLabel(ImpactTier tier)
        {
            switch (tier)
            {
                case ImpactTier.Max: return "تأثیر حداکثری";
                case ImpactTier.Medium: return "تأثیر متوسط";
                default: return "تأثیر ضعیف";
            }
        }
    }
}
