using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lesson6
{
    public partial class Form1 : Form
    {
        Boolean correct = false;
        double discounted;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double price = double.Parse(textBox1.Text);//inputs amount spent
            if (price < 10)
            {
                discounted = (0.9 * price);//calculates discounted price
            }
            if (price > 20) 
            {
                discounted = (0.8 * price);//calculates discounted price
            }
            MessageBox.Show(" " + discounted.ToString());//output results
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double width = double.Parse(textBox2.Text);//inputs room width
            double length = double.Parse(textBox3.Text);//inputs room length
            double depth = double.Parse(textBox4.Text);//inputs room depth
            double volume = width * length * depth;//determines room volume
            MessageBox.Show("Total volume of the room is " + volume.ToString() + "m³");//output results
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int num = int.Parse(textBox5.Text);//converts input to integer
            while (correct == false)//while answer is incorrect
            {
                if (num == 8)//if answer is correct
                {
                    MessageBox.Show("Well done");//outputs result
                    correct = true;//ends loop
                }
                if (num != 8)//if answer is incorrect
                {
                    MessageBox.Show("Try again");//outputs result
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "yes" && textBox7.Text == "yes")//if both monkeys are smiling
            {
                MessageBox.Show("It is not safe to enter the cage");//outputs warning
            }
            if (textBox6.Text == "yes" && textBox7.Text == "no")//if 1 monkey is smiling
            {
                MessageBox.Show("It is safe to enter the cage");//outputs safe
            }
            if (textBox6.Text == "no" && textBox7.Text == "yes")//if 1 monkey is smiling
            {
                MessageBox.Show("It is safe to enter the cage");//outputs safe
            }
            if (textBox6.Text == "no" && textBox7.Text == "no")//if both monkeys aren't smiling
            {
                MessageBox.Show("It is not safe to enter the cage");//outputs warning
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            String day = textBox8.Text;//inputs day of week
            int acorns = int.Parse(textBox9.Text);//converts string to integer
            if ((day == "Sunday" || day == "Saturday") && (acorns < 60 && acorns > 40))//if conditons are right
            {
                MessageBox.Show("Good Party");//outputs result
            }
            else if (day != "Sunday" || day != "Saturday" || acorns > 60 || acorns < 40)//if any conditons aren't right
            {
                MessageBox.Show("Terrible Party");//outputs result
            }
        }
    }
}
