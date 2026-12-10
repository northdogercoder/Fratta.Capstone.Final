using System;
using System.Collections.Generic;
using System.Text;

namespace DeckOfCrds_OO
{
    public class Card
    {

        private String suit = null;
        private String rank = null;


        public Card()
        {
        }

        public Card(String s, String r)
        {
            suit = s;
            rank = r;
        }


        public Card obtainOneCard(String s, String r)
        {
            suit = s;
            rank = r;
            return this;
        }

        public String getSuit()
        {
            if (suit != null)
                return suit;
            else
                return "suit not initialized";
        }

        public bool setSuit(String s)
        {
            if (s != null && s.Length > 0)
            {
                suit = s;
                return true;
            }
            return false;
        }

        public String getRank()
        {
            if (rank != null)
                return rank;
            else
                return "rank not initialized";
        }

        public bool setRank(String s)
        {
            if (s != null && s.Length > 0)
            {
                rank = s;
                return true;
            }
            return false;
        }

        public override String ToString()
        {
            String r = "uninitialized";
            String s = "uninitialized";
            if (rank != null)
                r = rank;
            if (suit != null)
                s = suit;
            return r + " " + s;
        }
    }
}
