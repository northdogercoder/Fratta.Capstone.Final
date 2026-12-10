using DeckOfCrds_OO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone_BlackJack_2026
{
    public class Hand
    {
        //attributes
        private Card[] cards = new Card[52];
        private int numCards = 0;

        //constructor
        public Hand()
        {
        }

        //behaviors
        public void addCard(Card c)
        {
            //put c in the next open slot and increment numCards
            if (c != null && numCards < cards.Length)
                cards[numCards++] = c;
        }

        public Card getCard(int index)
        {
            if (index >= 0 && index < numCards)
                return cards[index];

            return null;
        }

        public int getNumCards()
        {
            return numCards;
        }

        public int getTotal()
        {
            return getTotalFrom(0);
        }

        public int getTotalFrom(int startIndex)
        {
            int total = 0;
            int aceCount = 0;

            //add the value of every card from startIndex on
            for (int i = startIndex; i < numCards; i++)
            {
                int value = getCardValue(cards[i]);
                total += value;
                if (value == 11 && cards[i].getRank() == "Ace")
                    aceCount++;
            }

            //an ace is 11 unless that busts; then it becomes 1
            while (total > 21 && aceCount > 0)
            {
                total -= 10;
                aceCount--;
            }

            return total;
        }

        public void clear()
        {
            //remove every card from the hand so the next hand starts empty
            numCards = 0;
        }

        public bool isBust()
        {
            return getTotal() > 21;
        }

        private int getCardValue(Card c)
        {
            if (c == null)
                return 0;

            String rank = c.getRank();
            if (rank == "Ace")
                return 11;

            if (rank == "Jack" || rank == "Queen" || rank == "King")
                return 10;

            return Convert.ToInt32(rank);
        }
    }//closes the class
}//closes the namespace
