using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    public class ReelController : MonoBehaviour
    {
        [Header("Reel Strip Setup")]
        [SerializeField] private List<Image> symbolSlots = new List<Image>();
        [SerializeField] private float symbolSpacing = 160f;
        [SerializeField] private float spinSpeed = 1400f;

        [Header("Animation Feel")]
        [SerializeField] private AnimationCurve decelerationCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private readonly List<int> _slotSymbolIndices = new List<int>();
        private SymbolDefinition[] _availableSymbols;
        private readonly System.Random _rng = new System.Random();

        public bool IsSpinning { get; private set; }
        public int CurrentCenterSymbolIndex { get; private set; }

        /// <summary>
        /// Initializes the reel with available symbols and populates initial sprites.
        /// </summary>
        public void Initialize(SymbolDefinition[] symbols, int startingSymbolIndex = 0)
        {
            _availableSymbols = symbols;
            _slotSymbolIndices.Clear();

            for (int i = 0; i < symbolSlots.Count; i++)
            {
                int idx = (startingSymbolIndex + i) % _availableSymbols.Length;
                _slotSymbolIndices.Add(idx);
                ApplySprite(symbolSlots[i], idx);

                // Stack symbols vertically from top to bottom around center (index 0 is center).
                float yPos = -(i - symbolSlots.Count / 2) * symbolSpacing;
                symbolSlots[i].rectTransform.anchoredPosition = new Vector2(0f, yPos);
            }

            CurrentCenterSymbolIndex = startingSymbolIndex;
        }

        /// <summary>
        /// Spins the reel for a set duration and lands cleanly on targetSymbolIndex.
        /// </summary>
        public IEnumerator SpinToSymbol(int targetSymbolIndex, float spinDuration)
        {
            if (symbolSlots.Count == 0 || _availableSymbols == null || _availableSymbols.Length == 0)
            {
                yield break;
            }

            IsSpinning = true;
            float elapsed = 0f;
            float wrapThreshold = (symbolSlots.Count / 2f + 0.5f) * symbolSpacing;
            float totalStripHeight = symbolSlots.Count * symbolSpacing;

            bool targetAssigned = false;

            while (elapsed < spinDuration)
            {
                elapsed += Time.deltaTime;
                float normalizedTime = Mathf.Clamp01(elapsed / spinDuration);
                float speedMultiplier = decelerationCurve.Evaluate(normalizedTime);
                float deltaY = spinSpeed * speedMultiplier * Time.deltaTime;

                // In the final 20% of the spin, steer the upcoming center slot toward the RNG target.
                if (!targetAssigned && normalizedTime >= 0.8f)
                {
                    AssignTargetToApproachingSlot(targetSymbolIndex);
                    targetAssigned = true;
                }

                MoveAndWrapSlots(deltaY, wrapThreshold, totalStripHeight, !targetAssigned);
                yield return null;
            }

            SnapToCenter(targetSymbolIndex);
            CurrentCenterSymbolIndex = targetSymbolIndex;
            IsSpinning = false;
        }

        private void MoveAndWrapSlots(float deltaY, float wrapThreshold, float totalStripHeight, bool randomizeWrapped)
        {
            for (int i = 0; i < symbolSlots.Count; i++)
            {
                RectTransform rt = symbolSlots[i].rectTransform;
                Vector2 pos = rt.anchoredPosition;
                pos.y -= deltaY;

                // Wrap symbol from bottom back to top of the strip.
                if (pos.y < -wrapThreshold)
                {
                    pos.y += totalStripHeight;

                    if (randomizeWrapped)
                    {
                        int randomIdx = _rng.Next(0, _availableSymbols.Length);
                        _slotSymbolIndices[i] = randomIdx;
                        ApplySprite(symbolSlots[i], randomIdx);
                    }
                }

                rt.anchoredPosition = pos;
            }
        }

        private void AssignTargetToApproachingSlot(int targetSymbolIndex)
        {
            // Pick the slot closest to just above y = 0 so it settles smoothly into the center window.
            Image bestSlot = null;
            int bestSlotIndex = -1;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < symbolSlots.Count; i++)
            {
                float y = symbolSlots[i].rectTransform.anchoredPosition.y;
                if (y >= -symbolSpacing * 0.5f && y < bestDistance)
                {
                    bestDistance = y;
                    bestSlot = symbolSlots[i];
                    bestSlotIndex = i;
                }
            }

            if (bestSlot != null && bestSlotIndex >= 0)
            {
                _slotSymbolIndices[bestSlotIndex] = targetSymbolIndex;
                ApplySprite(bestSlot, targetSymbolIndex);
            }
        }

        private void SnapToCenter(int targetSymbolIndex)
        {
            // Align the closest slot to y = 0 and space neighbors cleanly around it.
            int centerSlotIndex = 0;
            float closestToZero = float.MaxValue;

            for (int i = 0; i < symbolSlots.Count; i++)
            {
                float dist = Mathf.Abs(symbolSlots[i].rectTransform.anchoredPosition.y);
                if (dist < closestToZero)
                {
                    closestToZero = dist;
                    centerSlotIndex = i;
                }
            }

            _slotSymbolIndices[centerSlotIndex] = targetSymbolIndex;
            ApplySprite(symbolSlots[centerSlotIndex], targetSymbolIndex);

            for (int i = 0; i < symbolSlots.Count; i++)
            {
                int offsetFromCenter = i - centerSlotIndex;
                symbolSlots[i].rectTransform.anchoredPosition = new Vector2(0f, -offsetFromCenter * symbolSpacing);
            }
        }

        private void ApplySprite(Image targetImage, int symbolIndex)
        {
            if (targetImage != null && _availableSymbols != null && symbolIndex >= 0 && symbolIndex < _availableSymbols.Length)
            {
                targetImage.sprite = _availableSymbols[symbolIndex].SymbolSprite;
            }
        }
    }
}