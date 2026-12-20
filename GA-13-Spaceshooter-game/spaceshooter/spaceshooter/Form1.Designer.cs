namespace spaceshooter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.myPlayer = new System.Windows.Forms.PictureBox();
            this.myEnemy = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.hudPanel = new System.Windows.Forms.Panel();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLives = new System.Windows.Forms.Label();
            this.lblGameOver = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.myPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.myEnemy)).BeginInit();
            this.hudPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // myPlayer
            //
            this.myPlayer.BackColor = System.Drawing.Color.Transparent;
            this.myPlayer.Image = global::spaceshooter.Properties.Resources.Meshy_AI_;
            this.myPlayer.Location = new System.Drawing.Point(487, 412);
            this.myPlayer.Name = "myPlayer";
            this.myPlayer.Size = new System.Drawing.Size(103, 80);
            this.myPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.myPlayer.TabIndex = 0;
            this.myPlayer.TabStop = false;
            //
            // myEnemy
            //
            this.myEnemy.BackColor = System.Drawing.Color.Transparent;
            this.myEnemy.Image = global::spaceshooter.Properties.Resources.enemyimage;
            this.myEnemy.Location = new System.Drawing.Point(512, 38);
            this.myEnemy.Name = "myEnemy";
            this.myEnemy.Size = new System.Drawing.Size(54, 60);
            this.myEnemy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.myEnemy.TabIndex = 2;
            this.myEnemy.TabStop = false;
            //
            // timer1
            //
            this.timer1.Interval = 20;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // hudPanel
            //
            this.hudPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 36);
            this.hudPanel.Controls.Add(this.lblScore);
            this.hudPanel.Controls.Add(this.lblLives);
            this.hudPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.hudPanel.Name = "hudPanel";
            this.hudPanel.Size = new System.Drawing.Size(1078, 38);
            this.hudPanel.TabIndex = 1;
            //
            // lblScore
            //
            this.lblScore.AutoSize = false;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(16, 0);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(215, 38);
            this.lblScore.Text = "Score: 0";
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLives
            //
            this.lblLives.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblLives.AutoSize = false;
            this.lblLives.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLives.ForeColor = System.Drawing.Color.White;
            this.lblLives.Location = new System.Drawing.Point(862, 0);
            this.lblLives.Name = "lblLives";
            this.lblLives.Size = new System.Drawing.Size(200, 38);
            this.lblLives.Text = "Lives: 3";
            this.lblLives.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblGameOver
            //
            this.lblGameOver.AutoSize = false;
            this.lblGameOver.BackColor = System.Drawing.Color.FromArgb(16, 22, 36);
            this.lblGameOver.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGameOver.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblGameOver.ForeColor = System.Drawing.Color.White;
            this.lblGameOver.Location = new System.Drawing.Point(329, 128);
            this.lblGameOver.Name = "lblGameOver";
            this.lblGameOver.Size = new System.Drawing.Size(420, 250);
            this.lblGameOver.Text = "GAME OVER";
            this.lblGameOver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGameOver.Visible = false;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(10, 15, 28);
            this.BackgroundImage = global::spaceshooter.Properties.Resources.background1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1078, 506);
            this.Controls.Add(this.lblGameOver);
            this.Controls.Add(this.hudPanel);
            this.Controls.Add(this.myEnemy);
            this.Controls.Add(this.myPlayer);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Space Shooter";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.myPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.myEnemy)).EndInit();
            this.hudPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox myPlayer;
        private System.Windows.Forms.PictureBox myEnemy;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel hudPanel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblLives;
        private System.Windows.Forms.Label lblGameOver;
    }
}
