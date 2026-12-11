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

            //the form is scaled by the display DPI, so the card spacing is scaled the same way
            float scale = group.DeviceDpi / 96f;
            int startX = (int)(12 * scale);
            int x = startX;
            int y = (int)(52 * scale);
            int gap = (int)(6 * scale);
            int rowHeight = 0;

            for (int i = 0; i < hand.getNumCards(); i++)
            {
                Label cardLabel = getCardLabel(labels, group, i);

                if (hideFirstCard && i == 0)
                    cardLabel.Text = "?";
                else
                    cardLabel.Text = hand.getCard(i).getRank() + "\n" + hand.getCard(i).getSuit();

                //start a new row when the next card would leave the group box
                if (x + cardLabel.Width > group.ClientSize.Width - startX)
                {
                    x = startX;
                    y = y + rowHeight + gap;
                    rowHeight = 0;
                }

                cardLabel.Location = new Point(x, y);
                cardLabel.Visible = true;

                x = x + cardLabel.Width + gap;
                if (cardLabel.Height > rowHeight)
                    rowHeight = cardLabel.Height;
            }
        }

        private Label getCardLabel(Label[] labels, GroupBox group, int index)
        {
            if (labels[index] == null)
            {
                //AutoSize lets the card grow with its own text, so nothing is cut off at any DPI
                labels[index] = new Label();
                labels[index].AutoSize = true;
                labels[index].TextAlign = ContentAlignment.MiddleCenter;
                labels[index].Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                labels[index].BorderStyle = BorderStyle.FixedSingle;
                labels[index].Padding = new Padding(3, 2, 3, 2);
                group.Controls.Add(labels[index]);
            }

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
