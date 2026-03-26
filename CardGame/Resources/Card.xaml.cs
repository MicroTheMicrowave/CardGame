using CardGame.Resources;
using System;
using System.Collections.Generic;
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
    public partial class Card : UserControl
    {
        public static readonly DependencyProperty CardDataProperty =
    DependencyProperty.Register(nameof(CardData), typeof(CardData), typeof(Card),
        new PropertyMetadata(null, OnCardDataChanged));
        
        private CardData data;
        public int Value { get { return data.Value; } private set { data.Value = value; } }
        public CardSuit Suit { get { return data.Suit; } private set { data.Suit = value; } }
        public bool isFaceDown { get { return data.isFaceDown; } private set { data.isFaceDown = value; } }
        public Card()
        {
            InitializeComponent();
            data = new CardData();
        }
        public Card(int value, CardSuit suit, bool isfacedown = false)
        {
            InitializeComponent();
            data = new CardData(value, suit, isfacedown);
        }
        private static void OnCardDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Card control)
            {
                control.UpdateVisuals();
            }
        }

        private void UpdateVisuals()
        {
            // 0. On null display nothing
            if (data.Equals(null))
            {
                Visibility = Visibility.Hidden;
                return;
            }

            // 1. Handle Face Down/Up
            Part_Back.Visibility = data.isFaceDown ? Visibility.Visible : Visibility.Hidden;
            Part_Front.Visibility = data.isFaceDown ? Visibility.Hidden : Visibility.Visible;
            
            if (data.isFaceDown) return;

            // 2. Set Colors (Red/Black)
            var colorKey = data.IsRed ? "Theme.Color.Red" : "Theme.Color.Black";
            var brush = TryFindResource(colorKey) as SolidColorBrush;
            Part_TopValue.Foreground = brush;
            Part_BottomValue.Foreground = brush;

            // 3. Set Text
            Part_TopValue.Text = data.DisplayValue;
            Part_BottomValue.Text = data.DisplayValue;

            // 4. Set Suit Images
            var suitKey = $"Theme.Suit.{data.Suit}";
            var suitSource = TryFindResource(suitKey) as ImageSource;
            Part_TopSuit.Source = suitSource;
            Part_BottomSuit.Source = suitSource;
            Part_CenterSuit.Source = suitSource;
        }
    }
    public class CardData
    {
        public int Value { get; set; }
        public CardSuit Suit { get; set; }
        public bool isFaceDown { get; set; }
        public CardData()
        {
            Value = 0;
            Suit = CardSuit.None;
            isFaceDown = false;
        }
        public CardData(int value, CardSuit suit, bool isfacedown = false)
        {
            Value = value;
            Suit = suit;
            isFaceDown = isfacedown;
        }
        public bool IsRed => Suit == CardSuit.Hearts || Suit == CardSuit.Diamonds;
        public bool IsBlack => Suit == CardSuit.Clubs || Suit == CardSuit.Spades;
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
        None = 0xff,
        Hearts = 0b00,
        Diamonds = 0b01,
        Clubs = 0b10,
        Spades = 0b11
    }
}
namespace System
{
    public partial class Convert
    {
        public static CardSuit ToCardSuit(int suit) => suit switch
        {
            0 => CardSuit.Hearts,
            1 => CardSuit.Diamonds,
            2 => CardSuit.Clubs,
            3 => CardSuit.Spades,
            _ => CardSuit.None
        };
    }
}
