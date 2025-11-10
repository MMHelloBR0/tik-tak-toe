using System.Media;

namespace tik_tak_toe
{
    public partial class Form1 : Form
    {
        System.Media.SoundPlayer speedPlayer =
        new System.Media.SoundPlayer(Properties.Resources.Rain);

        public Form1()
        {
            InitializeComponent();
            speedPlayer.Play();
            SoundPlayer player = new SoundPlayer(Properties.Resources.Rain);
            player.Load();
            player.PlayLooping();
        }

        int counter1 = 0;
        int counter2 = 0;
        int counter3 = 0;
        int counter4 = 0;
        int counter5 = 0;
        int counter6 = 0;
        int counter7 = 0;
        int counter8 = 0;
        int counter9 = 0;

        bool xtur = true;

        int counter_x = 0;
        int counter_o = 0;

        int music_counter = 0;
        private void symbol()
        {

            if (counter1 == 0)
            {
                pictureBox1.Image = Properties.Resources.vit;
            }
            if (counter1 == 1)
            {
                pictureBox1.Image = Properties.Resources.X;
            }
            if (counter1 == 2)
            {
                pictureBox1.Image = Properties.Resources.O;
            }


            if (counter2 == 0)
            {
                pictureBox2.Image = Properties.Resources.vit;
            }
            if (counter2 == 1)
            {
                pictureBox2.Image = Properties.Resources.X;
            }
            if (counter2 == 2)
            {
                pictureBox2.Image = Properties.Resources.O;
            }


            if (counter3 == 0)
            {
                pictureBox3.Image = Properties.Resources.vit;
            }
            if (counter3 == 1)
            {
                pictureBox3.Image = Properties.Resources.X;
            }
            if (counter3 == 2)
            {
                pictureBox3.Image = Properties.Resources.O;
            }


            if (counter4 == 0)
            {
                pictureBox4.Image = Properties.Resources.vit;
            }
            if (counter4 == 1)
            {
                pictureBox4.Image = Properties.Resources.X;
            }
            if (counter4 == 2)
            {
                pictureBox4.Image = Properties.Resources.O;
            }


            if (counter5 == 0)
            {
                pictureBox5.Image = Properties.Resources.vit;
            }
            if (counter5 == 1)
            {
                pictureBox5.Image = Properties.Resources.X;
            }
            if (counter5 == 2)
            {
                pictureBox5.Image = Properties.Resources.O;
            }


            if (counter6 == 0)
            {
                pictureBox6.Image = Properties.Resources.vit;
            }
            if (counter6 == 1)
            {
                pictureBox6.Image = Properties.Resources.X;
            }
            if (counter6 == 2)
            {
                pictureBox6.Image = Properties.Resources.O;
            }

            if (counter7 == 0)
            {
                pictureBox7.Image = Properties.Resources.vit;
            }
            if (counter7 == 1)
            {
                pictureBox7.Image = Properties.Resources.X;
            }
            if (counter7 == 2)
            {
                pictureBox7.Image = Properties.Resources.O;
            }

            if (counter8 == 0)
            {
                pictureBox8.Image = Properties.Resources.vit;
            }
            if (counter8 == 1)
            {
                pictureBox8.Image = Properties.Resources.X;
            }
            if (counter8 == 2)
            {
                pictureBox8.Image = Properties.Resources.O;
            }

            if (counter9 == 0)
            {
                pictureBox9.Image = Properties.Resources.vit;
            }
            if (counter9 == 1)
            {
                pictureBox9.Image = Properties.Resources.X;
            }
            if (counter9 == 2)
            {
                pictureBox9.Image = Properties.Resources.O;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            reset();
            symbol();
        }
        private void reset()
        {
            counter1 = 0;
            counter2 = 0;
            counter3 = 0;
            counter4 = 0;
            counter5 = 0;
            counter6 = 0;
            counter7 = 0;
            counter8 = 0;
            counter9 = 0;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            if (counter1 == 0)
            {

                if (xtur)
                {
                    counter1 = 1;
                }
                else
                {
                    counter1 = 2;
                }
                xtur = !xtur;

                symbol();
                CheckWinner();

            }
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            if (counter4 == 0)
            {

                if (xtur)
                {
                    counter4 = 1;
                }
                else
                {
                    counter4 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }

        private void pictureBox8_Click_1(object sender, EventArgs e)
        {
            if (counter8 == 0)
            {

                if (xtur)
                {
                    counter8 = 1;
                }
                else
                {
                    counter8 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            if (counter2 == 0)
            {

                if (xtur)
                {
                    counter2 = 1;
                }
                else
                {
                    counter2 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            if (counter5 == 0)
            {

                if (xtur)
                {
                    counter5 = 1;
                }
                else
                {
                    counter5 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }

        }

        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            if (counter6 == 0)
            {
                if (xtur)
                {
                    counter6 = 1;
                }
                else
                {
                    counter6 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }

        private void pictureBox7_Click_1(object sender, EventArgs e)
        {
            if (counter7 == 0)
            {
                if (xtur)
                {
                    counter7 = 1;
                }
                else
                {
                    counter7 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            if (counter3 == 0)
            {

                if (xtur)
                {
                    counter3 = 1;
                }
                else
                {
                    counter3 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }

        private void pictureBox9_Click_1(object sender, EventArgs e)
        {
            if (counter9 == 0)
            {

                if (xtur)
                {
                    counter9 = 1;
                }
                else
                {
                    counter9 = 2;
                }
                xtur = !xtur;
                symbol();
                CheckWinner();
            }
        }
        private void CheckWinner()
        {
            if (IsXWinner())
            {
                counter_x++;
                label3.Text = counter_x.ToString();
                MessageBox.Show("X Winner!");
                reset();
                symbol();
                return;
            }
            else if (IsOWinner())
            {
                counter_o++;
                label4.Text = counter_o.ToString();
                MessageBox.Show("O Winner!");
                reset();
                symbol();
                return;
            }
            else if (IsTie())
            {
                MessageBox.Show("Tie!");
                reset();
                symbol();
                return;
            }
        }

        private bool IsXWinner()
        {
            return (counter1 == 1 && counter2 == 1 && counter3 == 1) ||
                   (counter4 == 1 && counter5 == 1 && counter6 == 1) ||
                   (counter7 == 1 && counter8 == 1 && counter9 == 1) ||
                   (counter1 == 1 && counter4 == 1 && counter7 == 1) ||
                   (counter2 == 1 && counter5 == 1 && counter8 == 1) ||
                   (counter3 == 1 && counter6 == 1 && counter9 == 1) ||
                   (counter1 == 1 && counter5 == 1 && counter9 == 1) ||
                   (counter3 == 1 && counter5 == 1 && counter7 == 1);
        }

        private bool IsOWinner()
        {
            return (counter1 == 2 && counter2 == 2 && counter3 == 2) ||
                   (counter4 == 2 && counter5 == 2 && counter6 == 2) ||
                   (counter7 == 2 && counter8 == 2 && counter9 == 2) ||
                   (counter1 == 2 && counter4 == 2 && counter7 == 2) ||
                   (counter2 == 2 && counter5 == 2 && counter8 == 2) ||
                   (counter3 == 2 && counter6 == 2 && counter9 == 2) ||
                   (counter1 == 2 && counter5 == 2 && counter9 == 2) ||
                   (counter3 == 2 && counter5 == 2 && counter7 == 2);
        }

        private bool IsTie()
        {
            return counter1 != 0 && counter2 != 0 && counter3 != 0 &&
                   counter4 != 0 && counter5 != 0 && counter6 != 0 &&
                   counter7 != 0 && counter8 != 0 && counter9 != 0 &&
                   !IsXWinner() && !IsOWinner();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            reset();
            symbol();
            counter_x = 0;
            counter_o = 0;
            if (counter_x == 0)
            {
                label3.Text = "";
            }
            if (counter_o == 0)
            {
                label4.Text = "";
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (music_counter == 0)
            {
                speedPlayer.Stop();
                pictureBox10.Image = Properties.Resources.ljud_of;
                music_counter = 1;
            }
            else
            {
                speedPlayer.PlayLooping();
                pictureBox10.Image = Properties.Resources.ljud_on;
                music_counter = 0;
            }
        }
    }
    
}
