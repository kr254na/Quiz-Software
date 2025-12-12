using QuizApplication.Models;
using QuizApplication.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class Form2 : Form
    {
        private List<Question> questions;
        public Form2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String language = comboBox1.Text;
            String level = comboBox2.Text;
            questions = QuestionsRepo.GetRandomQuestions(language, level);
            Form3 form3 = new Form3(questions);
            //form3.MdiParent = this;
            form3.ShowDialog();

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
