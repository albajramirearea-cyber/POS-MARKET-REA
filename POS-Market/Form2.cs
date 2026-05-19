using System;
using System.Windows.Forms;

namespace POS_Market
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Ketu me vone do vendosim statistikat nga databaza
        }

        // BUTONI PRODUKTE
        private void btnProdukte_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Do hapet forma e Produkteve.");
        }

        // BUTONI STOK
        private void btnStok_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Do hapet forma e Stokut.");
        }

        // BUTONI SHITJE
        private void btnShitje_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Do hapet forma e Shitjeve.");
        }

        // BUTONI FATURA
        private void btnFatura_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Do hapet forma e Faturave.");
        }

        // BUTONI RAPORTE
        private void btnRaporte_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Do hapet forma e Raporteve.");
        }

        // BUTONI DIL
        private void btnDil_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "A je i sigurt qe deshiron te dalesh?",
                "Dil nga programi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // KETO EVENTE MOS I FSHI
        // Designer-i i kerkon keto metoda qe forma te hapet prape

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            btnProdukte_Click(sender, e);
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            btnStok_Click(sender, e);
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            btnShitje_Click(sender, e);
        }

        private void button1_Click_4(object sender, EventArgs e)
        {
            btnFatura_Click(sender, e);
        }

        private void button1_Click_5(object sender, EventArgs e)
        {
            btnRaporte_Click(sender, e);
        }
    }
}