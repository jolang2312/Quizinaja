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
    public partial class QuizReport : Form
    {
        private readonly User user;
        private readonly QuizinAjaEntities db = new QuizinAjaEntities();

        public QuizReport()
        {
            InitializeComponent();
        }

        public QuizReport(User user) : this()
        {
            this.user = user;
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count &&
                dataGridView1.Rows[e.RowIndex].DataBoundItem is Participant participant)
            {
                if (e.ColumnIndex == ColPersentage.Index)
                {
                    double correctAnswer = db.ParticipantAnswers
                        .Count(pa => pa.ParticipantID == participant.ID && pa.Answer == pa.Question.CorrectAnswer);
                    double totalQuestion = db.ParticipantAnswers
                        .Count(pa => pa.ParticipantID == participant.ID);
                    double persentage = totalQuestion > 0 ? (correctAnswer / totalQuestion * 100) : 0;

                    e.Value = $"{persentage:F1}%";
                }
                else if (e.ColumnIndex == timeCol.Index)
                {
                    var timeSpan = TimeSpan.FromSeconds(participant.TimeTaken);
                    e.Value = $"{timeSpan:hh\\:mm\\:ss}";
                }
            }
        }

        private void loadData()
        {
            try
            {
                if (comboBox1.SelectedValue == null || !(comboBox1.SelectedValue is int))
                {
                    label3.Text = "Average Time taken : 00:00:00";
                    label4.Text = "Average Correct percentage : 0%";
                    label5.Text = "Total Participant : 0";
                    participantBindingSource.DataSource = null;
                    return;
                }

                var selectedQuizId = (int)comboBox1.SelectedValue;
                var participants = db.Participants
                    .Where(p => p.QuizID == selectedQuizId)
                    .ToList();

                
                var avgTime = participants.Any()
                    ? participants.Average(p => p.TimeTaken)
                    : 0;
                var convertTimeSpan = TimeSpan.FromSeconds(avgTime);
                label3.Text = $"Average Time taken : {convertTimeSpan:hh\\:mm\\:ss}";

               
                var total = participants.Count;
                label5.Text = $"Total Participant : {total}";

               
                if (participants.Count > 0)
                {
                    var participantIds = participants.Select(p => p.ID).ToList();
                    var answers = db.ParticipantAnswers
                        .Where(pa => participantIds.Contains(pa.ParticipantID))
                        .ToList();

                    var participantPercentages = participants.Select(p =>
                    {
                        var pAnswers = answers.Where(a => a.ParticipantID == p.ID).ToList();
                        if (pAnswers.Count == 0) return 0.0;
                        int correct = pAnswers.Count(a => a.Answer == a.Question.CorrectAnswer);
                        return (double)correct / pAnswers.Count * 100;
                    }).ToList();

                    double avgPercentage = participantPercentages.Average();
                    label4.Text = $"Average Correct percentage : {avgPercentage:F1}%";
                }
                else
                {
                    label4.Text = "Average Correct percentage : 0%";
                }

               
                participantBindingSource.DataSource = participants;
            }
            catch { }
        }

        private void QuizReport_Load(object sender, EventArgs e)
        {
            
            if (DesignMode) return;

            var quizzes = user != null && db.Quizs.Any(q => q.UserID == user.ID)
                ? db.Quizs.Where(q => q.UserID == user.ID).ToList()
                : db.Quizs.ToList();

            quizBindingSource.DataSource = quizzes;
            loadData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            loadData();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
