using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void b1_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "1";
        }

        private void b2_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "2";
        }

        private void b3_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "3";
        }

        private void b4_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "4";
        }

        private void b5_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "5";
        }

        private void b6_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "6";
        }

        private void b7_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "7";
        }

        private void b8_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "8";
        }

        private void b9_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "9";
        }

        private void b0_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "0";
        }

        private void division_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "/";
        }

        private void multiplying_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "*";
        }

        private void minus_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "-";
        }

        private void plus_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text + "+";
        }

        private void equal_Click(object sender, EventArgs e)
        {
            if (Input.Text.Contains("/")) {
                string[] s = Input.Text.Split('/');
                int x = Convert.ToInt32(s[0]);
                int y = Convert.ToInt32(s[1]);

                int z = x / y;
                Input.Text = z.ToString();
            }

            else if (Input.Text.Contains("*"))
            {
                string[] s = Input.Text.Split('*');
                int x = Convert.ToInt32(s[0]);
                int y = Convert.ToInt32(s[1]);

                int z = x * y;
                Input.Text = z.ToString();
            }

            else if (Input.Text.Contains("-"))
            {
                string[] s = Input.Text.Split('-');
                int x = Convert.ToInt32(s[0]);
                int y = Convert.ToInt32(s[1]);

                int z = x - y;
                Input.Text = z.ToString();
            }

            else if (Input.Text.Contains("+"))
            {
                string[] s = Input.Text.Split('+');
                int x = Convert.ToInt32(s[0]);
                int y = Convert.ToInt32(s[1]);

                int z = x + y;
                Input.Text = z.ToString();
            }
        }
    }
}
