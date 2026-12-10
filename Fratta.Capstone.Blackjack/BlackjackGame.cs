using DeckOfCrds_OO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone_BlackJack_2026
{
    public class BlackjackGame
    {
        //attributes
        private Boot boot = null;
        private Hand playerHand = new Hand();
        private Hand dealerHand = new Hand();
        private bool playerTurn = false;
        private bool handOver = true;
        private bool dealerHoleCardRevealed = false;
        private int playerWins = 0;
        private int dealerWins = 0;
        private int pushes = 0;
        private String message = "";

        //constructor
        public BlackjackGame()
        {
            //create eight decks, shuffle them, and put them in the boot
            GenerateDeckToUse generate = new GenerateDeckToUse(8);
            boot = new Boot(generate.get_the_shuffledDeck());
        }

        //behaviors
        public void startHand()
        {
            if (!handOver)
                return;

            playerHand.clear();
            dealerHand.clear();
            playerTurn = true;
            handOver = false;
            dealerHoleCardRevealed = false;
            message = "";

            //first card to both face down
            playerHand.addCard(boot.dealOneCard());
            dealerHand.addCard(boot.dealOneCard());

            //second card to both face up
            playerHand.addCard(boot.dealOneCard());
            dealerHand.addCard(boot.dealOneCard());
        }

        public void hit()
        {
            if (!playerTurn || handOver)
                return;

            //one more card face up to the player
            playerHand.addCard(boot.dealOneCard());

            if (playerHand.isBust())
            {
                dealerHoleCardRevealed = true;
                playerTurn = false;
                handOver = true;
                dealerWins++;
                message = "Player busts. Dealer wins.";
            }
        }

        public void stay()
        {
            if (!playerTurn || handOver)
                return;

            playerTurn = false;
            dealerHoleCardRevealed = true;
            dealerPlay();
        }

        private void dealerPlay()
        {
            //the dealer hits while the total is under 17 and stays at 17 or more
            while (dealerHand.getTotal() < 17)
                dealerHand.addCard(boot.dealOneCard());

            determineWinner();
        }

        private void determineWinner()
        {
            handOver = true;
            int playerTotal = playerHand.getTotal();
            int dealerTotal = dealerHand.getTotal();

            if (dealerTotal > 21)
            {
                playerWins++;
                message = "Dealer busts. Player wins.";
            }
            else if (playerTotal > dealerTotal)
            {
                playerWins++;
                message = "Player wins.";
            }
            else if (playerTotal < dealerTotal)
            {
                dealerWins++;
                message = "Dealer wins.";
            }
            else
            {
                pushes++;
                message = "Push. Neither wins.";
            }
        }

        public Hand getPlayerHand()
        {
            return playerHand;
        }

        public Hand getDealerHand()
        {
            return dealerHand;
        }

        public bool isPlayerTurn()
        {
            return playerTurn;
        }

        public bool isHandOver()
        {
            return handOver;
        }

        public bool isDealerHoleCardRevealed()
        {
            return dealerHoleCardRevealed;
        }

        public int getPlayerWins()
        {
            return playerWins;
        }

        public int getDealerWins()
        {
            return dealerWins;
        }

        public int getPushes()
        {
            return pushes;
        }

        public String getMessage()
        {
            return message;
        }
    }//closes the class
}//closes the namespace
