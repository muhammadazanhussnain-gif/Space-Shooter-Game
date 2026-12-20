using EZInput;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace spaceshooter
{
    public partial class Form1 : Form
    {
        List<PictureBox> FireList = new List<PictureBox>();
        Random random = new Random();
        int score = 0;
        int lives = 3;
        int fireCounter = 0;

        SoundPlayer fireSound = new SoundPlayer(Application.StartupPath + @"\Sounds\Fire.wav");
        SoundPlayer hitSound = new SoundPlayer(Application.StartupPath + @"\Sounds\Hit.wav");
        SoundPlayer gameOverSound = new SoundPlayer(Application.StartupPath + @"\Sounds\GameOver.wav");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fireSound.Load();
            hitSound.Load();
            gameOverSound.Load();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Form.ActiveForm != this)
                return;

            // Player movement
            if (Keyboard.IsKeyPressed(Key.LeftArrow) && myPlayer.Left >= 8)
            {
                myPlayer.Left -= 10;
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow) && myPlayer.Right <= ClientSize.Width - 8)
            {
                myPlayer.Left += 10;
            }

            // Create bullet
            if (fireCounter > 0)
                fireCounter--;

            if (Keyboard.IsKeyPressed(Key.Space) && fireCounter == 0)
            {
                Image img = Properties.Resources.fireimage;
                PictureBox fire = new PictureBox();
                fire.Width = 22;
                fire.Height = 25;
                fire.BackColor = Color.Transparent;
                fire.Image = img;
                fire.SizeMode = PictureBoxSizeMode.StretchImage;
                fire.Left = myPlayer.Left + (myPlayer.Width / 2) - 8;
                fire.Top = myPlayer.Top - fire.Height;
                FireList.Add(fire);
                this.Controls.Add(fire);
                fireSound.Play();
                fireCounter = 8;
            }

            // Move bullets and check enemy hit
            foreach (PictureBox fire in FireList.ToList())
            {
                fire.Top -= 16;
                if (fire.Bottom <= hudPanel.Bottom)
                {
                    FireList.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
                else if (fire.Bounds.IntersectsWith(myEnemy.Bounds))
                {
                    FireList.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();

                    score += 10;
                    lblScore.Text = "Score: " + score;
                    hitSound.Play();
                    fireCounter = 10;

                    myEnemy.Top = hudPanel.Bottom;
                    myEnemy.Left = random.Next(0, ClientSize.Width - myEnemy.Width);
                    break;
                }
            }

            // Move enemy
            myEnemy.Top += 5;

            // Enemy hits player or reaches bottom
            if (myEnemy.Bounds.IntersectsWith(myPlayer.Bounds) || myEnemy.Top >= ClientSize.Height)
            {
                lives--;
                lblLives.Text = "Lives: " + lives;
                myEnemy.Top = hudPanel.Bottom;
                myEnemy.Left = random.Next(0, ClientSize.Width - myEnemy.Width);
            }

            // Game over
            if (lives == 0)
            {
                timer1.Stop();
                gameOverSound.Play();
                lblGameOver.Text = "GAME OVER\n\nFinal Score: " + score + "\n\nPress R to Restart";
                lblGameOver.Visible = true;
                lblGameOver.BringToFront();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R && lives == 0)
            {
                gameOverSound.Stop();
                foreach (PictureBox fire in FireList.ToList())
                {
                    FireList.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }

                score = 0;
                lives = 3;
                fireCounter = 0;
                lblScore.Text = "Score: " + score;
                lblLives.Text = "Lives: " + lives;
                lblGameOver.Visible = false;
                myPlayer.Left = (ClientSize.Width - myPlayer.Width) / 2;
                myEnemy.Top = hudPanel.Bottom;
                myEnemy.Left = random.Next(0, ClientSize.Width - myEnemy.Width);
                timer1.Start();
            }
        }
    }
}
