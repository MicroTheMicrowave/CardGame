using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;

namespace CardGame.Resources
{
    public abstract class CardGameBase : INotifyPropertyChanged
    {
        // Universal state
        public IDeck Deck { get; protected set; }
        public IList<IPlayer> Players { get; } = new List<IPlayer>();
        public GamePhase Phase { get; protected set; } // Setup, Playing, Ended

        // UI binding helpers
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Abstract contract all games must implement
        public abstract void StartNewGame();
        public abstract bool CanPerformAction(GameAction action);
        public abstract void PerformAction(GameAction action);
        public abstract bool IsGameWon(); // or IsGameEnded for non-solitaire

        // Optional: Hook for UI to request layout
        public abstract IGameLayout GetLayoutDefinition();
    }
}
