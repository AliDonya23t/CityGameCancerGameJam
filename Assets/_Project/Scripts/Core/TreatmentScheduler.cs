using System;

namespace CancerGame.Core
{
    /// <summary>
    /// Deterministic protocol scheduler per cancer type.
    /// Executes initialSequence first, then smart-repeats based on current DiseaseLevel (>= 7 vs 2..6).
    /// </summary>
    [Serializable]
    public class TreatmentScheduler
    {
        private int _highSeverityCursor;
        private int _lowSeverityCursor;

        public void Reset()
        {
            _highSeverityCursor = 0;
            _lowSeverityCursor = 0;
        }

        public MinigameId PeekNextMinigame(GameState state)
        {
            if (state == null || state.activeCancer == null)
                return MinigameId.MG1_Pill;

            CancerProfileSO profile = state.activeCancer;
            if (profile.initialSequence != null && state.protocolIndex < profile.initialSequence.Length)
            {
                return profile.initialSequence[state.protocolIndex];
            }

            if (state.diseaseLevel >= 7 && profile.highSeverityRepeatPool != null && profile.highSeverityRepeatPool.Length > 0)
            {
                return profile.highSeverityRepeatPool[_highSeverityCursor % profile.highSeverityRepeatPool.Length];
            }

            if (profile.lowSeverityRepeatPool != null && profile.lowSeverityRepeatPool.Length > 0)
            {
                return profile.lowSeverityRepeatPool[_lowSeverityCursor % profile.lowSeverityRepeatPool.Length];
            }

            return MinigameId.MG1_Pill;
        }

        public MinigameId ConsumeNextMinigame(GameState state)
        {
            MinigameId chosen = PeekNextMinigame(state);
            if (state == null || state.activeCancer == null)
                return chosen;

            CancerProfileSO profile = state.activeCancer;
            if (profile.initialSequence != null && state.protocolIndex < profile.initialSequence.Length)
            {
                state.protocolIndex++;
            }
            else if (state.diseaseLevel >= 7 && profile.highSeverityRepeatPool != null && profile.highSeverityRepeatPool.Length > 0)
            {
                _highSeverityCursor++;
            }
            else if (profile.lowSeverityRepeatPool != null && profile.lowSeverityRepeatPool.Length > 0)
            {
                _lowSeverityCursor++;
            }

            return chosen;
        }
    }
}
