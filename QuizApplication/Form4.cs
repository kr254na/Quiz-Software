using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizApplication.Models;

namespace QuizApplication
{
    public partial class Form4 : Form
    {
        int correct, wrong, skipped;
        public Form4(int correct,int wrong,int skipped)
        {
            this.correct = correct;
            this.wrong = wrong;
            this.skipped = skipped;
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            label7.Text = (5-skipped).ToString();
            label8.Text = (skipped).ToString();
            label9.Text = (correct).ToString();
            label10.Text = (wrong).ToString();
            double percentage = (correct * 100) / 5;
            label11.Text = ((correct*100)/5).ToString()+"%";
            if(percentage>=40)
            {
                label12.Text = "Congratulations! You have passed the test";
            }
            else
            {
                label12.Text = "Failed! Better luck next time";
            }
        }
    }
}
