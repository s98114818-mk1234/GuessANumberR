using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuessANumberR
{
    public partial class GuessANumber : Form
    {
        static Random rnd = new Random();
        int rndNum = rnd.Next(0, 10);
        int Guesses = 0;
        public GuessANumber()
        {
            InitializeComponent();
            Text.Focus();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
                int guess = int.Parse(Text.Text);
                if (guess == rndNum)
                {
                    MessageBox.Show("Correct");
                    rtxtLog.BackColor = Color.Green;
                    rndNum = rnd.Next(0, 10);
                }
                else if (guess < rndNum)
                {
                    MessageBox.Show("the number is higher");
                    rtxtLog.BackColor = Color.Coral;
                    Guesses++;
                    rtxtLog.AppendText($"your guess is  {guess} \n");
                    Console.WriteLine();
                }
                else
                {
                    MessageBox.Show("the number is lower");
                    rtxtLog.BackColor = Color.Coral;
                    Guesses++;
                    rtxtLog.AppendText($"your guess is  {guess} \n");
                }
                Text.Text = "";
                Text.Focus();
        }
    }
}
