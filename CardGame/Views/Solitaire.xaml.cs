using CardGame.Resources;
using CardGame.Windows;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for Solitaire.xaml
    /// </summary>
    public partial class Solitaire : UserControl, CardGame.IResettable
    {
        public readonly List<Card> _stockCards = new();
        public readonly List<Card> _wasteCards = new();
        public readonly List<Card>[] _tableauPiles = new List<Card>[7];
        private readonly List<Canvas> TableauCardList;

        public Solitaire()
        {
            InitializeComponent();
            TableauCardList = new List<Canvas>
            {
                TableauCards0, TableauCards1, TableauCards2, TableauCards3, TableauCards4, TableauCards5, TableauCards6
            };
            InitializePiles();
        }

        private void InitializePiles()
        {
            List<Card> Deck = new List<Card>(52);
            for(int suit = 0; suit < 4; suit++)
            {
                for (int rank = 1; rank <= 13; rank++)
                {
                    Deck.Add(new Card(rank, (CardSuit)suit, true));
                }
            }
            // shuffle
            Deck = Deck.Shuffle().ToList();
            // deal to tableau
            for (int i = 0; i < 7; i++)
            {
                _tableauPiles[i] = new List<Card>();
                for (int j = 0; j <= i; j++)
                {
                    var card = Deck.Last();
                    Deck.Remove(card);
                    if (j == i) { card.isFaceDown = false; }
                    AddCardToTableau(i, card);
                }
            }
            // add remaining cards to stock
            foreach (var card in Deck)
            {
                card.isFaceDown = true;
                _stockCards.Add(card);
            }
        }

        private void DrawCardFromStock(object sender, MouseButtonEventArgs e)
        {
            // if everything is empty, do nothing
            if (_stockCards.Count + _wasteCards.Count == 0) return;

            // if not empty, draw top card
            if (_stockCards.Count > 0)
            {
                var card = _stockCards[^1];
                _stockCards.RemoveAt(_stockCards.Count - 1);
                card.isFaceDown = false;
                _wasteCards.Add(card);
                // if empty after drawing, draw text instead of card
                StockPile.Child = _stockCards.Count > 0 ? new Card { DataContext = _stockCards.Last() } : new TextBlock
                {
                    Text = "🂠",
                    FontSize = 40,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Brushes.White
                };
            }
            // if empty, reset stock from waste
            else
            {
                _stockCards.AddRange(_wasteCards);
                _stockCards.Reverse();
                _wasteCards.Clear();
                // flip all cards face down
                foreach (var card in _stockCards)
                {
                    card.isFaceDown = true;
                }
                // render card to represent stock pile
                StockPile.Child = new Card { DataContext = _stockCards.Last() };
            }

            // Update UI
            UpdateWastePile();
        }
        
        private void UpdateWastePile()
        {
            WasteCards.Children.Clear();
            if (_wasteCards.Count > 0)
            {
                WasteCards.Children.Add(_wasteCards[^1]);
            }
        }

        private void AddCardToTableau(int pileIndex, Card cardModel)
        {
            // offset by 20px
            int cardIndex = _tableauPiles[pileIndex].Count;
            Canvas.SetTop(cardModel, cardIndex * 20);

            Canvas pileContainer = (Canvas)FindName($"TableauCards{pileIndex}");
            pileContainer?.Children.Add(cardModel);

            _tableauPiles[pileIndex].Add(cardModel);
        }
        public void HandleCardDrop(List<Card> dragStack, Canvas targetPile)
        {
            if (dragStack.Count == 0) return;

            Card bottomCardModel = dragStack[0];
            int sourcePile = FindSourcePile(bottomCardModel);
            // default to "it don't go anywhere"
            int targetPileIndex = -1;
            // check tableu
            for (int i = 0; i < 7; i++)
            {
                if (targetPile == (Canvas)FindName($"TableauCards{i}"))
                {
                    targetPileIndex = i;
                    break;
                }
            }
            // check waste
            if (targetPile == (Canvas)FindName("WasteCards"))
            {
                targetPileIndex = 7;
            }
            // check foundation
            for (int i = 0; i < 4; i++)
            {
                if (targetPile == (Canvas)FindName($"FoundationCards{i}"))
                {
                    targetPileIndex = 8 + i;
                    break;
                }
            }

            // invalid drop target
            if (targetPileIndex == -1) { SnapBackToSource(dragStack, sourcePile); return; }
            // validate move
            else if (!IsValidMove(dragStack, sourcePile, targetPileIndex))
            {
                SnapBackToSource(dragStack, sourcePile);
                return;
            }

            // move the thing
            MoveCardStack(dragStack, sourcePile, targetPileIndex);
            // rerender
            if (targetPileIndex < 7)
            {
                foreach (Card card in _tableauPiles[targetPileIndex])
                { 
                    card.UpdateVisuals();
                    Canvas.SetTop(card, _tableauPiles[targetPileIndex].IndexOf(card) * 20);
                }
            }
            if (sourcePile < 7)
            {
                foreach (Card card in _tableauPiles[sourcePile])
                {
                    card.UpdateVisuals();
                    Canvas.SetTop(card, _tableauPiles[sourcePile].IndexOf(card) * 20);
                }
            }
            // check foundations
            int filledFoundations = 0;
            for (int i = 0; i < 4; i++)
            {
                Canvas? FoundationPile = (Canvas)FindName($"FoundationCards{i}");
                if (FoundationPile != null)
                {
                    if (FoundationPile.Children.Count == 13) { filledFoundations++; }
                }
            }
            if (filledFoundations == 4)
            {
                var result = MessageBox.Show("Congratulations, you win!\nRestart game?", "Victory!", MessageBoxButton.RetryCancel);
                // add score saving later
                switch (result)
                {
                    case MessageBoxResult.Retry:
                        (System.Windows.Application.Current.MainWindow as MainWindow)?.NavView("Solitaire");
                        break;
                    case MessageBoxResult.Cancel:
                        (System.Windows.Application.Current.MainWindow as MainWindow)?.NavView("Menu");
                        break;
                }
            }
        }

        private bool IsValidMove(List<Card> dragStack, int sourcePile, int targetPile)
        {
            Card bottomCard = dragStack[0];
            if (bottomCard == null) return false;

            // Can't move face-down cards
            if (bottomCard.isFaceDown) return false;

            // Empty tableau can only accept Kings
            if (targetPile < 7)
            {
                if (_tableauPiles[targetPile].Count == 0)
                {
                    return bottomCard.Value == 13; // King only
                }

                // Check top card of target pile
                Card targetTopCard = _tableauPiles[targetPile][^1];
                return IsValidTableauMove(bottomCard, targetTopCard);
            }

            // Foundation piles (single cards only, same suit, ascending)
            if (targetPile > 7)
            {
                if (dragStack.Count != 1) return false;
                Canvas? FoundationPile = null;
                switch(dragStack[0].Suit)
                {
                    case CardSuit.Hearts: FoundationPile = (Canvas)FindName("FoundationCards0"); break;
                    case CardSuit.Diamonds: FoundationPile = (Canvas)FindName("FoundationCards1"); break;
                    case CardSuit.Clubs: FoundationPile = (Canvas)FindName("FoundationCards2"); break;
                    case CardSuit.Spades: FoundationPile = (Canvas)FindName("FoundationCards3"); break;
                }
                if (FoundationPile != null)
                {
                    if (FoundationPile.Children.Count + 1 == dragStack[0].Value) { return true; }
                }
            }

            return false;
        }

        private bool IsValidTableauMove(Card movingCard, Card targetCard)
        {
            // Alternating colors, descending rank
            bool oppositeColors = movingCard.Color() != targetCard.Color();
            bool descendingRank = movingCard.Value == targetCard.Value - 1;
            return oppositeColors && descendingRank;
        }

        private void MoveCardStack(List<Card> dragStack, int sourcePile, int targetPile)
        {

            // Remove from source
            if (sourcePile < 7)
            {
                foreach (var card in dragStack)
                {
                    _tableauPiles[sourcePile].Remove(card);
                    TableauCardList[sourcePile].Children.Remove(card);
                }
            }
            else if (sourcePile == 7)
            {
                if (dragStack.Count > 1) { throw new InvalidOperationException("Can't move multiple cards from waste pile"); }
                _wasteCards.Remove(dragStack[0]);
                WasteCards.Children.Remove(dragStack[0]);
            }

            // Add to target
            if (targetPile < 7)
            {
                foreach (var card in dragStack)
                {
                    _tableauPiles[targetPile].Add(card);
                    TableauCardList[targetPile].Children.Add(card);
                }
            }
            else if (targetPile > 7)
            {
                Canvas? FoundationPile = null;
                switch (dragStack[0].Suit)
                {
                    case CardSuit.Hearts: FoundationPile = (Canvas)FindName("FoundationCards0"); break;
                    case CardSuit.Diamonds: FoundationPile = (Canvas)FindName("FoundationCards1"); break;
                    case CardSuit.Clubs: FoundationPile = (Canvas)FindName("FoundationCards2"); break;
                    case CardSuit.Spades: FoundationPile = (Canvas)FindName("FoundationCards3"); break;
                }
                if (FoundationPile != null)
                {
                    FoundationPile.Children.Add(dragStack[0]);
                    dragStack[0].UpdateVisuals();
                    Canvas.SetTop(dragStack[0], 0); // position at top of foundation
                    Canvas.SetZIndex(dragStack[0], FoundationPile.Children.Count); // ensure card is on top
                }
            }

            // Flip new top card of source pile
            if (sourcePile < 7) { _tableauPiles[sourcePile].LastOrDefault()?.isFaceDown = false; }
        }

        private void SnapBackToSource(List<Card> dragStack, int sourcePile)
        {
            if (sourcePile < 7)
            {
                foreach (Card card in _tableauPiles[sourcePile])
                {
                    // move to correct spot in pile
                    int cardIndex = _tableauPiles[sourcePile].IndexOf(card);
                    // position 0 on X and index*20px Y
                    Canvas.SetLeft(card, 0);
                    Canvas.SetTop(card, cardIndex * 20);
                    
                    card.UpdateVisuals();
                }
                return;
            }
            if (sourcePile == 7)
            {
                Card card = _wasteCards[^1];
                // position is (0,0), no offset
                Canvas.SetLeft(card, 0);
                Canvas.SetTop(card, 0);
                    
                card.UpdateVisuals();
                return;
            }    
        }
        private int FindSourcePile(Card cardModel)
        {
            if (_wasteCards.Contains(cardModel)) return 7;

            for (int i = 0; i < 7; i++)
                if (_tableauPiles[i].Contains(cardModel))
                    return i;

            return -1;
        }
        public UserControl Reset()
        {
            return new Solitaire();
        }
    }
}