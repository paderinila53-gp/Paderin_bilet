using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Klients klin = new Klients();
            klin.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Agent ag = new Agent();
            ag.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Sdelki sd = new Sdelki();
            sd.Show();
            this.Hide();
        }
    }
}
