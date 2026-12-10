using UnityEngine;

namespace CancerGame.Core
{
    [CreateAssetMenu(fileName = "TreatmentBrief", menuName = "CancerGame/Treatment Brief")]
    public class TreatmentBriefSO : ScriptableObject
    {
        public MinigameId minigameId;
        public string treatmentTitle;
        [TextArea(2, 5)] public string briefDescription;
        [TextArea(1, 3)] public string controlHint;
        public Color accentColor = new Color(0.22f, 0.62f, 0.56f, 1f);
    }
}
