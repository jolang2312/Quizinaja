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
    public partial class MainForm : Form
    {
        private QuizinAjaEntities db;
        private readonly User user;

        public MainForm(User user)
        {
            InitializeComponent();
            this.user = user;

           
            dataGridView1.CellContentClick -= dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            dataGridView1.CellFormatting -= dataGridView1_CellFormating;
            dataGridView1.CellFormatting += dataGridView1_CellFormating;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (label2 != null)
            {
                label2.Text = user.FullName;
            }

            LoadData();
        }

        private void LoadData()
        {
            db = new QuizinAjaEntities();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = db.Quizs.Where(x => x.UserID == user.ID).ToList();

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col is DataGridViewButtonColumn btnCol)
                {
                    btnCol.UseColumnTextForButtonValue = true;
                    btnCol.Text = "Delete";
                }
            }
        }
        private void dataGridView1_CellFormating(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var col = dataGridView1.Columns[e.ColumnIndex];
                if (col.Name == "NumberOfQuestion" || col.HeaderText == "NumberOfQuestion" || col.DataPropertyName == "NumberOfQuestion")
                {
                    if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Quiz quiz)
                    {
                        int questionCount = quiz.Questions != null && quiz.Questions.Count > 0
                            ? quiz.Questions.Count
                            : db.Questions.Count(q => q.QuizID == quiz.ID);

                        e.Value = questionCount;
                        e.FormattingApplied = true;
                    }
                }
                if (col is DataGridViewButtonColumn || col.Name == "DelCol" || col.HeaderText == "Delete")
                {
                    e.Value = "Delete";
                    e.FormattingApplied = true;
                }
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var col = dataGridView1.Columns[e.ColumnIndex];
            bool isDeleteButton = col is DataGridViewButtonColumn
                || col.Name == "DelCol"
                || col.HeaderText == "Delete"
                || (DelCol != null && e.ColumnIndex == DelCol.Index);

            if (isDeleteButton)
            {
                if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Quiz quiz)
                {
                    DialogResult result = MessageBox.Show(
                        $"Apakah Anda yakin ingin menghapus kuis \"{quiz.Name}\"?",
                        "Konfirmasi Hapus",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            int quizId = quiz.ID;
                            var quizToDelete = db.Quizs.FirstOrDefault(x => x.ID == quizId);

                            if (quizToDelete != null)
                            {
                                
                                var participants = db.Participants.Where(p => p.QuizID == quizId).ToList();
                                foreach (var p in participants)
                                {
                                    var answers = db.ParticipantAnswers.Where(pa => pa.ParticipantID == p.ID).ToList();
                                    foreach (var a in answers)
                                    {
                                        db.ParticipantAnswers.Remove(a); 
                                    }
                                    db.Participants.Remove(p);
                                }
                                var questions = db.Questions.Where(q => q.QuizID == quizId).ToList();
                                foreach (var q in questions)
                                {
                                    db.Questions.Remove(q);
                                }
                                db.Quizs.Remove(quizToDelete);
                                db.SaveChanges();

                                MessageBox.Show("Kuis berhasil dihapus!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadData();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Gagal menghapus kuis: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var addQuizForm = new AddQuizForm(user);
            addQuizForm.FormClosed += (_, __) =>
            {
                LoadData();
                this.Show();
            };
            this.Hide();
            addQuizForm.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var reportForm = new QuizReport(user);
            reportForm.FormClosed += (_, __) =>
            {
                LoadData();
                this.Show();
            };
            this.Hide();
            reportForm.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

       
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}