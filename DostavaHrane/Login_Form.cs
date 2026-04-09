using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DostavaHrane
{
    public partial class Login_Form : Form
    {
        // Sem si pridaj svoje ovládacie prvky v Designeri:
        // - button1 (Customer)
        // - button2 (Restaurant)  
        // - button3 (Courier)

        public Login_Form()
        {
            InitializeComponent(); // Toto už máš z Designeru
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customer_Forma customerForm = new Customer_Forma();
            customerForm.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Restaurant_Forma restaurantForm = new Restaurant_Forma();
            restaurantForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Courier_Forma courierForm = new Courier_Forma();
            courierForm.Show();
            this.Hide();
        }
    }
}
