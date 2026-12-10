using System;
using System.Collections.Generic;
using System.Text;
using UserCommunications;

namespace DeckOfCrds_OO
{
    public class Deck
    {

        private String[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
        private String[] ranks = 
            { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };
        private Card[] theDeck = null;
        private InputOutput io = new InputOutput();


        public Deck()
        {
        }


        public bool setSuits(String[] s)
        {
            if (s != null && s.Length > 0)
            {
                suits = s;
                return true;
            }
            return false;
        }

        public void setSuits()
        {
            String output = "the suits are: \n";
            for (int n = 0; n < suits.Length; n++)
            {
                output += suits[n] + ", ";
            }
            if (output.Length >= 2)
                output = output.Substring(0, output.Length - 2);

            io.displayMessage(output);

            String userInput = "";
            do
            {
                userInput = io.obtainInput("\nDo you want to change the suits? \n'Y' or 'N'");
                if (userInput != null)
                    userInput = userInput.Trim().ToUpper();
                else
                    userInput = "";
            } while (!(userInput.Length == 0 || userInput[0] == 'N' || userInput[0] == 'Y'));

            if (userInput.Length == 0 || userInput[0] == 'N')
            {
                return;
            }

            String countInput = "";
            do
            {
                countInput = io.obtainInput("how many suits will you change?");
            } while (!canBePositiveInt(countInput));

            int numElements = Convert.ToInt32(countInput);
            String[] newSuits = new String[numElements];
            for (int n = 0; n < numElements; n++)
            {
                do
                {
                    newSuits[n] = io.obtainInput("input suit number " + (n + 1));
                } while (newSuits[n] == null || newSuits[n].Length == 0);
            }
            suits = newSuits;
        }

        public bool setRanks(String[] s)
        {
            if (s != null && s.Length > 0)
            {
                ranks = s;
                return true;
            }
            return false;
        }

        public void setRanks()
        {
            String output = "The ranks are: \n";
            for (int n = 0; n < ranks.Length; n++)
            {
                output += ranks[n] + ", ";
            }
            if (output.Length >= 2)
                output = output.Substring(0, output.Length - 2);

            io.displayMessage(output);

            String userInput = "";
            do
            {
                userInput = io.obtainInput("\nDo you want to change any ranks? 'Y' or 'N'");
                if (userInput != null)
                    userInput = userInput.Trim().ToUpper();
                else
                    userInput = "";
            } while (!(userInput.Length == 0 || userInput[0] == 'N' || userInput[0] == 'Y'));

            if (userInput.Length == 0 || userInput[0] == 'N')
            {
                return;
            }

            String countInput = "";
            do
            {
                countInput = io.obtainInput("How many ranks will you change?");
            } while (!canBePositiveInt(countInput));

            int numElements = Convert.ToInt32(countInput);
            String[] newRanks = new String[numElements];
            for (int n = 0; n < numElements; n++)
            {
                do
                {
                    newRanks[n] = io.obtainInput("input rank number " + (n + 1));
                } while (newRanks[n] == null || newRanks[n].Length == 0);
            }
            ranks = newRanks;
        }

        public String[] getSuits()
        {
            return suits;
        }

        public String[] getRanks()
        {
            return ranks;
        }

        public Card[] createDeckOfCards()
        {
            theDeck = new Card[suits.Length * ranks.Length];
            int count = 0;

            for (int s = 0; s < suits.Length; s++)
            {
                for (int r = 0; r < ranks.Length; r++)
                {
                    Card c = new Card();
                    c.obtainOneCard(suits[s], ranks[r]);
                    theDeck[count] = c;
                    count++;
                }
            }
            return theDeck;
        }

        public Card[] getDeck()
        {
            return theDeck;
        }

        private bool canBePositiveInt(String s)
        {
            try
            {
                if (Convert.ToInt32(s) > 0)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

    }
}
