using System;
using System.Collections.Generic;
using System.Text;

namespace DeckOfCrds_OO
{
    public class GenerateDeckToUse
    {
        //attributes
        private Deck _theDeck = null;
        private Card[] _theDeckCards = null;
        private Card[] _theShuffledDeck = null;

        //constructor
        public GenerateDeckToUse(int numberOfDecks)
        {
            _theDeck = new Deck();
            create_the_deck(numberOfDecks);
            shuffle_the_deck();
        }

        //behaviors
        public Deck get_theDeck()
        {
            return _theDeck;
        }

        public Card[] get_the_shuffledDeck()
        {
            return _theShuffledDeck;
        }

        private void create_the_deck(int numberOfDecks)
        {
            if (numberOfDecks < 1)
            {
                _theDeckCards = new Card[0];
                return;
            }

            Card[] oneDeck = _theDeck.createDeckOfCards();
            _theDeckCards = new Card[oneDeck.Length * numberOfDecks];

            //create numberOfDecks standard decks and put every card in _theDeckCards
            for (int d = 0; d < numberOfDecks; d++)
            {
                oneDeck = _theDeck.createDeckOfCards();
                for (int c = 0; c < oneDeck.Length; c++)
                    _theDeckCards[d * oneDeck.Length + c] = oneDeck[c];
            }
        }

        private void shuffle_the_deck()
        {
            Shuffle s = new Shuffle(_theDeckCards);
            _theShuffledDeck = s.get_theShuffledDeck();
        }
    }//closes the class
}//closes the namespace
