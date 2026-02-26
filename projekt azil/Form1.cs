using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projekt_azil
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmUnosZivotinje fr2 = new frmUnosZivotinje();
            fr2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmPregledZivotinja fr3 = new frmPregledZivotinja();
            fr3.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmFiltriranje fr4 = new frmFiltriranje();
            fr4.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmUdomi fr5 = new frmUdomi();
            fr5.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmStatistika fr6 = new frmStatistika();
            fr6.Show();
        }
    }
}
