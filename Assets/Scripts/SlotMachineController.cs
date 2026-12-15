using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>
    /// Manages game state, bet tiers, RNG outcomes, win evaluation, payouts, and retro UI updates.
    /// </summary>
    public class SlotMachineController : MonoBehaviour
    {
        [Header("Reels & Symbols")]
        [SerializeField] private List<ReelController> reels = new List<ReelController>();
        [SerializeField] private SymbolDefinition[] symbols;

        [Header("Economy & Timing")]
        [SerializeField] private int startingCredits = 500;
        [SerializeField] private int betAmount = 10;
        [SerializeField] private float baseSpinDuration = 1.2f;
        [SerializeField] private float staggerDelayPerReel = 0.35f;

        [Header("Bonus Feature (Consecutive Win Streak Multiplier)")]
        [SerializeField] private bool enableStreakBonus = true;
        [SerializeField] private int maxStreakMultiplier = 4;

        [Header("Retro UI Groups & Popout")]
        [SerializeField] private RetroLayeredText creditsRetroGroup;
        [SerializeField] private RetroLayeredText betRetroGroup;
        [SerializeField] private RetroLayeredText statusRetroGroup;
        [SerializeField] private RetroPopoutBanner resultPopout;

        [Header("UI References (Optional Fallbacks)")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button bet10Button;
        [SerializeField] private Button bet50Button;
        [SerializeField] private Button bet100Button;
        [SerializeField] private Button resetCreditsButton;
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private TMP_Text statusText;

        private readonly System.Random _rng = new System.Random();
        private int _currentCredits;
        private int _winStreak;
        private bool _isRoundInProgress;

        private void Awake()
        {
            _currentCredits = startingCredits;

            if (spinButton != null) spinButton.onClick.AddListener(OnSpinClicked);
            if (bet10Button != null) bet10Button.onClick.AddListener(() => SpinWithBet(10));
            if (bet50Button != null) bet50Button.onClick.AddListener(() => SpinWithBet(50));
            if (bet100Button != null) bet100Button.onClick.AddListener(() => SpinWithBet(100));
            if (resetCreditsButton != null) resetCreditsButton.onClick.AddListener(ResetCredits);
        }

        private void Start()
        {
            if (symbols == null || symbols.Length == 0)
            {
                Debug.LogError("No symbols configured on SlotMachineController.");
                SetControlsInteractable(false);
                return;
            }

            for (int i = 0; i < reels.Count; i++)
            {
                int initialIdx = _rng.Next(0, symbols.Length);
                reels[i].Initialize(symbols, initialIdx);
            }

            UpdateUI("[ PULL LEVER TO SPIN ]");
            RefreshButtonStates();
        }

        public void SpinWithBet(int chosenBet)
        {
            if (_isRoundInProgress) return;
            betAmount = chosenBet;
            OnSpinClicked();
        }

        public void OnSpinClicked()
        {
            if (_isRoundInProgress) return;

            if (_currentCredits < betAmount)
            {
                UpdateUI($"OUT OF CREDITS FOR {betAmount}G!");
                return;
            }

            StartCoroutine(SpinRoundRoutine());
        }

        public void ResetCredits()
        {
            if (_isRoundInProgress) return;
            _currentCredits = startingCredits;
            _winStreak = 0;
            UpdateUI("CREDITS RESTORED!");
            RefreshButtonStates();
        }

        private IEnumerator SpinRoundRoutine()
        {
            _isRoundInProgress = true;
            SetControlsInteractable(false);

            _currentCredits -= betAmount;
            UpdateUI($"SPINNING.... (-{betAmount}G)");

            int[] targetIndices = new int[reels.Count];
            List<Coroutine> runningReels = new List<Coroutine>();

            for (int i = 0; i < reels.Count; i++)
            {
                targetIndices[i] = _rng.Next(0, symbols.Length);
                float duration = baseSpinDuration + (i * staggerDelayPerReel);
                runningReels.Add(StartCoroutine(reels[i].SpinToSymbol(targetIndices[i], duration)));
            }

            foreach (Coroutine reelRoutine in runningReels)
            {
                yield return reelRoutine;
            }

            EvaluateOutcome(targetIndices);

            _isRoundInProgress = false;
            RefreshButtonStates();
        }

        private void EvaluateOutcome(int[] results)
        {
            if (results == null || results.Length == 0) return;

            int firstSymbolIndex = results[0];
            bool allMatch = true;

            for (int i = 1; i < results.Length; i++)
            {
                if (results[i] != firstSymbolIndex)
                {
                    allMatch = false;
                    break;
                }
            }

            if (allMatch)
            {
                _winStreak++;
                int streakBonus = enableStreakBonus ? Mathf.Min(_winStreak, maxStreakMultiplier) : 1;
                int baseMultiplier = symbols[firstSymbolIndex].PayoutMultiplier;
                int payout = betAmount * baseMultiplier * streakBonus;

                _currentCredits += payout;

                string bonusNote = enableStreakBonus && streakBonus > 1
                    ? $" {streakBonus}X!"
                    : string.Empty;

                string winMessage = $"JACKPOT +{payout}G{bonusNote}";
                UpdateUI(winMessage);

                if (resultPopout != null)
                {
                    resultPopout.ShowResultPopout(winMessage, isWin: true);
                }
            }
            else
            {
                _winStreak = 0;
                string loseMessage = "NO MATCH - TRY AGAIN!";
                UpdateUI(loseMessage);

                if (resultPopout != null)
                {
                    resultPopout.ShowResultPopout(loseMessage, isWin: false);
                }
            }
        }

        private void UpdateUI(string message)
        {
            string creditsLabel = $"CREDITS: {_currentCredits}";
            string betLabel = $"BET: {betAmount}G";

            if (creditsRetroGroup != null)
            {
                creditsRetroGroup.SetText(creditsLabel);
            }
            else if (creditsText != null)
            {
                creditsText.text = creditsLabel;
            }

            if (betRetroGroup != null)
            {
                betRetroGroup.SetText(betLabel);
            }
            else if (betText != null)
            {
                betText.text = betLabel;
            }

            if (statusRetroGroup != null)
            {
                statusRetroGroup.SetText(message);
            }
            else if (statusText != null)
            {
                statusText.text = message;
            }
        }

        private void RefreshButtonStates()
        {
            if (spinButton != null) spinButton.interactable = _currentCredits >= betAmount;
            if (bet10Button != null) bet10Button.interactable = _currentCredits >= 10;
            if (bet50Button != null) bet50Button.interactable = _currentCredits >= 50;
            if (bet100Button != null) bet100Button.interactable = _currentCredits >= 100;
            if (resetCreditsButton != null) resetCreditsButton.interactable = true;
        }

        private void SetControlsInteractable(bool interactable)
        {
            if (spinButton != null) spinButton.interactable = interactable;
            if (bet10Button != null) bet10Button.interactable = interactable;
            if (bet50Button != null) bet50Button.interactable = interactable;
            if (bet100Button != null) bet100Button.interactable = interactable;
            if (resetCreditsButton != null) resetCreditsButton.interactable = interactable;
        }
    }
}