using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        double sayi1 = 0, sayi2 = 0;
        string islem = "";
        bool yeniIslem = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void RakamButon_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string rakam = btn.Text;
            if (label1.Text == "0" || yeniIslem)
            {
                label1.Text = rakam;
                yeniIslem = false;
            }
            else
            {
                label1.Text += rakam;
            }
        }

        private void IslemButon_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            sayi1 = double.Parse(label1.Text);
            islem = btn.Text;
            yeniIslem = true;
        }

        private void EsittirButon_Click(object sender, EventArgs e)
        {
            double sonuc = 0;
            sayi2 = double.Parse(label1.Text);  // Burada sayi2'yi alıyoruz
            switch (islem)
            {
                case "+":
                    sonuc = sayi1 + sayi2;
                    break;
                case "-":
                    sonuc = sayi1 - sayi2;
                    break;
                case "*":
                    sonuc = sayi1 * sayi2;
                    break;
                case "/":
                    if (sayi2 != 0)
                        sonuc = sayi1 / sayi2;
                    else
                    {
                        MessageBox.Show("Bir sayı sıfıra bölünemez!");
                        return;
                    }
                    break;
                default:
                    MessageBox.Show("Lütfen bir işlem seçin!");
                    return;
                    
            }
            label1.Text = sonuc.ToString();
            yeniIslem = true;
             
        }

        private void TemizleButon_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            sayi1 = 0;
            sayi2 = 0;
            islem = "";
            yeniIslem = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
