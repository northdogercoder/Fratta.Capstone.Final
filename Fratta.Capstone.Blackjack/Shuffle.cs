using System;
using System.Collections.Generic;
using System.Text;

namespace DeckOfCrds_OO
{
    public class Shuffle
    {
        private Card[] theDeck = null;
        private Card[] theShuffledDeck = null;

        public Shuffle(Card[] c)
        {
            theDeck = c;
            shuffle_theDeck();
        }

        public Card[] get_theShuffledDeck()
        {
            return theShuffledDeck;
        }

        private void shuffle_theDeck()
        {
            if (theDeck == null || theDeck.Length == 0)
            {
                theShuffledDeck = new Card[0];
                return;
            }

            Random rand = new Random();
            theShuffledDeck = new Card[theDeck.Length];

            Card[] tempDeck = new Card[theDeck.Length];
            for (int i = 0; i < theDeck.Length; i++)
            {
                tempDeck[i] = theDeck[i];
            }

            for (int n = 0; n < theDeck.Length; n++)
            {
                int unshuffledNum = rand.Next(theDeck.Length);

                while (tempDeck[unshuffledNum] == null)
                {
                    unshuffledNum++;
                    if (unshuffledNum == theDeck.Length)
                    {
                        unshuffledNum = 0;
                    }
                }

                theShuffledDeck[n] = tempDeck[unshuffledNum];
                tempDeck[unshuffledNum] = null;
            }
        }

    }
}
