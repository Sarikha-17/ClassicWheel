using System;
using UnityEngine;

namespace SlotGame
{
    
    [Serializable]
    public class SymbolDefinition
    {
        [SerializeField] private string symbolId;
        [SerializeField] private Sprite symbolSprite;
        [SerializeField] private int payoutMultiplier = 5;
        [SerializeField] private bool isBonusSymbol;

        public string SymbolId => symbolId;
        public Sprite SymbolSprite => symbolSprite;
        public int PayoutMultiplier => payoutMultiplier;
        public bool IsBonusSymbol => isBonusSymbol;
    }
}