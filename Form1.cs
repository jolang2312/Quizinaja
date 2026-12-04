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
    public partial class Form1 : Form
    {
        private QuizinAjaEntities db = new QuizinAjaEntities();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
            checkBox1.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var user = db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);

            if (user == null)
            {
                MessageBox.Show("Username atau Password salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var f = new MainForm(user);
            f.FormClosed += (_, __) =>
            {
                textBox2.Clear();
                checkBox1.Checked = false;
                this.Show();
            };

            this.Hide();
            f.Show();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
  
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var f = new CreatAccForm(); 
            f.FormClosed += (_, __) =>
            {
                this.Show();
            };

            this.Hide();
            f.Show();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }


        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var v = new CreatAccForm();
            v.FormClosed += (_, __) =>
            {
                OnLoad(EventArgs.Empty);
                Show();
            };
            Hide();
            v.Show();
        }

        private void linkLabel2_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

            var v = new quizCode();
            v.FormClosed += (_, __) =>
            {
                OnLoad(EventArgs.Empty);
                Show();
            };
            Hide();
            v.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}