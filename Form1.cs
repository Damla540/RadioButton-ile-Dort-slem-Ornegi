using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RadioButton_ile_Dort_İslem_Ornegi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double sayi1, sayi2, sonuc;
            sayi1 = Convert.ToDouble(txtSayi1.Text);
            sayi2 = Convert.ToDouble(txtSayi2.Text);
            if (rbTopla.Checked == true)
            {
                sonuc = sayi1 + sayi2;
            }
            else if (rbCikar.Checked == true)
            {
                sonuc = sayi1 - sayi2;
            }
            else if (rbCarp.Checked == true)
            {
                sonuc = sayi1 * sayi2;
            }
            else 
            {
                sonuc = sayi1 / sayi2;
            }
            lblSonuc.Text = "Sonuç: " + sonuc.ToString();
        }
    }
}
