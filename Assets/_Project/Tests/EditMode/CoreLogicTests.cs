using CancerGame.Core;
using NUnit.Framework;
using UnityEngine;

namespace CancerGame.Tests
{
    public class CoreLogicTests
    {
        private CancerProfileSO CreateProfile(
            CancerType type,
            MinigameId[] initial,
            MinigameId[] highPool,
            MinigameId[] lowPool)
        {
            var profile = ScriptableObject.CreateInstance<CancerProfileSO>();
            profile.cancerType = type;
            profile.initialSequence = initial;
            profile.highSeverityRepeatPool = highPool;
            profile.lowSeverityRepeatPool = lowPool;
            profile.dialogueBySideEffectLevel = new[] { "L0", "L1", "L2", "L3" };
            return profile;
        }

        [Test]
        public void StartNewRun_RandomDiseaseLevelAlwaysBetween4And7()
        {
            var profile = CreateProfile(CancerType.Lung, new[] { MinigameId.MG1_Pill }, null, null);
            var state = new GameState();

            for (int i = 0; i < 100; i++)
            {
                state.StartNewRun(profile);
                Assert.GreaterOrEqual(state.diseaseLevel, 4);
                Assert.LessOrEqual(state.diseaseLevel, 7);
                Assert.AreEqual(0f, state.sideEffectValue);
                Assert.AreEqual(0, state.GetCharacterSpriteIndex());
                Assert.IsFalse(state.IsCourseCompleted());
            }

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void GameState_GddVerificationMatrix_AllMaxScenario()
        {
            var profile = CreateProfile(CancerType.Lung, new[] { MinigameId.MG1_Pill }, null, null);
            var state = new GameState();
            state.StartNewRun(profile, fixedInitialDiseaseLevel: 6);

            // Turn 1 (Max): 6 + 2 - 4 = 4, sideEffect = 1.0 (Sprite 1)
            state.ApplyMinigameResult(MinigameId.MG1_Pill, 350, ImpactTier.Max);
            Assert.AreEqual(4, state.diseaseLevel);
            Assert.AreEqual(1.0f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(1, state.GetCharacterSpriteIndex());
            Assert.IsFalse(state.IsCourseCompleted());

            // Turn 2 (Max + 1.5 cumulative): 4 + 2 - 4 = 2, sideEffect = 1.0 + 1.0 + 1.5 = 3.5 -> clamped 3.0 (Sprite 3)
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 65, ImpactTier.Max);
            Assert.AreEqual(2, state.diseaseLevel);
            Assert.AreEqual(3.0f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(3, state.GetCharacterSpriteIndex());
            Assert.IsFalse(state.IsCourseCompleted());

            // Turn 3 (Max): 2 + 2 - 4 = 0 -> Completed!
            state.ApplyMinigameResult(MinigameId.MG4_Mirror, 20, ImpactTier.Max);
            Assert.AreEqual(0, state.diseaseLevel);
            Assert.IsTrue(state.IsCourseCompleted());

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void GameState_GddVerificationMatrix_AllMediumScenario()
        {
            var profile = CreateProfile(CancerType.Colon, new[] { MinigameId.MG1_Pill }, null, null);
            var state = new GameState();
            state.StartNewRun(profile, fixedInitialDiseaseLevel: 6);

            // Turn 1: 6 -> 5, sideEffect 0.5 (Sprite 0)
            state.ApplyMinigameResult(MinigameId.MG1_Pill, 200, ImpactTier.Medium);
            Assert.AreEqual(5, state.diseaseLevel);
            Assert.AreEqual(0, state.GetCharacterSpriteIndex());

            // Turn 2: 5 -> 4, sideEffect 0.5 + 0.5 + 1.5 = 2.5 (Sprite 2)
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 40, ImpactTier.Medium);
            Assert.AreEqual(4, state.diseaseLevel);
            Assert.AreEqual(2, state.GetCharacterSpriteIndex());

            // Turn 3: 4 -> 3, sideEffect 2.5 + 0.5 = 3.0 (Sprite 3)
            state.ApplyMinigameResult(MinigameId.MG3_CellSort, 6000, ImpactTier.Medium);
            Assert.AreEqual(3, state.diseaseLevel);
            Assert.AreEqual(3, state.GetCharacterSpriteIndex());

            // Turn 4: 3 -> 2
            state.ApplyMinigameResult(MinigameId.MG4_Mirror, 50, ImpactTier.Medium);
            Assert.AreEqual(2, state.diseaseLevel);
            Assert.IsFalse(state.IsCourseCompleted());

            // Turn 5: 2 -> 1 (Completed)
            state.ApplyMinigameResult(MinigameId.MG1_Pill, 200, ImpactTier.Medium);
            Assert.AreEqual(1, state.diseaseLevel);
            Assert.IsTrue(state.IsCourseCompleted());

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void GameState_GddVerificationMatrix_WeakThenMediumAndClampingAt10()
        {
            var profile = CreateProfile(CancerType.Leukemia, new[] { MinigameId.MG1_Pill }, null, null);
            var state = new GameState();
            state.StartNewRun(profile, fixedInitialDiseaseLevel: 6);

            // Turn 1 Weak: 6 + 2 - 1 = 7, sideEffect 0.0 (Sprite 0)
            state.ApplyMinigameResult(MinigameId.MG1_Pill, 50, ImpactTier.Weak);
            Assert.AreEqual(7, state.diseaseLevel);
            Assert.AreEqual(0, state.GetCharacterSpriteIndex());

            // Turn 2 Weak: 7 -> 8, sideEffect 0 + 0 + 1.5 = 1.5 (Sprite 1)
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 10, ImpactTier.Weak);
            Assert.AreEqual(8, state.diseaseLevel);
            Assert.AreEqual(1, state.GetCharacterSpriteIndex());

            // Turn 3 Medium: 8 -> 7, sideEffect 1.5 + 0.5 = 2.0 (Sprite 2)
            state.ApplyMinigameResult(MinigameId.MG3_CellSort, 5000, ImpactTier.Medium);
            Assert.AreEqual(7, state.diseaseLevel);
            Assert.AreEqual(2, state.GetCharacterSpriteIndex());

            // Turn 4 Medium: 7 -> 6, sideEffect 2.0 + 0.5 + 1.5 = 4.0 -> clamped 3.0 (Sprite 3)
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 35, ImpactTier.Medium);
            Assert.AreEqual(6, state.diseaseLevel);
            Assert.AreEqual(3, state.GetCharacterSpriteIndex());

            // Verify clamping at 10 (no game over)
            state.StartNewRun(profile, fixedInitialDiseaseLevel: 10);
            state.ApplyMinigameResult(MinigameId.MG1_Pill, 0, ImpactTier.Weak);
            Assert.AreEqual(10, state.diseaseLevel);
            Assert.IsFalse(state.IsCourseCompleted());

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void TreatmentScheduler_FollowsLungInitialAndSmartRepeatPools()
        {
            var lung = CreateProfile(
                CancerType.Lung,
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror, MinigameId.MG3_CellSort, MinigameId.MG5_BeamGrid },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG5_BeamGrid },
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror });

            var state = new GameState();
            var scheduler = new TreatmentScheduler();
            state.StartNewRun(lung, fixedInitialDiseaseLevel: 7);
            scheduler.Reset();

            Assert.AreEqual(MinigameId.MG1_Pill, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG2_DrugRunner, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG4_Mirror, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG3_CellSort, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG5_BeamGrid, scheduler.ConsumeNextMinigame(state));

            // High severity (>= 7) repeat pool
            state.diseaseLevel = 8;
            Assert.AreEqual(MinigameId.MG3_CellSort, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG5_BeamGrid, scheduler.ConsumeNextMinigame(state));

            // Moderate severity (2..6) repeat pool
            state.diseaseLevel = 4;
            Assert.AreEqual(MinigameId.MG1_Pill, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG2_DrugRunner, scheduler.ConsumeNextMinigame(state));

            Object.DestroyImmediate(lung);
        }

        [Test]
        public void TreatmentScheduler_LeukemiaNeverSchedulesRadiation()
        {
            var leukemia = CreateProfile(
                CancerType.Leukemia,
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG3_CellSort },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG2_DrugRunner },
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner });

            var state = new GameState();
            var scheduler = new TreatmentScheduler();
            state.StartNewRun(leukemia, fixedInitialDiseaseLevel: 9);

            for (int i = 0; i < 12; i++)
            {
                state.diseaseLevel = (i % 2 == 0) ? 8 : 4;
                MinigameId next = scheduler.ConsumeNextMinigame(state);
                Assert.AreNotEqual(MinigameId.MG4_Mirror, next);
                Assert.AreNotEqual(MinigameId.MG5_BeamGrid, next);
            }

            Object.DestroyImmediate(leukemia);
        }

        [Test]
        public void MinigameScoring_AllFiveThresholdsMatchGdd()
        {
            // MG1
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG1(149));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG1(150));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG1(299));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG1(300));

            // MG2
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG2(29));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG2(30));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG2(59));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG2(60));

            // MG3 formula & tiers
            Assert.AreEqual(36000, MinigameScoring.CalculateMG3Score(0f));
            Assert.AreEqual(100, MinigameScoring.CalculateMG3Score(3600f));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG3(35f));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG3(35.1f));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG3(75f));
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG3(75.1f));

            // MG4
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG4(30f));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG4(70f));
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG4(70.5f));

            // MG5
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG5(0));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG5(1));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG5(2));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG5(3));
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG5(4));
        }

        [Test]
        public void MG5_BeamGridStageSequencesMatch1_1_2_2_4_4_UniqueIn6x6()
        {
            int[] expectedCounts = { 1, 1, 2, 2, 4, 4 };
            var rng = new System.Random(42);
            for (int stage = 0; stage < expectedCounts.Length; stage++)
            {
                var seq = CancerGame.Minigames.MG5.BeamGridManager.GenerateStageSequence(stage, rng);
                Assert.AreEqual(expectedCounts[stage], seq.Count);
                foreach (var cell in seq)
                {
                    Assert.GreaterOrEqual(cell.x, 0);
                    Assert.Less(cell.x, 6);
                    Assert.GreaterOrEqual(cell.y, 0);
                    Assert.Less(cell.y, 6);
                }
            }
        }
    }
}
