using CardGame.Resources;
using CardGame.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Media;
using System.Runtime.CompilerServices;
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

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for Blackjack.xaml
    /// </summary>
    public partial class Blackjack : UserControl, CardGame.IResettable, INotifyPropertyChanged
    {
        List<Card> DrawPile;
        List<Card> DiscardPile;
        private int _rounds = 0;
        DateTime gameStart;
        private int _balance;
        private int _betValue;
        private TaskCompletionSource<int>? bet;
        public ObservableCollection<Card> PlayerHand { get; private set; }
        public ObservableCollection<Card> DealerHand { get; private set; }
        private MediaPlayer? sfx;
        private bool sfxReady = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public double MaxBet { get { return _balance; } }
        public string BalanceText { get { return "Balance: " + _balance.ToString(); } }
        public string BetText { get { return "Bet: " + _betValue.ToString(); }  }
        public string RoundText { get { return "Round: " + _rounds.ToString(); } }

        public int Balance
        {
            get { return _balance; }
            set
            {
                if (_balance != value)
                {
                    _balance = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BalanceText));
                    OnPropertyChanged(nameof(MaxBet));
                }
            }
        }

        public int BetValue
        {
            get { return _betValue; }
            set
            {
                if (_betValue != value)
                {
                    _betValue = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BetText));
                }
            }
        }

        public int Rounds
        {
            get { return _rounds; }
            set
            {
                if (_rounds != value)
                {
                    _rounds = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RoundText));
                }
            }
        }
        public Blackjack(bool silent = false)
        {
            _balance = 100;
            gameStart = DateTime.UtcNow;
            InitializeComponent();
            DataContext = this;
            InitializePiles();
            if (!silent) { InitializeAudio(); }
        }

        private void InitializeAudio()
        {
            if (sfx == null)
            {
                sfxReady = false;   // reset ready
                try
                {
                    sfx = new MediaPlayer();
                    sfx.Volume = Properties.Settings.Default.VolumeSFX;
                    sfx.MediaOpened += (s, e) => { sfxReady = true; };
                    sfx.MediaFailed += (s, e) =>
                    {
                        System.Console.Error.WriteLine($"Failed to load audio: {e.ErrorException?.Message}");
                        sfx = null;
                    };

                    // Use file:// URI with application base directory
                    string audioPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, 
                        "Assets", "SFX", "SFX_card_place.wav");

                    if (!System.IO.File.Exists(audioPath))
                    {
                        System.Console.Error.WriteLine($"Audio file not found at: {audioPath}");
                        sfx = null;
                        return;
                    }

                    sfx.Open(new Uri(audioPath, UriKind.Absolute));
                }
                catch (Exception ex)
                {
                    System.Console.Error.WriteLine($"Failed to initialize sound: {ex.Message}");
                    sfx = null;
                }
            }
        }
        ~Blackjack()
        {
            try
            {
                sfx?.Close();
            }
            catch { }
        }
        
        [MemberNotNull(nameof(DrawPile), nameof(DiscardPile), nameof(PlayerHand), nameof(DealerHand))]
        private void InitializePiles()
        {
            DrawPile = new List<Card>(52);
            DiscardPile = new List<Card>(52);
            PlayerHand = new ObservableCollection<Card>();
            DealerHand = new ObservableCollection<Card>();
            for (int suit = 0; suit < 4; suit++)
            {
                for (int rank = 1; rank <= 13; rank++)
                {
                    DrawPile.Add(new Card(rank, (CardSuit)suit, true));
                }
            }
            DrawPile = DrawPile.Shuffle().ToList();
            foreach (Card card in DrawPile)
            {
                DrawPileCanvas.Children.Add(card);
            }
            NewGame();
        }
        private async void NewGame()
        {
            BetValue = await HandleBet();
            Balance -= BetValue;
            Rounds++;
            for(int i = 0; i < 2; i++)
            {
                var playerCard = DrawCard();
                if (playerCard == null) { continue; }
                playerCard.isFaceDown = false;
                PlayerHand.Add(playerCard);
                PlayCardSFX();
                await Task.Delay(500);
                
                var dealerCard = DrawCard();
                if (dealerCard == null) { continue; }
                dealerCard.isFaceDown = i % 2 == 0;
                DealerHand.Add(dealerCard);
                PlayCardSFX();
                await Task.Delay(500);
            }
            PlayerScore.Text = Convert.ToString(GetHandValue(PlayerHand));
            DealerScore.Text = Convert.ToString(GetHandValue(DealerHand, false)) + " + ?";  // there will always be a hidden dealer card
            GameControls.Visibility = Visibility.Visible;
            PlayerScore.Visibility = Visibility.Visible;
            DealerScore.Visibility = Visibility.Visible;
        }
        private Task<int> HandleBet()
        {
            bet = new TaskCompletionSource<int>();
            BetControls.Visibility = Visibility.Visible;
            return bet.Task;
        }
        public void BetValueChanged(object sender, EventArgs e)
        {
            BetAmount.Text = string.Format("Bet: {0}", BetSlider.Value);
        }
        public void SetBet(object sender, RoutedEventArgs e)
        {
            bet?.TrySetResult((int)BetSlider.Value);
            BetControls.Visibility = Visibility.Hidden;
        }
        private void Hit(object sender, RoutedEventArgs e)
        {
            var card = DrawCard();
            if(card == null) { return; }
            card.isFaceDown = false;
            PlayerHand.Add(card);
            PlayCardSFX();

            PlayerScore.Text = Convert.ToString(GetHandValue(PlayerHand));

            if (GetHandValue(PlayerHand) > 21)
            {
                DiscardPile.AddRange(PlayerHand);
                PlayerHand.Clear();
                EndGame(GAME_END.PlayerBust);
            }
        }

        private async void Stand(object sender, RoutedEventArgs e)
        {
            // Reveal dealer's hidden card
            foreach (var card in DealerHand) card.isFaceDown = false;
            DealerScore.Text = Convert.ToString(GetHandValue(DealerHand));

            // Dealer AI: hit until 17+
            while (GetHandValue(DealerHand) < 17 && DrawPile.Count > 0)
            {
                var card = DrawCard();
                if(card == null) { return; }
                card.isFaceDown = false;
                DealerHand.Add(card);
                PlayCardSFX();
                DealerScore.Text = Convert.ToString(GetHandValue(DealerHand));
                if (GetHandValue(DealerHand) > 21) { EndGame(GAME_END.DealerBust); return; }
                await Task.Delay(500);
            }
            EndGame(DetermineWinner());
        }

        private GAME_END DetermineWinner()
        {
            int playerScore = GetHandValue(PlayerHand);
            int dealerScore = GetHandValue(DealerHand);
            // busts were handled beforehand
            // THE BIG ONE (apparently) (casinos suck ngl, have to implement this thing for no reason)
            if(IsNaturalBlackjack(PlayerHand) || IsNaturalBlackjack(DealerHand))
            {
                if(IsNaturalBlackjack(PlayerHand) && IsNaturalBlackjack(DealerHand)) { return GAME_END.Tie; }
                if(IsNaturalBlackjack(PlayerHand)) { return GAME_END.PlayerBlackjack; }
                return GAME_END.DealerBlackjack;
            }
            // if tied, tie
            if(playerScore == dealerScore) { return GAME_END.Tie; }
            if(playerScore > dealerScore) { return GAME_END.PlayerScore; }
            if(playerScore < dealerScore) { return GAME_END.DealerScore; }
            // emergency default
            return GAME_END.Tie;
        }

        private void EndGame(GAME_END endCause)
        {
            // Move all hands to discard pile for recycling
            DiscardPile.AddRange(PlayerHand);
            DiscardPile.AddRange(DealerHand);
            PlayerHand.Clear();
            DealerHand.Clear();

            GameControls.Visibility = Visibility.Hidden;
            switch(endCause)
            {
                case GAME_END.Tie:
                    Alert.Text = "Tie!";
                    Balance += BetValue;
                    break;
                case GAME_END.DealerScore:
                    Alert.Text = "You Lost!";
                    break;
                case GAME_END.PlayerScore:
                    Alert.Text = "You Won!";
                    Balance += 2 * BetValue;
                    break;
                case GAME_END.DealerBlackjack:
                    Alert.Text = "You Lost!";
                    break;
                case GAME_END.PlayerBlackjack:
                    Alert.Text = "Blackjack!";
                    Balance += (int)(2.5 * BetValue);
                    break;
                case GAME_END.PlayerBust:
                    GameControls.Visibility = Visibility.Collapsed;
                    Alert.Text = "Bust! You Lose!";
                    break;
                case GAME_END.DealerBust:
                    GameControls.Visibility = Visibility.Collapsed;
                    Alert.Text = "You Won!";
                    Balance += 2 * BetValue;
                    break;
            }
            BetValue = 0;
            var result = MessageBox.Show("Cash Out?", "", MessageBoxButton.YesNo);
            switch(result)
            {
                // if yes, save game and return to menu
                case MessageBoxResult.Yes:
                    GameHistory.LogGame(new GameLogEntry("Blackjack", DateTime.UtcNow - gameStart, Rounds, Balance));
                    MainWindow.Window().NavView("Menu");
                    break;
                // if no, start new game
                case MessageBoxResult.No:
                    Alert.Text = "";
                    PlayerScore.Visibility = Visibility.Hidden;
                    DealerScore.Visibility = Visibility.Hidden;
                    NewGame();
                    break;
            }
        }

        private Card? DrawCard()
        {
            if(DrawPile.Count <= 0) { RefillDraw(); }
            if(DrawPile.Count <= 0) { return null; }
            Card card = DrawPile[^1];
            DrawPile.Remove(card);
            DrawPileCanvas.Children.Remove(card);
            
            // Clear Canvas attached properties so they don't interfere with ItemsControl layout
            Canvas.SetTop(card, 0);
            Canvas.SetLeft(card, 0);
            card.Margin = new Thickness(-25, 0, -25, 0);
    
            return card;
        }

        private int GetHandValue(IEnumerable<Card> hand, bool includeHidden = true)
        {
            int sum = 0;
            int aces = 0;

            foreach (Card card in hand)
            {
                // skip hidden if set
                if (!includeHidden && card.isFaceDown) { continue; }
                if (card.Value == 1) // Ace
                {
                    aces++;
                    sum += 1; // count as 1 initially
                }
                else if (card.Value >= 11) // J, Q, K
                {
                    sum += 10; // face cardsa are 10
                }
                else // the rest is straight
                {
                    sum += card.Value;
                }
            }
            // Try to upgrade Aces from 1 → 11 (add 10) if it doesn't bust
            for (; aces > 0; aces--)
            {
                if (sum + 10 <= 21)
                {
                    sum += 10;
                }
            }
            return sum;
        }
        private bool IsNaturalBlackjack(ObservableCollection<Card> hand)
        {
            if (hand.Count != 2) return false;
            if (hand.Any(c => c.isFaceDown)) return false;
            
            var values = hand.Select(c => c.Value).OrderBy(v => v).ToList();
            return values[0] == 1 && values[1] >= 10; // Ace + 10/Face
        }
        private void RefillDraw()
        {
            DrawPile = DiscardPile.Shuffle().ToList();
            foreach(Card card in DrawPile)
            {
                card.isFaceDown = true;
                card.Margin = new Thickness(0);
                if (!DrawPileCanvas.Children.Contains(card))
                { DrawPileCanvas.Children.Add(card); }
            }
        }
        private void PlayCardSFX()
        {
            try
            {
                if (sfx != null && sfxReady)
                {
                    sfx.Stop();
                    sfx.Position = TimeSpan.Zero;
                    sfx.Play();
                }
            }
            catch (Exception ex)
            {
                System.Console.Error.WriteLine($"Error playing sound: {ex.Message}");
            }
        }
        public UserControl Reset()
        {
            return new Blackjack();
        }
        private enum GAME_END : byte
        {
            Tie,
            DealerScore,
            PlayerScore,
            DealerBlackjack,
            PlayerBlackjack,
            PlayerBust,
            DealerBust
        }
    }
}
