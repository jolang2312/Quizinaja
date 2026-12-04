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
    public partial class CreatAccForm : Form
    {
        private QuizinAjaEntities db = new QuizinAjaEntities();
        public CreatAccForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || 
                string.IsNullOrEmpty(textBox2.Text)||
                string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("isi dengan benar!");
                return;
            }

            if (db.Users.Any(x => x.Username == textBox1.Text))
            {
                MessageBox.Show("ussername sudah ada");
                return;
            }
            if (textBox3.Text.Length < 4)
            {
                MessageBox.Show("password minimal 3 karakter");
                return;
            }
            if ( textBox3.Text != textBox4.Text)
            {
                MessageBox.Show("password tidak sama");
                return;
            }
            string username = textBox1.Text;
            string password = textBox2.Text;
            
            
        }

        private void CreatAccForm_Load(object sender, EventArgs e)
        {
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           Close();
        }
    }
}
