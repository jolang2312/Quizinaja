using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizinAja
{
    public partial class quizCode : Form
    {

        private QuizinAjaEntities db = new QuizinAjaEntities();
        public quizCode()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var quiz = db.Quizs.FirstOrDefault(x => x.Code == textBox1.Text);
            if (quiz == null)
            {
                MessageBox.Show("kode tidak ada yang valid");
                return;
            }
            string nickname =textBox2.Text;
            if(nickname.Length < 3)
            {
                MessageBox.Show("nama  tidak boleh lebih kecil dari 3");
                return;
            }

            var f = new quizForm(quiz, nickname);
            f.FormClosed += (_, __) => Show();
            Hide();
            f.Show(); 
        }

        private void quizCode_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
