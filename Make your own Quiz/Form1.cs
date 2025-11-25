using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Make_your_own_Quiz
{
    public partial class Form1 : Form
    {
        Stopwatch stopwatch = new Stopwatch();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            stopwatch.Start();
            label1.Visible = false;
            startButton.Visible = false;
            questionLabel.Visible = true;

            if (stopwatch.ElapsedMilliseconds < 10000)
                Question1();
            else if (stopwatch.ElapsedMilliseconds < 20000)
                Question2();
            else if (stopwatch.ElapsedMilliseconds < 30000)
                Question3();
            else if (stopwatch.ElapsedMilliseconds < 40000)
                Question4();
            else if (stopwatch.ElapsedMilliseconds < 50000)
                Question5();
        }

        private void Question1()
        {
            // display question
            questionLabel.Text = "approximately how many frog species are there?";
            //display possible answers
            radioButtonA.Visible = true;
            radioButtonB.Visible = true;
            radioButtonC.Visible = true;
            radioButtonD.Visible = true;
            radioButtonA.Text = "6,160";
            radioButtonB.Text = "2,700";
            radioButtonC.Text = "4,810";
            radioButtonD.Text = "7,670";
        }
        private void Question2()
        {
            questionLabel.Text = "What is this frog called?";

            radioButtonA.Text = "Turtle Frog";
            radioButtonB.Text = "Shovel-headed Frog";
            radioButtonC.Text = "Rain Frog";
            radioButtonD.Text = "Purple Frog";
        }
        private void Question3()
        {
            questionLabel.Text = "";

            radioButtonA.Text = "";
            radioButtonB.Text = "";
            radioButtonC.Text = "";
            radioButtonD.Text = "";
        }
        private void Question4()
        {
            questionLabel.Text = "What is the most poisonous frog species?";

            radioButtonA.Text = "Golden Dart Frog";
            radioButtonB.Text = "Waxy Monkey Frog";
            radioButtonC.Text = "Purple Frog";
            radioButtonD.Text = "Granular Poison Frog";
        }
        private void Question5()
        {
            questionLabel.Text = "1 milligram of Golden Dart Frog poison can kill how many people?";

            radioButtonA.Text = "1-5";
            radioButtonB.Text = "5-10";
            radioButtonC.Text = "10-20";
            radioButtonD.Text = "20-25";
        }
    }
}
