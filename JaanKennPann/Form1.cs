using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JaanKennPann
{
    public partial class Form1 : Form
    {

        string computerChoice;
        string playerChoice;
        Random rand = new Random();
        string[] choices = { "R", "P", "S", "P", "S", "R" };
        int playerScore = 0;
        int computerScore = 0;
        string draw;


        public Form1()
        {
            InitializeComponent();
        }

        private void makeChoiceEvent(object sender, EventArgs e)
        {
            Button tempButton = sender as Button;
            playerChoice = (string)tempButton.Tag;

            int i = rand.Next(0, choices.Length);
            computerChoice = choices[i];

            labelCPUchoice.Text = UpdateTextAndImage(computerChoice, CPU_PIC);
            labelPLAYERchoice.Text = UpdateTextAndImage(playerChoice, PLAYER_PIC);

            CheckGame();
        }

        private string UpdateTextAndImage(string text, PictureBox pic)
        {
            string word = null;

            switch (text)
            {
                case "R":
                    pic.Image = Properties.Resources.ROCK;
                    word = "Rock";
                    break;
                case "P":
                    pic.Image = Properties.Resources.PAPER;
                    word = "Paper";
                    break;
                case "S":
                    pic.Image = Properties.Resources.SCISSORS;
                    word = "Scissors";
                    break;
            }
            return word;

        }

        private void CheckGame()
        {

            if(computerChoice == playerChoice)
            {
                draw = " Draw!";
            }
            else if (playerChoice == "P" && computerChoice == "R" 
                || playerChoice == "R" && computerChoice == "S" 
                || playerChoice == "S" && computerChoice == "P")
            {
                playerScore++;
                draw = null;
            }
            else
            {
                computerScore++;
                draw = null;
            }
            PLAYERscore.Text = "Players Score: " + playerScore + Environment.NewLine + draw;
            CPUscore.Text = "CPUs Score: " + computerScore + Environment.NewLine + draw;
        }
    }
}
