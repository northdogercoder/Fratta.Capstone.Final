using DeckOfCrds_OO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone_BlackJack_2026
{
    public partial class frmBlackjackGame_2026 : Form
    {
        //attributes
        private BlackjackGame game = null;
        private Label[] playerCardLabels = new Label[52];
        private Label[] dealerCardLabels = new Label[52];

        //constructor
        public frmBlackjackGame_2026()
        {
            InitializeComponent();
        }

        private void frmBlackjackGame_2026_Load(object sender, EventArgs e)
        {
            //create eight decks, shuffle them, and put them in the boot
            game = new BlackjackGame();
            displayGame();
        }

        //behaviors
        private void displayGame()
        {
            if (game == null)
                return;

            displayHand(game.getPlayerHand(), playerCardLabels, grpPlayer, false);
            displayHand(game.getDealerHand(), dealerCardLabels, grpDealer,
                        !game.isDealerHoleCardRevealed());

            lblPlayerTotal.Text = "player total: " + game.getPlayerHand().getTotal();

            //the dealer total counts only the cards that are face up
            if (game.isDealerHoleCardRevealed())
                lblDealerTotal.Text = "dealer total: " + game.getDealerHand().getTotal();
            else
                lblDealerTotal.Text = "dealer total: " + game.getDealerHand().getTotalFrom(1);

            lblScore.Text = "player wins: " + game.getPlayerWins() +
                            "    dealer wins: " + game.getDealerWins() +
                            "    pushes: " + game.getPushes();

            if (game.isPlayerTurn())
                lblMessage.Text = "hit or stay";
            else if (game.getMessage() != null && game.getMessage().Length > 0)
                lblMessage.Text = game.getMessage();
            else
                lblMessage.Text = "press new game to deal";

            //the player can hit or stay only during the player's turn
            btnHit.Enabled = game.isPlayerTurn();
            btnStay.Enabled = game.isPlayerTurn();
            btnNewGame.Enabled = game.isHandOver();
        }

        private void displayHand(Hand hand, Label[] labels, GroupBox group, bool hideFirstCard)
        {
            //hide every label so only this hand's cards show
            for (int i = 0; i < labels.Length; i++)
            {
                if (labels[i] != null)
                    labels[i].Visible = false;
            }

            for (int i = 0; i < hand.getNumCards(); i++)
            {
                Label cardLabel = getCardLabel(labels, group, i);
                cardLabel.Visible = true;

                if (hideFirstCard && i == 0)
                    cardLabel.Text = "?";
                else
                    cardLabel.Text = hand.getCard(i).getRank() + "\n" + hand.getCard(i).getSuit();
            }
        }

        private Label getCardLabel(Label[] labels, GroupBox group, int index)
        {
            if (labels[index] == null)
            {
                labels[index] = new Label();
                labels[index].AutoSize = false;
                labels[index].Size = new Size(56, 54);
                labels[index].TextAlign = ContentAlignment.MiddleCenter;
                labels[index].Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                labels[index].BorderStyle = BorderStyle.FixedSingle;
                group.Controls.Add(labels[index]);
            }

            //six cards per row and four rows fit in the group box
            int cell = index;
            if (cell > 23)
                cell = 23;

            labels[index].Location = new Point(12 + (cell % 6) * 62, 52 + (cell / 6) * 60);
            return labels[index];
        }

        private void btnHit_Click(object sender, EventArgs e)
        {
            if (game == null)
                return;

            game.hit();
            displayGame();
        }

        private void btnStay_Click(object sender, EventArgs e)
        {
            if (game == null)
                return;

            game.stay();
            displayGame();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            if (game == null)
                return;

            game.startHand();
            displayGame();
        }

        private void btnExitGame_Click(object sender, EventArgs e)
        {
            Close();
        }
    }//closes the class
}//closes the namespace
