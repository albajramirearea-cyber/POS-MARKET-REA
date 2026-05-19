using System;
using System.Windows.Forms;

namespace POS_Market
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            textBox2.UseSystemPasswordChar = true;

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Administrator");
            comboBox1.Items.Add("Shites");
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            this.AcceptButton = button1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string roli = comboBox1.Text;

            if (username == "")
            {
                MessageBox.Show("Shkruaj username.");
                textBox1.Focus();
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Shkruaj password.");
                textBox2.Focus();
                return;
            }

            bool loginSukses = false;

            if (roli == "Administrator")
            {
                if (username == "Reada" && password == "Reada12!")
                {
                    loginSukses = true;
                }
            }
            else if (roli == "Shites")
            {
                if ((username == "admin1" || username == "admin2" || username == "admin3") && password == "Shites123")
                {
                    loginSukses = true;
                }
            }

            if (loginSukses)
            {
                MessageBox.Show("U fute me sukses si " + roli + ".");

                Form2 dashboard = new Form2();
                dashboard.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Username, password ose roli eshte gabim.");
                textBox2.Clear();
                textBox2.Focus();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}