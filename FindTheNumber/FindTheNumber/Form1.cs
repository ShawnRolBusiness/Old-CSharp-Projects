using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FindTheNumber
{
    public partial class Form1 : Form
    {
        public int min = 0;
        public int max = 100;
        public int tries = 0;
        public int number;

        public void Reset ()
        {
            lbl_HigherOrLower.Text = "Reset!";
            tries = 0;
            Random rand = new Random();
            number = rand.Next(min, max += 1);
        }

        public Form1()
        {
            InitializeComponent();
            Reset();
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void btn_Guess_Click(object sender, EventArgs e)
        {


            tries++;
            lbl_Tries.Text = "Tries: " + tries;
            int guessed = Int32.Parse(txtbox_GuessNumber.Text);
            if (guessed < number)
            {
                lbl_HigherOrLower.Text = "Higher!";
            }

            else if (guessed > number)
            {
                lbl_HigherOrLower.Text = "Lower!";
            }

            else if (guessed == number)
            {
                lbl_HigherOrLower.Text = "Correct!";
            }
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            min = Int32.Parse(txtbox_min.Text);
            max = Int32.Parse(txtbox_max.Text);
            Reset();
        }
    }
}
