using CardGame.Resources;
using CardGame.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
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

namespace CardGame.Resources
{
    /// <summary>
    /// Interaction logic for Card.xaml
    /// </summary>
    public partial class Card : UserControl, INotifyPropertyChanged
    {
        private CardData data;
        public static List<Card> DragStack { get; set; } = new();
        public static Card? DragSourceCard { get; set; } = null;

        private bool isDragging = false;
        private Point startPoint;
        private Point originalPoint;
        public int Value { get { return data.Value; } set { data.Value = value; OnPropertyChanged(nameof(Value)); } }
        public CardSuit Suit { get { return data.Suit; } set { data.Suit = value; OnPropertyChanged(nameof(Suit)); } }
        public bool IsFaceDown { get { return data.IsFaceDown; } set { data.IsFaceDown = value; OnPropertyChanged(nameof(IsFaceDown)); } }
        public bool Color() => data.IsRed;  // true for red, false for black
        public Card()
        {
            InitializeComponent();
            this.DataContext = this;
            InitializeMethods();
            data = new CardData();
            UpdateVisuals();
        }
        public Card(int value, CardSuit suit, bool isfacedown = false)
        {
            InitializeComponent();
            this.DataContext = this;
            InitializeMethods();
            data = new CardData(value, suit, isfacedown);
            UpdateVisuals();
        }
        public Card(Card card)
        {
            InitializeComponent();
            this.DataContext = this;
            InitializeMethods();
            data = card.data;
            UpdateVisuals();
        }
        public Card(byte encoded)
        {
            /* 0bf0vvvvss
             * f = IsFaceDown
             * v = Value
             * s = Suit
             * 0 = unused
             */
            InitializeComponent();
            this.DataContext = this;
            InitializeMethods();
            if (encoded != 0)
            {
                data = new CardData
                {
                    IsFaceDown = (encoded & 0x80) != 0,
                    Value = (encoded >> 2) & 0x0F,
                    Suit = (CardSuit)(encoded & 0x03)
                };
            }
            else
            {
                data = new CardData();
            }
            UpdateVisuals();
        }
        private void InitializeMethods()
        {
            PropertyChanged += (s, e) => UpdateVisuals();
            MouseLeftButtonDown += MousePickUp;
            MouseMove += MouseMovement;
            MouseLeftButtonUp += MouseDrop;
        }
        public void UpdateVisuals()
        {
            // 0. On null display nothing
            if (data.Equals(null))
            {
                Visibility = Visibility.Hidden;
                return;
            }

            // 1. Handle Face Down/Up
            Part_Back.Visibility = data.IsFaceDown ? Visibility.Visible : Visibility.Hidden;
            Part_Front.Visibility = data.IsFaceDown ? Visibility.Hidden : Visibility.Visible;
            
            if (data.IsFaceDown) return;

            // 2. Set Colors (Red/Black)
            var colorKey = data.IsRed ? "Theme.Color.Red" : "Theme.Color.Black";
            var brush = TryFindResource(colorKey) as SolidColorBrush;
            Part_TopValue.Foreground = brush;
            Part_BottomValue.Foreground = brush;
            
            // 3. Set Text
            Part_TopValue.Text = data.DisplayValue;
            Part_BottomValue.Text = data.DisplayValue;

            // 4. Set Suit Images
            var suitKey = $"Card.Suit.{data.Suit}";
            var suitSource = TryFindResource(suitKey) as ImageSource;
            Part_TopSuit.Source = suitSource;
            Part_BottomSuit.Source = suitSource;
            Part_CenterSuit.Source = suitSource;
            
            // 5. Reset horizontal offset
            Canvas.SetLeft(this, 0);
        }
        private void MousePickUp(object sender, MouseButtonEventArgs e)
        {
            if (IsFaceDown) return;
            
            isDragging = true;
            startPoint = e.GetPosition(this);
            originalPoint = new Point(Canvas.GetLeft(this), Canvas.GetTop(this));

            BuildDragStack(this);
            if (DragStack.Count == 0) { isDragging = false; return; }
            
            Canvas.SetZIndex(this, 100);
            
            // NEW: Boost the source tableau canvas z-index while dragging
            var solitaire = FindParent<Solitaire>(this);
            if (solitaire != null)
            {
                int sourcePile = solitaire.FindSourcePile(this);
                if (sourcePile < 7)
                {
                    Border sourceBorder = (Border)solitaire.FindName($"TableauPile{sourcePile}");
                    if (sourceBorder != null)
                        Canvas.SetZIndex(sourceBorder, 100);
                }
            }
            
            this.CaptureMouse();
        }
        private void MouseMovement(object sender, MouseEventArgs e)
        {
            if (!isDragging) return;

            var currentPosition = e.GetPosition((UIElement)Parent);
            double offsetX = currentPosition.X - startPoint.X;
            double offsetY = currentPosition.Y - startPoint.Y;
            
            // Move all cards in the drag stack
            for (int i = 0; i < DragStack.Count; i++)
            {
                var cardUI = DragStack[i];
                Canvas.SetLeft(cardUI, originalPoint.X + offsetX);
                Canvas.SetTop(cardUI, originalPoint.Y + offsetY + (i * 25)); // Maintain cascade
            }
        }
        private void MouseDrop(object sender, MouseButtonEventArgs e)
        {
            if (!isDragging) return;
            if (DragStack.Count == 0) return;
            isDragging = false;
            this.ReleaseMouseCapture();

            // RESTORE: Reset source tableau canvas z-index
            var solitaire = FindParent<Solitaire>(this);
            if (solitaire != null)
            {
                int sourcePile = solitaire.FindSourcePile(DragStack[0]);
                if (sourcePile < 7)
                {
                    Border sourceBorder = (Border)solitaire.FindName($"TableauPile{sourcePile}");
                    if (sourceBorder != null)
                        Canvas.SetZIndex(sourceBorder, 0);
                }
            }

            var droppedOn = FindDroppedPile(DragStack[0]);

            if (droppedOn != null)
            {
                solitaire?.HandleCardDrop(DragStack, droppedOn);
            }
            else
            {
                SnapBackToOriginalPosition();
            }

            DragStack.Clear();
            DragSourceCard = null;
        }
        private void BuildDragStack(Card clickedCard)
        {
            DragStack.Clear();
            DragSourceCard = clickedCard;

            Solitaire? solitaire = FindParent<Solitaire>(this);
            if (solitaire == null) return;
            
            // waste pile override
            if (solitaire.WasteCardData.Contains(this))
            {
                DragStack.Add(this);
                return;
            }

            for (int i = 0; i < 7; i++)
            {
                var pile = solitaire.TableauPilesData[i];
                int cardIndex = pile.IndexOf(this);

                if (cardIndex >= 0)
                {
                    Canvas pileContainer = (Canvas)solitaire.FindName($"TableauCards{i}");
                    if (pileContainer == null) return;

                    // Add the clicked card first
                    var firstCardUI = pile[cardIndex];
                    if (firstCardUI != null)
                    {
                        DragStack.Add(firstCardUI);
                        Canvas.SetZIndex(firstCardUI, 100 + cardIndex);
                    }

                    // Validate and add cards above the clicked one
                    for (int j = cardIndex + 1; j < pile.Count; j++)
                    {
                        var current = pile[j];
                        var below = pile[j - 1];

                        // Stop if face-down encountered
                        if (current.IsFaceDown) { throw new ArgumentException("Somehow, you got a face-down card on top of a face-up one."); }

                        // Validate sequence: descending rank, alternating color
                        if (current.Value != below.Value - 1 ||
                            current.Color() == below.Color())
                        {
                            // invalid, clear stack and return
                            foreach (var card in DragStack)
                                Canvas.SetZIndex(card, 0);
                            DragStack.Clear();
                            return;
                        }
                        
                        DragStack.Add(current);
                        Canvas.SetZIndex(current, 100 + j);
                    }
                    break;
                }
            }
        }
        private void SnapBackToOriginalPosition()
        {
            var solitaire = FindParent<Solitaire>(this);
            if (solitaire == null) return;

            // Rebuild the source pile to restore original positions
            var cardModel = DragSourceCard;
            if (cardModel == null) return;

            for (int i = 0; i < 7; i++)
            {
                if (solitaire.TableauPilesData[i].Contains(cardModel))
                {
                    foreach (Card card in solitaire.TableauPilesData[i]) { card.UpdateVisuals(); }
                    Canvas.SetLeft(this, 0);
                    Canvas.SetTop(this, solitaire.TableauPilesData[i].IndexOf(cardModel) * 20);
                    break;
                }
            }
        }
        private Canvas? FindDroppedPile(UIElement card)
        {
            // Same collision detection as before
            var cardBounds = TransformToVisual(Application.Current.MainWindow).TransformBounds(
                new Rect(0, 0, this.ActualWidth, this.ActualHeight));

            var solitaire = FindParent<Solitaire>(this);
            if (solitaire == null) return null;

            var piles = new[] {
            solitaire.WasteCards,
            solitaire.TableauCards0, solitaire.TableauCards1, solitaire.TableauCards2,
            solitaire.TableauCards3, solitaire.TableauCards4, solitaire.TableauCards5,
            solitaire.TableauCards6, 
            solitaire.FoundationCards0, solitaire.FoundationCards1, 
            solitaire.FoundationCards2, solitaire.FoundationCards3
            };

            foreach (var pile in piles)
            {
                if (pile == null) continue;
                var pileBounds = pile.TransformToVisual(Application.Current.MainWindow)
                    .TransformBounds(new Rect(0, 0, pile.ActualWidth, pile.ActualHeight));

                if (cardBounds.IntersectsWith(pileBounds))
                    return pile;
            }

            return null;
        }
        private T? FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            var parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            return parent as T ?? FindParent<T>(parent);
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        public static byte CardToByte(Card card)
        {
            if (card == null) return 0x00; // 0x00 indicates no card
            byte faceDown = (byte)(card.IsFaceDown ? 0x80 : 0x00); // 1 bit for face down, in the highest bit
            byte value = (byte)((card.Value & 0x0F) << 2); // 4 bits for value (1-13)
            byte suit = (byte)((byte)card.Suit & 0x03); // 2 bits for suit (0-3)
            return (byte)(faceDown | value | suit);
        }
        public byte ToByte() => CardToByte(this);
    }
    public class CardData
    {
        public int Value { get; set; }
        public CardSuit Suit { get; set; }
        public bool IsFaceDown { get; set; }
        public CardData()
        {
            Value = 0;
            Suit = CardSuit.NONE;
            IsFaceDown = false;
        }
        public CardData(int value, CardSuit suit, bool isfacedown = false)
        {
            Value = value;
            Suit = suit;
            IsFaceDown = isfacedown;
        }
        public bool IsRed => Suit == CardSuit.HEARTS || Suit == CardSuit.DIAMONDS;
        public bool IsBlack => Suit == CardSuit.CLUBS || Suit == CardSuit.SPADES;
        public string DisplayValue => Value switch
        {
            1 => "A",
            11 => "J",
            12 => "Q",
            13 => "K",
            _ => Value.ToString()
        };
        public static bool operator ==(CardData c1, CardData c2)
        {
            if (ReferenceEquals(c1, c2)) { return true; }
            if (ReferenceEquals(c1, null) || ReferenceEquals(c2, null)) { return false; }
            return c1.Value == c2.Value && c1.Suit == c2.Suit;
        }
        public static bool operator !=(CardData c1, CardData c2) { return !(c1 == c2); }
        public static bool operator >(CardData c1, CardData c2) { return c1.Value > c2.Value; }
        public static bool operator <(CardData c1, CardData c2) { return c1.Value < c2.Value; }
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(obj, null)) { return false; }
            if (ReferenceEquals(this, obj)) { return true; }
            return false;
        }
        public override int GetHashCode() { return HashCode.Combine(Value, Suit); }
    }
    public enum CardSuit : byte
    {
        NONE = 0xff,
        HEARTS = 0b00,
        DIAMONDS = 0b01,
        CLUBS = 0b10,
        SPADES = 0b11
    }
}
namespace CardGame
{
    public partial class ConvertSuit
    {
        public static CardSuit ToCardSuit(int suit) => suit switch
        {
            0 => CardSuit.HEARTS,
            1 => CardSuit.DIAMONDS,
            2 => CardSuit.CLUBS,
            3 => CardSuit.SPADES,
            _ => CardSuit.NONE
        };
    }
}
