using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CardGame.Resources
{
    /// <summary>
    /// Abstract contract for any card in any game variant.
    /// Enables UI binding, testing, and game-agnostic logic.
    /// </summary>
    public interface ICard : INotifyPropertyChanged
    {
        // Core identity
        int Value { get; set; }           // 1-13 (Ace=1, Jack=11, etc.)
        CardSuit Suit { get; set; }       // Hearts, Diamonds, Clubs, Spades
        
        // Visual state
        bool IsFaceDown { get; set; }     // Back/front display
        bool IsRed { get; }               // Computed: Hearts/Diamonds
        bool IsBlack { get; }             // Computed: Clubs/Spades
        string DisplayValue { get; }      // "A", "J", "Q", "K", or number

        // Gameplay behaviors (optional but useful)
        bool CanBeDragged { get; }        // Game-specific: e.g., face-down cards can't drag
        void Flip();                      // Toggle face up/down

        // Metadata for layout/rendering
        string UniqueId { get; }          // For tracking cards across moves (e.g., "H7_3")
    }
    enum CardSuit : byte
    {
        Hearts = 0b00,
        Diamonds = 0b01,
        Clubs = 0b10,
        Spades = 0b11,
        none = 0xff // uninitialized, invalid, don't care
    }
}
