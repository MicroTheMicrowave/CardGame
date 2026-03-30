using CardGame.Windows;
using CardGame.Resources;
using CardGame.Windows;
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

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for Solitaire.xaml
    /// </summary>
    public partial class Solitaire : UserControl, CardGame.IResettable
    {
        public Solitaire()
        {
            // surprisingly get component init first
            InitializeComponent();
            // get the things thingying (C# likes to complain)a
            DrawnCard = null;
            PlayField = new Stack<Card>[7];
            for(int i = 0; i < 7; i++)
            {
                PlayField[i] = new Stack<Card>();
            }
            DiscardPiles = new Tuple<CardSuit, int>[4]; // these do not need to be acutal stacks
            // blank the discard piles
            for (int i = 0; i < 4; i++)
            {
                DiscardPiles[i] = new Tuple<CardSuit, int>((CardSuit)i, 0);
            }
            // fill a temp deck with cards
            Card[] tempDeck = new Card[52];
            for (int suit = 0; suit < 4; suit++)
            {
                for (int rank = 1; rank <= 13; rank++)
                {
                    tempDeck[13 * suit + rank - 1] = new Card(rank, (CardSuit)suit, true);
                }
            }
            // shuffle the temp deck
            Random.Shared.Shuffle(tempDeck);
            // throw the temp deck to draw
            StockDeck = new Stack<Card>(tempDeck);
            // draw from draw deck to play field
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    PlayField[i].Push(StockDeck.Pop());
                }
            }
        }
        private Stack<Card> StockDeck;
        private Card? DrawnCard;
        private Stack<Card>[] PlayField;
        private Tuple<CardSuit, int>[] DiscardPiles;
    }
}

        public UserControl Reset()
        {
            return new Solitaire();
        }
    }
}