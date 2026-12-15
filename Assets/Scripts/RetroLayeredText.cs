using TMPro;
using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// Keeps a primary TextMeshPro label and stacked offset shadow layers in sync.
    /// </summary>
    public class RetroLayeredText : MonoBehaviour
    {
        [SerializeField] private TMP_Text mainText;
        [SerializeField] private TMP_Text[] shadowLayers;

        public TMP_Text MainText => mainText;

        private void Awake()
        {
            if (mainText == null)
            {
                mainText = GetComponentInChildren<TMP_Text>();
            }
        }

        public void SetText(string value)
        {
            if (mainText != null)
            {
                mainText.text = value;
            }

            if (shadowLayers == null) return;

            for (int i = 0; i < shadowLayers.Length; i++)
            {
                if (shadowLayers[i] != null)
                {
                    shadowLayers[i].text = value;
                }
            }
        }

        public void SetColor(Color mainColor)
        {
            if (mainText != null)
            {
                mainText.color = mainColor;
            }
        }
    }
}