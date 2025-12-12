using QuizApplication.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class Form3 : Form
    {
        private int correct, skipped, wrong;
        List<Question> questions;
        int counter;
        public Form3(List<Question> questions)
        {
            this.questions = questions;
            correct = 0;
            skipped = 0;
            wrong = 0;
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            counter = 1;
            groupBox1.Text = "Question" + counter;
            label1.Text = questions[counter - 1].Title;
            radioButton1.Text = questions[counter - 1].Option1;
            radioButton2.Text = questions[counter - 1].Option2;
            radioButton3.Text = questions[counter - 1].Option3;
            radioButton4.Text = questions[counter - 1].Option4;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == false && radioButton2.Checked == false && radioButton3.Checked == false && radioButton4.Checked == false)
                skipped += 1;
            else if (radioButton1.Text == questions[counter - 1].CorrectOption && radioButton1.Checked == true)
                correct += 1;
            else if (radioButton2.Text == questions[counter - 1].CorrectOption && radioButton2.Checked == true)
                correct += 1;
            else if (radioButton3.Text == questions[counter - 1].CorrectOption && radioButton3.Checked == true)
                correct += 1;
            else if (radioButton4.Text == questions[counter - 1].CorrectOption && radioButton4.Checked == true)
                correct += 1;
            else
                wrong += 1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            radioButton3.Enabled = true;
            radioButton4.Enabled = true;
            if (counter == 5)
            {
                Form4 form4 = new Form4(correct, wrong, skipped);
                form4.Show();
                //form4.MdiParent = this;
                return;
            }
            counter++;
            groupBox1.Text = "Question" + counter;
            label1.Text = questions[counter - 1].Title;
            radioButton1.Text = questions[counter - 1].Option1;
            radioButton2.Text = questions[counter - 1].Option2;
            radioButton3.Text = questions[counter - 1].Option3;
            radioButton4.Text = questions[counter - 1].Option4;

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            radioButton2.Enabled = false;
            radioButton3.Enabled = false;
            radioButton4.Enabled = false;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.Enabled = false;
            radioButton3.Enabled = false;
            radioButton4.Enabled = false;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            radioButton4.Enabled = false;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            radioButton3.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
