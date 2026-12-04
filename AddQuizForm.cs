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
    public partial class AddQuizForm : Form
    {
        private readonly User user;
        private QuizinAjaEntities db = new QuizinAjaEntities();
        private BindingList<Question> questions = new BindingList<Question>();

        public AddQuizForm(User user)
        {
            InitializeComponent();
            this.user = user;
        }
        
        private void AddQuizForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = questions;
            if (dataGridView1.Columns["ID"] != null)
                dataGridView1.Columns["ID"].Visible = false;

            if (dataGridView1.Columns["QuizID"] != null)
                dataGridView1.Columns["QuizID"].Visible = false;

            UpdateQuestionNumbers();
        }
        private bool ProcessAddQuestion()
        {
            string questionText = richTextBox2.Text.Trim();
            string optA = textBox3.Text.Trim();
            string optB = textBox4.Text.Trim();
            string optC = textBox5.Text.Trim();
            string optD = textBox6.Text.Trim();

            if (string.IsNullOrWhiteSpace(questionText))
            {
                MessageBox.Show("Pertanyaan tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(optA) || string.IsNullOrWhiteSpace(optB) ||
                string.IsNullOrWhiteSpace(optC) || string.IsNullOrWhiteSpace(optD))
            {
                MessageBox.Show("Semua pilihan jawaban (Option 1 - 4) harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked && !radioButton4.Checked)
            {
                MessageBox.Show("Silakan pilih salah satu jawaban yang benar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            string correctAnswer = "";
            if (radioButton1.Checked) correctAnswer = optA;
            else if (radioButton2.Checked) correctAnswer = optB;
            else if (radioButton3.Checked) correctAnswer = optC;
            else if (radioButton4.Checked) correctAnswer = optD;

            questions.Add(new Question()
            {
                Question1 = questionText,
                OptionA = optA,
                OptionB = optB,
                OptionC = optC,
                OptionD = optD,
                CorrectAnswer = correctAnswer
            });

            UpdateQuestionNumbers();
            ClearQuestionInputs();
            return true;
        }

        private void ClearQuestionInputs()
        {
            richTextBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
        }

        private void UpdateQuestionNumbers()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow) continue;

                if (dataGridView1.Columns.Contains("No"))
                {
                    dataGridView1.Rows[i].Cells["No"].Value = i + 1;
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ProcessAddQuestion();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProcessAddQuestion();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ProcessAddQuestion();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string quizName = textBox1.Text.Trim();
            string quizCode = textBox2.Text.Trim();
            string desc = richTextBox1.Text.Trim();


            if (string.IsNullOrWhiteSpace(quizName))
            {
                MessageBox.Show("Quiz Name tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(desc))
            {
                MessageBox.Show("Quiz Description tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool isValidCode = !string.IsNullOrWhiteSpace(quizCode)
                && quizCode.All(c => (c >= 'A' && c <= 'Z') || char.IsDigit(c))
                && quizCode.Any(c => c >= 'A' && c <= 'Z')
                && quizCode.Any(char.IsDigit);

            if (!isValidCode)
            {
                MessageBox.Show("Quiz Code hanya boleh berupa kombinasi huruf kapital dan angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (db.Quizs.Any(x => x.Code == quizCode))
            {
                MessageBox.Show("Quiz Code sudah digunakan! Gunakan kode lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (questions.Count == 0 && !string.IsNullOrWhiteSpace(richTextBox2.Text))
            {
                bool success = ProcessAddQuestion();
                if (!success) return;
            }
            if (questions.Count < 1)
            {
                MessageBox.Show("Kuis harus memiliki minimal 1 pertanyaan! Silakan isi pertanyaan dan pilihan jawabannya terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var q = new Quiz()
                {
                    Name = quizName,
                    Code = quizCode,
                    Description = desc,
                    CreatedAt = DateTime.Now,
                    UserID = user.ID
                };

                db.Quizs.Add(q);
                db.SaveChanges(); 
                foreach (var quest in questions)
                {
                    quest.QuizID = q.ID;
                    db.Questions.Add(quest);
                }
                db.SaveChanges(); 

                MessageBox.Show("Quiz berhasil disimpan!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan kuis ke database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (DelCol != null && e.ColumnIndex == DelCol.Index)
            {
                if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Question question)
                {
                    questions.Remove(question);
                    UpdateQuestionNumbers();
                }
            }
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
    }
}