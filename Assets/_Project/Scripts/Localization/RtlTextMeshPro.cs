using TMPro;
using UnityEngine;

namespace CancerGame.Localization
{
    /// <summary>
    /// Helper component and static API to assign properly shaped Persian RTL text to TextMeshPro.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class RtlTextMeshPro : MonoBehaviour
    {
        [TextArea(2, 5)]
        [SerializeField] private string rawPersianText;
        [SerializeField] private bool convertDigitsToPersian = true;

        private TMP_Text _tmp;

        private void Awake()
        {
            _tmp = GetComponent<TMP_Text>();
            if (!string.IsNullOrEmpty(rawPersianText))
            {
                Apply(rawPersianText);
            }
        }

        public void Apply(string text)
        {
            rawPersianText = text;
            if (_tmp == null) _tmp = GetComponent<TMP_Text>();
            SetPersianText(_tmp, text, convertDigitsToPersian);
        }

        public static void SetPersianText(TMP_Text tmp, string logicalPersianText, bool convertDigitsToPersian = true)
        {
            if (tmp == null) return;
            tmp.isRightToLeftText = true;
            tmp.text = PersianTextShaper.ShapeForTmpRtl(logicalPersianText, convertDigitsToPersian);
        }
    }
}
