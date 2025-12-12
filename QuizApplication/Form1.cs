using QuizApplication.Repositories;
namespace QuizApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            for(int i=0;i<StudentsRepo.students.Count;i++)
            {
                if (StudentsRepo.students.ElementAt(i).username==textBox1.Text && StudentsRepo.students.ElementAt(i).password==textBox2.Text)
                {
                    Form2 form2= new Form2();
                    form2.Show();
                    return;
                }
            }
            MessageBox.Show("Invalid Username or Password!\nPlease try again.", "Invalid Credentials");
            return;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
using QuizApplication.Repositories;
namespace QuizApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            for(int i=0;i<StudentsRepo.students.Count;i++)
            {
                if (StudentsRepo.students.ElementAt(i).username==textBox1.Text && StudentsRepo.students.ElementAt(i).password==textBox2.Text)
                {
                    Form2 form2= new Form2();
                    form2.Show();
                    return;
                }
            }
            MessageBox.Show("Invalid Username or Password!\nPlease try again.", "Invalid Credentials");
            return;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
