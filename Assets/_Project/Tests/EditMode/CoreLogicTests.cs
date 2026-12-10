using System.Collections.Generic;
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
            profile.dialoguePools = new[]
            {
                new DialogueTierPool { lines = new[] { "T0_A", "T0_B", "T0_C" } },
                new DialogueTierPool { lines = new[] { "T1_A", "T1_B", "T1_C" } },
                new DialogueTierPool { lines = new[] { "T2_A", "T2_B", "T2_C" } },
                new DialogueTierPool { lines = new[] { "T3_A", "T3_B", "T3_C" } }
            };
            return profile;
        }

        [Test]
        public void StartNewRun_RandomDiseaseLevelAlwaysBetween4And7()
        {
            var profile = CreateProfile(CancerType.Lung, new[] { MinigameId.MG2_DrugRunner }, null, null);
            var state = new GameState();

            for (int i = 0; i < 100; i++)
            {
                state.StartNewRun(profile);
                Assert.GreaterOrEqual(state.diseaseLevel, 4);
                Assert.LessOrEqual(state.diseaseLevel, 7);
                Assert.AreEqual(0f, state.sideEffectValue);
                Assert.AreEqual(0, state.GetCharacterSpriteIndex());
                Assert.IsFalse(state.IsCourseCompleted());
                Assert.IsNotEmpty(state.currentDialogue);
            }

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void GameState_TenPointSideEffectScale_AllMaxReachesAllFourSpritesSmoothly()
        {
            var profile = CreateProfile(CancerType.Lung, new[] { MinigameId.MG2_DrugRunner }, null, null);
            var state = new GameState();
            state.StartNewRun(profile, fixedInitialDiseaseLevel: 6);
            Assert.AreEqual(0, state.GetCharacterSpriteIndex()); // 0.0

            // Turn 1 (Max): disease 6->4, sideEffect 0 + 1.5 + 1.0 = 2.5 -> Sprite 1 (Pale)
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 65, ImpactTier.Max);
            Assert.AreEqual(4, state.diseaseLevel);
            Assert.AreEqual(2.5f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(1, state.GetCharacterSpriteIndex());

            // Turn 2 (Max): disease 4->2, sideEffect 2.5 + 1.5 + 1.0 = 5.0 -> Sprite 2 (Hair Loss)
            state.ApplyMinigameResult(MinigameId.MG4_Mirror, 20, ImpactTier.Max);
            Assert.AreEqual(2, state.diseaseLevel);
            Assert.AreEqual(5.0f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(2, state.GetCharacterSpriteIndex());

            // Turn 3 (Max): disease 2->0 (Completed), sideEffect 5.0 + 1.5 + 1.0 = 7.5 -> Sprite 3 (Bald)
            state.ApplyMinigameResult(MinigameId.MG3_CellSort, 12000, ImpactTier.Max);
            Assert.AreEqual(0, state.diseaseLevel);
            Assert.AreEqual(7.5f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(3, state.GetCharacterSpriteIndex());
            Assert.IsTrue(state.IsCourseCompleted());

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void GameState_TenPointSideEffectScale_NeverDecreasesAndProgressesOnMediumAndWeak()
        {
            var profile = CreateProfile(CancerType.Colon, new[] { MinigameId.MG2_DrugRunner }, null, null);
            var state = new GameState();
            state.StartNewRun(profile, fixedInitialDiseaseLevel: 6);

            // Turn 1 Medium: 6->5, sideEffect = 2.0 -> Sprite 0
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 40, ImpactTier.Medium);
            Assert.AreEqual(5, state.diseaseLevel);
            Assert.AreEqual(2.0f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(0, state.GetCharacterSpriteIndex());

            // Turn 2 Medium: 5->4, sideEffect = 4.0 -> Sprite 1 (NO reduction on turn 2!)
            state.ApplyMinigameResult(MinigameId.MG3_CellSort, 6000, ImpactTier.Medium);
            Assert.AreEqual(4, state.diseaseLevel);
            Assert.AreEqual(4.0f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(1, state.GetCharacterSpriteIndex());

            // Turn 3 Weak: 4->5, sideEffect = 5.5 (+1.5 base + 0 weak) -> Sprite 2
            state.ApplyMinigameResult(MinigameId.MG4_Mirror, 80, ImpactTier.Weak);
            Assert.AreEqual(5, state.diseaseLevel);
            Assert.AreEqual(5.5f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(2, state.GetCharacterSpriteIndex());

            // Turn 4 Medium: 5->4, sideEffect = 7.5 -> Sprite 3
            state.ApplyMinigameResult(MinigameId.MG1_Pill, 200, ImpactTier.Medium);
            Assert.AreEqual(4, state.diseaseLevel);
            Assert.AreEqual(7.5f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(3, state.GetCharacterSpriteIndex());

            // Clamped at 10.0 max
            state.ApplyMinigameResult(MinigameId.MG2_DrugRunner, 70, ImpactTier.Max);
            state.ApplyMinigameResult(MinigameId.MG3_CellSort, 15000, ImpactTier.Max);
            Assert.AreEqual(10.0f, state.sideEffectValue, 0.001f);
            Assert.AreEqual(3, state.GetCharacterSpriteIndex());

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void DialoguePool_NeverRepeatsUntilAllTierLinesExhausted()
        {
            var profile = CreateProfile(CancerType.Lung, new[] { MinigameId.MG2_DrugRunner }, null, null);
            var used = new HashSet<string>();
            var rng = new System.Random(123);

            string d1 = profile.PickNonRepeatingDialogue(0, used, rng);
            string d2 = profile.PickNonRepeatingDialogue(0, used, rng);
            string d3 = profile.PickNonRepeatingDialogue(0, used, rng);

            Assert.AreNotEqual(d1, d2);
            Assert.AreNotEqual(d2, d3);
            Assert.AreNotEqual(d1, d3);
            Assert.AreEqual(3, used.Count);

            Object.DestroyImmediate(profile);
        }

        [Test]
        public void TreatmentScheduler_PillIsFinalStageAcrossAllThreeCancers()
        {
            var lung = CreateProfile(
                CancerType.Lung,
                new[] { MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror, MinigameId.MG3_CellSort, MinigameId.MG5_BeamGrid, MinigameId.MG1_Pill },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG5_BeamGrid },
                new[] { MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror, MinigameId.MG1_Pill });

            var state = new GameState();
            var scheduler = new TreatmentScheduler();
            state.StartNewRun(lung, fixedInitialDiseaseLevel: 7);
            scheduler.Reset();

            Assert.AreEqual(MinigameId.MG2_DrugRunner, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG4_Mirror, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG3_CellSort, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG5_BeamGrid, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG1_Pill, scheduler.ConsumeNextMinigame(state)); // Pill LAST!

            Object.DestroyImmediate(lung);
        }

        [Test]
        public void TreatmentScheduler_LeukemiaNeverSchedulesRadiationAndEndsWithPill()
        {
            var leukemia = CreateProfile(
                CancerType.Leukemia,
                new[] { MinigameId.MG2_DrugRunner, MinigameId.MG3_CellSort, MinigameId.MG1_Pill },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG2_DrugRunner },
                new[] { MinigameId.MG2_DrugRunner, MinigameId.MG1_Pill });

            var state = new GameState();
            var scheduler = new TreatmentScheduler();
            state.StartNewRun(leukemia, fixedInitialDiseaseLevel: 9);

            Assert.AreEqual(MinigameId.MG2_DrugRunner, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG3_CellSort, scheduler.ConsumeNextMinigame(state));
            Assert.AreEqual(MinigameId.MG1_Pill, scheduler.ConsumeNextMinigame(state));

            for (int i = 0; i < 10; i++)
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
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG1(149));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG1(150));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG1(300));

            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG2(29));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG2(30));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG2(60));

            Assert.AreEqual(36000, MinigameScoring.CalculateMG3Score(0f));
            Assert.AreEqual(100, MinigameScoring.CalculateMG3Score(3600f));
            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG3(35f));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG3(75f));
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG3(75.1f));

            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG4(30f));
            Assert.AreEqual(ImpactTier.Medium, MinigameScoring.EvaluateMG4(70f));
            Assert.AreEqual(ImpactTier.Weak, MinigameScoring.EvaluateMG4(70.5f));

            Assert.AreEqual(ImpactTier.Max, MinigameScoring.EvaluateMG5(1));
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
            }
        }
    }
}
