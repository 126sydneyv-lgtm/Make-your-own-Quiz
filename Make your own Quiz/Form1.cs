using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//Date created: 11/24/2025
//Date last modified: 12/2/2025
//Programmer: Sydney V.
//Program: Make your own Quiz
//Function: A quiz program that allows users to answer multiple choice questions and receive a score at the end.

namespace Make_your_own_Quiz
{
    public partial class Form1 : Form
    {
        // create stopwatch to track total time
        Stopwatch totalTime = new Stopwatch();
        // current question number
        int currentQuestion = 1;
        // user score
        int score = 0;
        public Form1()
        {
            InitializeComponent();
        }

        // starts quiz when button is pressed
        private void button1_Click(object sender, EventArgs e)
        {
            timer.Start();
            totalTime.Start();
            label1.Visible = false;
            startButton.Visible = false;
            questionLabel.Visible = true;

            radioButtonA.Visible = true;
            radioButtonB.Visible = true;
            radioButtonC.Visible = true;
            radioButtonD.Visible = true;
            enterButton.Visible = true;
            pictureBox1.Visible = true;
            ShowQuestion(1);
        }

        // checks answer and moves to next question when enter button is pressed
        private void enterButton_Click(object sender, EventArgs e)
        {
            CheckAnswer();
            if (currentQuestion < 6)
            {
                currentQuestion++;
                timer.Stop();
                ShowQuestion(currentQuestion);
                timer.Start();
            }
            else
            {
                timer.Stop();
                totalTime.Stop();
                questionLabel.Text = "Quiz Over! Your final score is: " + score + " out of 5." + "\n" + "total time: " + totalTime.Elapsed.Seconds + " seconds";
                radioButtonA.Visible = false;
                radioButtonB.Visible = false;
                radioButtonC.Visible = false;
                radioButtonD.Visible = false;
                enterButton.Visible = false;
            }


        }

        // moves to next question when timer ticks
        private void timer_Tick(object sender, EventArgs e)
        {
            // check answer before moving to next question
            CheckAnswer();

            if (currentQuestion < 6)
            {
                currentQuestion++;
                ShowQuestion(currentQuestion);
            }
            else
            {
                timer.Stop();
                questionLabel.Text = "Quiz Over! Your final score is: " + score + " out of 5.";
                radioButtonA.Visible = false;
                radioButtonB.Visible = false;
                radioButtonC.Visible = false;
                radioButtonD.Visible = false;
                enterButton.Visible = false;
            }
        }

        // displays question and possible answers based on question number
        private void ShowQuestion(int questionNumber)
        {
            switch (questionNumber)
            {
                case 1:
                    //display photo
                    pictureBox1.BackgroundImage = Properties.Resources.q1;
                    // display question
                    questionLabel.Text = "approximately how many frog species are there?";
                    //display possible answers

                    radioButtonA.Text = "6,160";
                    radioButtonB.Text = "2,700";
                    radioButtonC.Text = "4,810";
                    radioButtonD.Text = "7,670";
                    break;
                case 2:
                    pictureBox1.BackgroundImage = Properties.Resources.q2;

                    questionLabel.Text = "What is this frog called?";

                    radioButtonA.Text = "Turtle Frog";
                    radioButtonB.Text = "Shovel-headed Frog";
                    radioButtonC.Text = "Rain Frog";
                    radioButtonD.Text = "Purple Frog";
                    break;
                case 3:
                    pictureBox1.BackgroundImage = Properties.Resources.q3;

                    questionLabel.Text = "How high can frogs jump?";

                    radioButtonA.Text = "40 times their height";
                    radioButtonB.Text = "60 times their height";
                    radioButtonC.Text = "20 times their height";
                    radioButtonD.Text = "10 times their height";
                    break;
                case 4:
                    pictureBox1.BackgroundImage = Properties.Resources.q4;

                    questionLabel.Text = "What is the most poisonous frog species?";

                    radioButtonA.Text = "Golden Dart Frog";
                    radioButtonB.Text = "Waxy Monkey Frog";
                    radioButtonC.Text = "Purple Frog";
                    radioButtonD.Text = "Granular Poison Frog";
                    break;
                case 5:
                    pictureBox1.BackgroundImage = Properties.Resources.q5;

                    questionLabel.Text = "1 milligram of Golden Dart Frog poison can kill how many people?";

                    radioButtonA.Text = "1-5";
                    radioButtonB.Text = "5-10";
                    radioButtonC.Text = "10-20";
                    radioButtonD.Text = "20-25";
                    break;
                default:
                    break;
            }
        }

        // checks if the selected answer is correct and updates score
        private void CheckAnswer()
        {
            switch (currentQuestion)
            {
                case 1:
                    if (radioButtonC.Checked == true)
                    {
                        score++;
                    }
                    break;
                case 2:
                    if (radioButtonD.Checked == true)
                    {
                        score++;
                    }
                    break;
                case 3:
                    if (radioButtonC.Checked == true)
                    {
                        score++;
                    }
                    break;
                case 4:
                    if (radioButtonA.Checked == true)
                    {
                        score++;
                    }
                    break;
                case 5:
                    if (radioButtonC.Checked == true)
                    {
                        score++;
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
