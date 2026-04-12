using CardGame.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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
    public partial class Blackjack : UserControl, CardGame.IResettable
    {
        List<Card> DrawPile;
        List<Card> DiscardPile;
        List<Card> PlayerHand;
        List<Card> DealerHand;
        public Blackjack()
        {
            InitializeComponent();
            InitializePiles();
        }

        [MemberNotNull(nameof(DrawPile), nameof(DiscardPile), nameof(PlayerHand), nameof(DealerHand))]
        private void InitializePiles()
        {
            DrawPile = new List<Card>(52);
            DiscardPile = new List<Card>(52);
            PlayerHand = new List<Card>(12);    // 4*1+4*2+3*3 = 21, so you can't draw more than 11 cards without busting
            DealerHand = new List<Card>(12);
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
        }
        /* Required Methods:
         * - start new game
         * - handle all the buttons
         * - count card value and respond appropriately
         * - prolly more stuff
         */
        public UserControl Reset()
        {
            return new Blackjack();
        }
    }
    /* Shit that needs doing:
     * - big question: count victories or add bets?
     *      - add bets, has a game end (bankrupcy)
     * - cards
     *      - draw pile
     *      - hand, for player and dealer
     *      - discard pile (can be offscreen ngl)
     * - UI
     *      - HIT and STAND buttons
     *      - bet controls and info
     * - 
     */
}
