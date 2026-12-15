using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>
    /// Animates the final status message with a pop-out scale effect and retro banner colors.
    /// </summary>
    public class RetroPopoutBanner : MonoBehaviour
    {
        [SerializeField] private RetroLayeredText targetLayeredText;
        [SerializeField] private TMP_Text fallbackText;
        [SerializeField] private Image bannerBackground;
        [SerializeField] private float popScale = 1.18f;
        [SerializeField] private float popDuration = 0.22f;

        [Header("Retro Colors")]
        [SerializeField] private Color winTextColor = new Color(1f, 0.85f, 0.25f, 1f);
        [SerializeField] private Color lossTextColor = new Color(0.96f, 0.94f, 0.88f, 1f);
        [SerializeField] private Color winBannerColor = new Color(0.24f, 0.08f, 0.36f, 0.95f);
        [SerializeField] private Color lossBannerColor = new Color(0.11f, 0.11f, 0.18f, 0.90f);

        private Coroutine _popRoutine;
        private Vector3 _baseScale;

        private void Awake()
        {
            if (targetLayeredText == null)
            {
                targetLayeredText = GetComponentInChildren<RetroLayeredText>();
            }

            if (fallbackText == null)
            {
                fallbackText = targetLayeredText != null ? targetLayeredText.MainText : GetComponentInChildren<TMP_Text>();
            }

            if (bannerBackground == null)
            {
                bannerBackground = GetComponent<Image>();
            }

            _baseScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;
        }

        public void ShowResultPopout(string message, bool isWin)
        {
            if (targetLayeredText != null)
            {
                targetLayeredText.SetText(message);
                targetLayeredText.SetColor(isWin ? winTextColor : lossTextColor);
            }
            else if (fallbackText != null)
            {
                fallbackText.text = message;
                fallbackText.color = isWin ? winTextColor : lossTextColor;
            }

            if (bannerBackground != null)
            {
                bannerBackground.color = isWin ? winBannerColor : lossBannerColor;
            }

            if (_popRoutine != null)
            {
                StopCoroutine(_popRoutine);
            }

            if (gameObject.activeInHierarchy)
            {
                _popRoutine = StartCoroutine(PopRoutine());
            }
        }

        private IEnumerator PopRoutine()
        {
            Vector3 oversized = _baseScale * popScale;
            float half = popDuration * 0.5f;
            float t = 0f;

            while (t < half)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / half);
                transform.localScale = Vector3.Lerp(_baseScale, oversized, p);
                yield return null;
            }

            t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / half);
                transform.localScale = Vector3.Lerp(oversized, _baseScale, p);
                yield return null;
            }

            transform.localScale = _baseScale;
            _popRoutine = null;
        }
    }
}