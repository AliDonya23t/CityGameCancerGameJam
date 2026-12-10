using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CancerGame.Core
{
    /// <summary>
    /// Persistent singleton coordinating cancer profiles, game state, protocol scheduling,
    /// character sprites (4 static levels), and scene transitions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configured Data Assets")]
        public CancerProfileSO[] cancerProfiles;
        public TreatmentBriefSO[] treatmentBriefs;

        [Header("Shared 4-Level Character Sprites (0 Normal .. 3 Bald)")]
        public Sprite[] characterSprites = new Sprite[4];

        public GameState State { get; } = new GameState();
        public TreatmentScheduler Scheduler { get; } = new TreatmentScheduler();

        public event Action<string> OnSceneLoadRequested;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public CancerProfileSO GetProfile(CancerType type)
        {
            if (cancerProfiles == null) return null;
            for (int i = 0; i < cancerProfiles.Length; i++)
            {
                if (cancerProfiles[i] != null && cancerProfiles[i].cancerType == type)
                    return cancerProfiles[i];
            }
            return null;
        }

        public TreatmentBriefSO GetBrief(MinigameId id)
        {
            if (treatmentBriefs == null) return null;
            for (int i = 0; i < treatmentBriefs.Length; i++)
            {
                if (treatmentBriefs[i] != null && treatmentBriefs[i].minigameId == id)
                    return treatmentBriefs[i];
            }
            return null;
        }

        public Sprite GetCurrentCharacterSprite()
        {
            if (characterSprites == null || characterSprites.Length == 0)
                return null;
            int idx = Mathf.Clamp(State.GetCharacterSpriteIndex(), 0, characterSprites.Length - 1);
            return characterSprites[idx];
        }

        public void StartCancerRun(CancerType type)
        {
            CancerProfileSO profile = GetProfile(type);
            if (profile == null)
            {
                Debug.LogError($"[GameManager] Missing CancerProfileSO for {type}");
                return;
            }

            State.StartNewRun(profile);
            Scheduler.Reset();
            LoadScene(SceneNames.OutsideHub);
        }

        public MinigameId PeekNextScheduledMinigame()
        {
            return Scheduler.PeekNextMinigame(State);
        }

        public bool LaunchNextMinigame()
        {
            if (State.IsCourseCompleted())
                return false;

            MinigameId nextId = Scheduler.ConsumeNextMinigame(State);
            string sceneName = SceneNames.GetMinigameScene(nextId);

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"[GameManager] Scene '{sceneName}' is not in Build Settings yet.");
                return false;
            }

            LoadScene(sceneName);
            return true;
        }

        public void SimulateMinigameResultInHub(ImpactTier tier, int mockScore = 150)
        {
            MinigameId nextId = Scheduler.ConsumeNextMinigame(State);
            State.ApplyMinigameResult(nextId, mockScore, tier);
        }

        public void CompleteMinigame(MinigameId id, int rawScore, ImpactTier tier)
        {
            State.ApplyMinigameResult(id, rawScore, tier);
            LoadScene(SceneNames.OutsideHub);
        }

        public void ReturnToMainMenu()
        {
            LoadScene(SceneNames.BootAndMenu);
        }

        public void LoadScene(string sceneName)
        {
            if (OnSceneLoadRequested != null)
            {
                OnSceneLoadRequested.Invoke(sceneName);
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }
    }
}
