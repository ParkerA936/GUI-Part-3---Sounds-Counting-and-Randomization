using GUI_Part_3___Sounds__Counting_and_Randomization.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_Part_3___Sounds__Counting_and_Randomization
{
    public partial class Form1 : Form
    {
        Random generator = new Random();
        SoundPlayer player;
        int dog = 0, cat = 1, pig = 2, randomSound, score = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            imgCat.Enabled = true;
            imgDog.Enabled = true;
            imgPig.Enabled = true;
            randomSound = generator.Next(3);
            if (randomSound == dog)
            {
                player = new SoundPlayer(Resources.woof);
            }
            else if (randomSound == cat)
            {
                player = new SoundPlayer(Resources.meow);
            }
            else if (randomSound == pig)
            { 
            player = new SoundPlayer(Resources.oink);
            }
            player.Play();
        }
        //hello
        private void imgCat_Click(object sender, EventArgs e)
        {
            if (randomSound == cat)
            {
                score++;
            }
            else
            {
                score--;
            }
            lblScore.Text = score.ToString();
            imgCat.Enabled = false;
            imgDog.Enabled = false;
            imgPig.Enabled = false;
        }

        private void imgDog_Click(object sender, EventArgs e)
        {
            if (randomSound == dog)
            {
                score++;
            }
            else
            {
                score--;
            }
            lblScore.Text = score.ToString();
            imgCat.Enabled = false;
            imgDog.Enabled = false;
            imgPig.Enabled = false;
        }

        private void imgPig_Click(object sender, EventArgs e)
        {
            if (randomSound == pig)
            {
                score++;
            }
            else
            {
                score--;
            }
            lblScore.Text = score.ToString();
            imgCat.Enabled = false;
            imgDog.Enabled = false;
            imgPig.Enabled = false;
        }
    }
}
