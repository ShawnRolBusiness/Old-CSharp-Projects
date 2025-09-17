using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HigherOrLowerUsingForms
{


    public partial class Form1 : Form
    {
        public int num = 0;
        public int newNum = 1;
        public int points = 0;
        public int Highscore = 0;

        public void Reset()
        {
            points = 0;
            Rolling();
            num = newNum;

            lbl_Number.Text = Convert.ToString(num);
            lbl_Retry.Text = "Reset!";
        }
        public void Rolling()
        {
            Random randNum = new Random();
            newNum = randNum.Next(0, 10);
            lbl_Number.Text = Convert.ToString(num);
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Higher_Click(object sender, EventArgs e)
        {
            if (newNum > num)
            {
                points++;
                lbl_Points.Text = Convert.ToString(points);
                lbl_Text.Text = "Correct! the new number is now " + newNum;
                num = newNum;

                if (points > Highscore)
                {
                    Highscore = points;
                }

                Rolling();
            }

            else if (num > newNum)
            {
                lbl_Text.Text = "Incorrect! the number was " + newNum + ", and the last number was " + num;
                Reset();
            }

            else if (num == newNum)
            {
                lbl_Text.Text = "Same Numbers!";
                Rolling();
            }

            

            
        }

        private void btn_Lower_Click(object sender, EventArgs e)
        {
            if (num > newNum)
            {
                points++;
                lbl_Points.Text = Convert.ToString(points);
                lbl_Text.Text = "Correct! the new number is now " + newNum;
                num = newNum;

                if (points > Highscore)
                {
                    Highscore = points;
                }

                Rolling();
            }

            else if (newNum > num)
            {
                lbl_Text.Text = "Incorrect! the number was " + newNum + ", and the last number was " + num;
                Reset();
            }

            else if (num == newNum)
            {
                lbl_Text.Text = "Same Numbers!";
                Rolling();
            }

        }

        private void btn_Retry_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
