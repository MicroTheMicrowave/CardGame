using System;
using System.Collections.Generic;
using System.Text;

namespace CardGame.Classes
{
    enum CardSuit
    {
        None = -1,
        Hearts = 0b00,
        Diamonds = 0b01,
        Clubs = 0b10,
        Spades = 0b11
    }
    class Card
    {
        public int Value { get; private set; }
        public CardSuit Suit { get; private set; }
        public bool IsFaceDown { get; private set; }
        
        private String getValue()
        {
            if(Value < 1 || Value > 13) { return "0"; }
            if (Value >= 2 && Value <= 10) { return Value.ToString(); }
            switch (Value)
            {
                case 1:
                    return "A";
                case 11:
                    return "J";
                case 12:
                    return "Q";
                case 13:
                    return "K";
            }
            throw new Exception(String.Format("Card Value NAN ({0})", Value));
        }
        public bool isSuitRed() { return ((int)Suit & 0b10) == 0; }
    }
}
