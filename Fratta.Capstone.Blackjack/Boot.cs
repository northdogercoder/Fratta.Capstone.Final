using DeckOfCrds_OO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone_BlackJack_2026
{
    public class Boot
    {
        //attributes
        public Card[] theDeck = null;
        public int shufflePoint = 2 * 52;
        private int cardToDeal;

        //constructor
        public Boot(Card[] cardsForBoot)
        {
            theDeck = cardsForBoot;
            cardToDeal = theDeck.Length - 1;
        }

        //behaviors
        public Card dealOneCard()
        {
            //when only two decks are left, shuffle all eight decks before dealing
            if (getCardsRemaining() <= shufflePoint)
                reshuffle();

            return theDeck[cardToDeal--];//same as cardToDeal = cardToDeal - 1;
        }

        public int getCardsRemaining()
        {
            return cardToDeal + 1;
        }

        private void reshuffle()
        {
            //shuffle all eight decks and resume the hand from where it was
            Shuffle s = new Shuffle(theDeck);
            theDeck = s.get_theShuffledDeck();
            cardToDeal = theDeck.Length - 1;
        }
    }//closes the class
}//closes the namespace
