using System;
using System.Drawing;
using System.Windows.Forms;
using collection = System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace morpionV1
{
    public partial class Form1 : Form
    {
        private readonly Button[,] boardButtons = new Button[3, 3];
        private char currentPlayer = 'X';
        private bool gameOver = false;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Map Designer buttons to board positions
            boardButtons[0, 0] = p1;
            boardButtons[0, 1] = p2;
            boardButtons[0, 2] = p3;
            boardButtons[1, 0] = p4;
            boardButtons[1, 1] = p5;
            boardButtons[1, 2] = p6;
            boardButtons[2, 0] = p7;
            boardButtons[2, 1] = p8;
            boardButtons[2, 2] = p9;

            // Attach click handlers for board buttons
            foreach (var b in boardButtons)
            {
                b.Font = new Font(b.Font.FontFamily, 36, FontStyle.Bold);
                b.Click += BoardButton_Click;
                b.Text = string.Empty;
            }

            // Use label1 as status label and button1 as reset
            label1.Text = "Joueur: X";
            button1.Click += ResetButton_Click;
        }

        private void BoardButton_Click(object sender, EventArgs e)
        {
            if (gameOver) return;
            if (sender is not Button b) return;
            if (!string.IsNullOrEmpty(b.Text)) return;

            b.Text = currentPlayer.ToString();

            var win = GetWinningLine(currentPlayer);
            if (win != null)
            {
                // Highlight winning buttons
                foreach (var (r, c) in win)
                {
                    boardButtons[r, c].BackColor = Color.LightGreen;
                }
                label1.Text = $"Gagné: {currentPlayer}";
                gameOver = true;
                DisableBoard();
                return;
            }


            if (IsBoardFull())
            {
                label1.Text = "Match nul";
                gameOver = true;
                return;
            }

            // Switch player
            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
            label1.Text = $"Joueur: {currentPlayer}";
        }

        private (int r, int c)[]? GetWinningLine(char player)
        {
            string p = player.ToString();

            // Rows
            for (int r = 0; r < 3; r++)
            {
                if (boardButtons[r,0].Text == p && boardButtons[r,1].Text == p && boardButtons[r,2].Text == p)
                    return new[] { (r, 0), (r, 1), (r, 2) };
            }

            // Columns
            for (int c = 0; c < 3; c++)
            {
                if (boardButtons[0,c].Text == p && boardButtons[1,c].Text == p && boardButtons[2,c].Text == p)
                    return new[] { (0, c), (1, c), (2, c) };
            }

            // Diagonals
            if (boardButtons[0,0].Text == p && boardButtons[1,1].Text == p && boardButtons[2,2].Text == p)
                return new[] { (0, 0), (1, 1), (2, 2) };
            if (boardButtons[0,2].Text == p && boardButtons[1,1].Text == p && boardButtons[2,0].Text == p)
                return new[] { (0, 2), (1, 1), (2, 0) };

            return null;
        }

        private bool IsBoardFull()
        {
            foreach (var b in boardButtons)
            {
                if (string.IsNullOrEmpty(b.Text)) return false;
            }
            return true;
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    boardButtons[r, c].Text = string.Empty;

            currentPlayer = 'X';
            gameOver = false;
            label1.Text = "Joueur: X";
            // Reset visuals and enable
            foreach (var b in boardButtons)
            {
                b.BackColor = SystemColors.Control;
                b.Enabled = true;
            }
        }

        private void DisableBoard()
        {
            foreach (var b in boardButtons)
            {
                b.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
