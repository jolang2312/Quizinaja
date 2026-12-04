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
    public partial class QuizormUC : UserControl
    {
        private readonly Question questionUC;

        public event EventHandler AnswerChanged;

        public bool IsAnswwer => radioButton1.Checked || radioButton2.Checked || radioButton3.Checked || radioButton4.Checked;
        public bool IsAnswer => IsAnswwer;

        public string Answer
        {
            get
            {
                if (radioButton1.Checked)
                    return radioButton1.Text;
                if (radioButton2.Checked)
                    return radioButton2.Text;
                if (radioButton3.Checked)
                    return radioButton3.Text;
                if (radioButton4.Checked)
                    return radioButton4.Text;

                return "";
            }
        }

        public int QuestionId => questionUC != null ? questionUC.ID : 0;

        public QuizormUC()
        {
            InitializeComponent();

            radioButton1.CheckedChanged += RadioButton_CheckedChanged;
            radioButton2.CheckedChanged += RadioButton_CheckedChanged;
            radioButton3.CheckedChanged += RadioButton_CheckedChanged;
            radioButton4.CheckedChanged += RadioButton_CheckedChanged;
        }

        public QuizormUC(Question questionUC) : this()
        {
            this.questionUC = questionUC;
            LoadQuestionData();
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                AnswerChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void LoadQuestionData() 
        {
            if (questionUC == null) return;

            label1.Text = questionUC.Question1;
            radioButton1.Text = questionUC.OptionA;
            radioButton2.Text = questionUC.OptionB;
            radioButton3.Text = questionUC.OptionC;
            radioButton4.Text = questionUC.OptionD;
        }

        private void QuizormUC_Load(object sender, EventArgs e)
        {
            LoadQuestionData();
        }
    }
}
