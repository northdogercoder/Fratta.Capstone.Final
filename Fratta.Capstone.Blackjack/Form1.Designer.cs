namespace Capstone_BlackJack_2026
{
    partial class frmBlackjackGame_2026
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpDealer = new GroupBox();
            lblDealerTotal = new Label();
            lblDealerCard1 = new Label();
            lblDealerCard2 = new Label();
            lblDealerCard3 = new Label();
            lblDealerCard4 = new Label();
            lblDealerCard5 = new Label();
            lblDealerCard6 = new Label();
            lblDealerCard7 = new Label();
            lblDealerCard8 = new Label();
            grpPlayer = new GroupBox();
            lblPlayerTotal = new Label();
            lblPlayerCard1 = new Label();
            lblPlayerCard2 = new Label();
            lblPlayerCard3 = new Label();
            lblPlayerCard4 = new Label();
            lblPlayerCard5 = new Label();
            lblPlayerCard6 = new Label();
            lblPlayerCard7 = new Label();
            lblPlayerCard8 = new Label();
            lblGameName_Blackjack = new Label();
            btnStay = new Button();
            btnHit = new Button();
            btnNewGame = new Button();
            btnExitGame = new Button();
            lblMessage = new Label();
            lblScore = new Label();
            grpDealer.SuspendLayout();
            grpPlayer.SuspendLayout();
            SuspendLayout();
            // 
            // grpDealer
            // 
            grpDealer.Controls.Add(lblDealerTotal);
            grpDealer.Controls.Add(lblDealerCard1);
            grpDealer.Controls.Add(lblDealerCard2);
            grpDealer.Controls.Add(lblDealerCard3);
            grpDealer.Controls.Add(lblDealerCard4);
            grpDealer.Controls.Add(lblDealerCard5);
            grpDealer.Controls.Add(lblDealerCard6);
            grpDealer.Controls.Add(lblDealerCard7);
            grpDealer.Controls.Add(lblDealerCard8);
            grpDealer.Location = new Point(24, 90);
            grpDealer.Name = "grpDealer";
            grpDealer.Size = new Size(400, 300);
            grpDealer.TabIndex = 0;
            grpDealer.TabStop = false;
            grpDealer.Text = "dealer";
            // 
            // lblDealerTotal
            // 
            lblDealerTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDealerTotal.Location = new Point(12, 22);
            lblDealerTotal.Name = "lblDealerTotal";
            lblDealerTotal.Size = new Size(376, 24);
            lblDealerTotal.TabIndex = 0;
            lblDealerTotal.Text = "dealer total: 0";
            lblDealerTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDealerCard1
            // 
            lblDealerCard1.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard1.Location = new Point(12, 52);
            lblDealerCard1.Name = "lblDealerCard1";
            lblDealerCard1.Size = new Size(56, 54);
            lblDealerCard1.TabIndex = 1;
            lblDealerCard1.Text = "?";
            lblDealerCard1.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard1.Visible = false;
            // 
            // lblDealerCard2
            // 
            lblDealerCard2.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard2.Location = new Point(74, 52);
            lblDealerCard2.Name = "lblDealerCard2";
            lblDealerCard2.Size = new Size(56, 54);
            lblDealerCard2.TabIndex = 2;
            lblDealerCard2.Text = "?";
            lblDealerCard2.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard2.Visible = false;
            // 
            // lblDealerCard3
            // 
            lblDealerCard3.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard3.Location = new Point(136, 52);
            lblDealerCard3.Name = "lblDealerCard3";
            lblDealerCard3.Size = new Size(56, 54);
            lblDealerCard3.TabIndex = 3;
            lblDealerCard3.Text = "?";
            lblDealerCard3.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard3.Visible = false;
            // 
            // lblDealerCard4
            // 
            lblDealerCard4.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard4.Location = new Point(198, 52);
            lblDealerCard4.Name = "lblDealerCard4";
            lblDealerCard4.Size = new Size(56, 54);
            lblDealerCard4.TabIndex = 4;
            lblDealerCard4.Text = "?";
            lblDealerCard4.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard4.Visible = false;
            // 
            // lblDealerCard5
            // 
            lblDealerCard5.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard5.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard5.Location = new Point(260, 52);
            lblDealerCard5.Name = "lblDealerCard5";
            lblDealerCard5.Size = new Size(56, 54);
            lblDealerCard5.TabIndex = 5;
            lblDealerCard5.Text = "?";
            lblDealerCard5.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard5.Visible = false;
            // 
            // lblDealerCard6
            // 
            lblDealerCard6.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard6.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard6.Location = new Point(322, 52);
            lblDealerCard6.Name = "lblDealerCard6";
            lblDealerCard6.Size = new Size(56, 54);
            lblDealerCard6.TabIndex = 6;
            lblDealerCard6.Text = "?";
            lblDealerCard6.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard6.Visible = false;
            // 
            // lblDealerCard7
            // 
            lblDealerCard7.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard7.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard7.Location = new Point(12, 112);
            lblDealerCard7.Name = "lblDealerCard7";
            lblDealerCard7.Size = new Size(56, 54);
            lblDealerCard7.TabIndex = 7;
            lblDealerCard7.Text = "?";
            lblDealerCard7.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard7.Visible = false;
            // 
            // lblDealerCard8
            // 
            lblDealerCard8.BorderStyle = BorderStyle.FixedSingle;
            lblDealerCard8.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDealerCard8.Location = new Point(74, 112);
            lblDealerCard8.Name = "lblDealerCard8";
            lblDealerCard8.Size = new Size(56, 54);
            lblDealerCard8.TabIndex = 8;
            lblDealerCard8.Text = "?";
            lblDealerCard8.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerCard8.Visible = false;
            // 
            // grpPlayer
            // 
            grpPlayer.Controls.Add(lblPlayerTotal);
            grpPlayer.Controls.Add(lblPlayerCard1);
            grpPlayer.Controls.Add(lblPlayerCard2);
            grpPlayer.Controls.Add(lblPlayerCard3);
            grpPlayer.Controls.Add(lblPlayerCard4);
            grpPlayer.Controls.Add(lblPlayerCard5);
            grpPlayer.Controls.Add(lblPlayerCard6);
            grpPlayer.Controls.Add(lblPlayerCard7);
            grpPlayer.Controls.Add(lblPlayerCard8);
            grpPlayer.Location = new Point(452, 90);
            grpPlayer.Name = "grpPlayer";
            grpPlayer.Size = new Size(400, 300);
            grpPlayer.TabIndex = 2;
            grpPlayer.TabStop = false;
            grpPlayer.Text = "player";
            // 
            // lblPlayerTotal
            // 
            lblPlayerTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPlayerTotal.Location = new Point(12, 22);
            lblPlayerTotal.Name = "lblPlayerTotal";
            lblPlayerTotal.Size = new Size(376, 24);
            lblPlayerTotal.TabIndex = 0;
            lblPlayerTotal.Text = "player total: 0";
            lblPlayerTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPlayerCard1
            // 
            lblPlayerCard1.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard1.Location = new Point(12, 52);
            lblPlayerCard1.Name = "lblPlayerCard1";
            lblPlayerCard1.Size = new Size(56, 54);
            lblPlayerCard1.TabIndex = 1;
            lblPlayerCard1.Text = "?";
            lblPlayerCard1.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard1.Visible = false;
            // 
            // lblPlayerCard2
            // 
            lblPlayerCard2.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard2.Location = new Point(74, 52);
            lblPlayerCard2.Name = "lblPlayerCard2";
            lblPlayerCard2.Size = new Size(56, 54);
            lblPlayerCard2.TabIndex = 2;
            lblPlayerCard2.Text = "?";
            lblPlayerCard2.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard2.Visible = false;
            // 
            // lblPlayerCard3
            // 
            lblPlayerCard3.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard3.Location = new Point(136, 52);
            lblPlayerCard3.Name = "lblPlayerCard3";
            lblPlayerCard3.Size = new Size(56, 54);
            lblPlayerCard3.TabIndex = 3;
            lblPlayerCard3.Text = "?";
            lblPlayerCard3.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard3.Visible = false;
            // 
            // lblPlayerCard4
            // 
            lblPlayerCard4.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard4.Location = new Point(198, 52);
            lblPlayerCard4.Name = "lblPlayerCard4";
            lblPlayerCard4.Size = new Size(56, 54);
            lblPlayerCard4.TabIndex = 4;
            lblPlayerCard4.Text = "?";
            lblPlayerCard4.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard4.Visible = false;
            // 
            // lblPlayerCard5
            // 
            lblPlayerCard5.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard5.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard5.Location = new Point(260, 52);
            lblPlayerCard5.Name = "lblPlayerCard5";
            lblPlayerCard5.Size = new Size(56, 54);
            lblPlayerCard5.TabIndex = 5;
            lblPlayerCard5.Text = "?";
            lblPlayerCard5.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard5.Visible = false;
            // 
            // lblPlayerCard6
            // 
            lblPlayerCard6.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard6.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard6.Location = new Point(322, 52);
            lblPlayerCard6.Name = "lblPlayerCard6";
            lblPlayerCard6.Size = new Size(56, 54);
            lblPlayerCard6.TabIndex = 6;
            lblPlayerCard6.Text = "?";
            lblPlayerCard6.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard6.Visible = false;
            // 
            // lblPlayerCard7
            // 
            lblPlayerCard7.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard7.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard7.Location = new Point(12, 112);
            lblPlayerCard7.Name = "lblPlayerCard7";
            lblPlayerCard7.Size = new Size(56, 54);
            lblPlayerCard7.TabIndex = 7;
            lblPlayerCard7.Text = "?";
            lblPlayerCard7.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard7.Visible = false;
            // 
            // lblPlayerCard8
            // 
            lblPlayerCard8.BorderStyle = BorderStyle.FixedSingle;
            lblPlayerCard8.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPlayerCard8.Location = new Point(74, 112);
            lblPlayerCard8.Name = "lblPlayerCard8";
            lblPlayerCard8.Size = new Size(56, 54);
            lblPlayerCard8.TabIndex = 8;
            lblPlayerCard8.Text = "?";
            lblPlayerCard8.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCard8.Visible = false;
            // 
            // lblGameName_Blackjack
            // 
            lblGameName_Blackjack.Font = new Font("Script MT Bold", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblGameName_Blackjack.Location = new Point(13, 10);
            lblGameName_Blackjack.Name = "lblGameName_Blackjack";
            lblGameName_Blackjack.Size = new Size(898, 70);
            lblGameName_Blackjack.TabIndex = 1;
            lblGameName_Blackjack.Text = "Blackjack";
            lblGameName_Blackjack.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStay
            // 
            btnStay.Font = new Font("Segoe UI", 30F, FontStyle.Bold | FontStyle.Italic);
            btnStay.Location = new Point(612, 410);
            btnStay.Name = "btnStay";
            btnStay.Size = new Size(140, 80);
            btnStay.TabIndex = 1;
            btnStay.Enabled = false;
            btnStay.Text = "stay";
            btnStay.UseVisualStyleBackColor = true;
            btnStay.Click += btnStay_Click;
            // 
            // btnHit
            // 
            btnHit.Font = new Font("Segoe UI", 30F, FontStyle.Bold | FontStyle.Italic);
            btnHit.Location = new Point(452, 410);
            btnHit.Name = "btnHit";
            btnHit.Size = new Size(140, 80);
            btnHit.TabIndex = 0;
            btnHit.Enabled = false;
            btnHit.Text = "hit";
            btnHit.UseVisualStyleBackColor = true;
            btnHit.Click += btnHit_Click;
            // 
            // btnNewGame
            // 
            btnNewGame.Font = new Font("Segoe UI", 20F, FontStyle.Bold | FontStyle.Italic);
            btnNewGame.Location = new Point(24, 410);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(140, 80);
            btnNewGame.TabIndex = 3;
            btnNewGame.Text = "new game";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnExitGame
            // 
            btnExitGame.Font = new Font("Segoe UI", 20F, FontStyle.Bold | FontStyle.Italic);
            btnExitGame.Location = new Point(760, 410);
            btnExitGame.Name = "btnExitGame";
            btnExitGame.Size = new Size(140, 80);
            btnExitGame.TabIndex = 4;
            btnExitGame.Text = "exit game";
            btnExitGame.UseVisualStyleBackColor = true;
            btnExitGame.Click += btnExitGame_Click;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMessage.Location = new Point(24, 505);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(876, 45);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "press new game to deal";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblScore
            // 
            lblScore.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblScore.Location = new Point(24, 555);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(876, 30);
            lblScore.TabIndex = 6;
            lblScore.Text = "player wins: 0    dealer wins: 0    pushes: 0";
            lblScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmBlackjackGame_2026
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 620);
            Controls.Add(lblScore);
            Controls.Add(lblMessage);
            Controls.Add(btnExitGame);
            Controls.Add(btnNewGame);
            Controls.Add(btnHit);
            Controls.Add(btnStay);
            Controls.Add(grpPlayer);
            Controls.Add(lblGameName_Blackjack);
            Controls.Add(grpDealer);
            Name = "frmBlackjackGame_2026";
            Text = "Blackjack Game";
            Load += frmBlackjackGame_2026_Load;
            grpDealer.ResumeLayout(false);
            grpPlayer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDealer;
        private Label lblDealerTotal;
        private Label lblDealerCard1;
        private Label lblDealerCard2;
        private Label lblDealerCard3;
        private Label lblDealerCard4;
        private Label lblDealerCard5;
        private Label lblDealerCard6;
        private Label lblDealerCard7;
        private Label lblDealerCard8;
        private GroupBox grpPlayer;
        private Label lblPlayerTotal;
        private Label lblPlayerCard1;
        private Label lblPlayerCard2;
        private Label lblPlayerCard3;
        private Label lblPlayerCard4;
        private Label lblPlayerCard5;
        private Label lblPlayerCard6;
        private Label lblPlayerCard7;
        private Label lblPlayerCard8;
        private Label lblGameName_Blackjack;
        private Button btnHit;
        private Button btnStay;
        private Button btnNewGame;
        private Button btnExitGame;
        private Label lblMessage;
        private Label lblScore;
    }
}
