using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    [RequireComponent(typeof(Image), typeof(Button))]
    public class LeverSpritePull : MonoBehaviour
    {
        [SerializeField] private Sprite uprightSprite;
        [SerializeField] private Sprite pulledSprite;
        [SerializeField] private float holdDuration = 0.25f;

        private Image _leverImage;
        private Button _button;
        private bool _isPulling;

        private void Awake()
        {
            _leverImage = GetComponent<Image>();
            _button = GetComponent<Button>();

            if (uprightSprite != null && _leverImage.sprite == null)
            {
                _leverImage.sprite = uprightSprite;
            }
        }

        public void SetInteractable(bool interactable)
        {
            if (_button != null)
            {
                _button.interactable = interactable;
            }
        }

        public void TriggerLeverPull()
        {
            if (!_isPulling && gameObject.activeInHierarchy)
            {
                StartCoroutine(PullRoutine());
            }
        }

        private IEnumerator PullRoutine()
        {
            _isPulling = true;
            if (pulledSprite != null)
            {
                _leverImage.sprite = pulledSprite;
            }

            yield return new WaitForSeconds(holdDuration);

            if (uprightSprite != null)
            {
                _leverImage.sprite = uprightSprite;
            }
            _isPulling = false;
        }
    }
}