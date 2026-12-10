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
            lblGameName_Blackjack = new Label();
            grpPlayer = new GroupBox();
            lblPlayerTotal = new Label();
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
            // grpPlayer
            // 
            grpPlayer.Controls.Add(lblPlayerTotal);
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
            // btnStay
            // 
            btnStay.Font = new Font("Segoe UI", 30F, FontStyle.Bold | FontStyle.Italic);
            btnStay.Location = new Point(612, 410);
            btnStay.Name = "btnStay";
            btnStay.Size = new Size(140, 80);
            btnStay.TabIndex = 1;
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
        private Label lblGameName_Blackjack;
        private GroupBox grpPlayer;
        private Button btnHit;
        private Button btnStay;
        private Button btnNewGame;
        private Button btnExitGame;
        private Label lblDealerTotal;
        private Label lblPlayerTotal;
        private Label lblMessage;
        private Label lblScore;
    }
}
