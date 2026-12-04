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
    public partial class quizForm : Form
    {
        private readonly QuizinAjaEntities db = new QuizinAjaEntities();
        private readonly Quiz quiz;
        private readonly string nickname;

        public quizForm()
        {
            InitializeComponent();
        }

        public quizForm(Quiz quiz, string nickname) : this()
        {
            this.nickname = nickname;
            this.quiz = quiz;
        }

        public List<QuizormUC> questions1 = new List<QuizormUC>();
        private int timeElepsed = 0;
        private int _currentIndex = 0;
        private int CurrentIndex
        {
            get => _currentIndex;
            set
            {
                if (value < 0 || value >= questions1.Count)
                    return;
                _currentIndex = value;
                if (panel2.Controls.Count > 0)
                {
                    panel2.Controls.Remove(panel2.Controls[0]);
                }
                var questionuc = questions1[value];
                panel2.Controls.Add(questionuc);

                for (int i = 0; i < questions1.Count; i++)
                {
                    if (questions1[i].IsAnswwer)
                    {
                        flowLayoutPanel1.Controls[i].BackColor = Color.LightGreen;
                    }
                }
                bool hasnotAnswered = true;
                foreach (var question in questions1)
                {
                    if (!question.IsAnswwer)
                    {
                        hasnotAnswered = false;
                        break;
                    }
                }
                if (hasnotAnswered)
                {
                    button2.Text = "submit";
                }
            }
        }


        private void QuizForm_Load(object sender, EventArgs e)
        {
            label1.Text = nickname;
            if (quiz == null || quiz.Questions == null)
                return;

            foreach (var question in quiz.Questions)
            {
                questions1.Add(new QuizormUC(question));
            }

            int questionCount = quiz.Questions.Count;
            CurrentIndex = 0;

            for (int i = 0; i < questionCount; i++)
            {
                var button = new Button();
                int index = i;
                button.Click += (_, __) =>
                {
                    CurrentIndex = index;
                };
                button.Text = (i + 1).ToString();
                button.Size = new Size(50, 50);

                flowLayoutPanel1.Controls.Add(button);
            }
            timer1.Start();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            CurrentIndex--;
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (button2.Text == "submit")
            {
                var participant = new Participant()
                {
                    ParticipationDate = DateTime.Now,
                    ParticipantNickname = nickname,
                    TimeTaken = timeElepsed,
                    QuizID = quiz.ID
                };
                db.Participants.Add(participant);

                foreach (var ucc in questions1)
                {
                    var newparticipanAnswer = new ParticipantAnswer
                    {
                        Participant = participant,
                        QuestionID = ucc.QuestionId,
                        Answer = ucc.Answer
                    };
                    db.ParticipantAnswers.Add(newparticipanAnswer);
                }
                db.SaveChanges();
                timer1.Stop();
                MessageBox.Show("Quiz berhasil dikirim!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            CurrentIndex++;
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            timeElepsed++;
            var time = TimeSpan.FromSeconds(timeElepsed);
            label2.Text = $"time elapsed" + time;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
