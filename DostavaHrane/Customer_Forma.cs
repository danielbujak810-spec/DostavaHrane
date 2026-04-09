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
    public partial class Customer_Forma : Form
    {

        public Customer_Forma()
        {
            InitializeComponent();
            LoadRestaurants();
        }

        private void LoadRestaurants()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var restaurant in DataStore.Restaurants)
            {
                Button orderBtn = new Button();
                orderBtn.Text = $"{restaurant.Name} - Naruči sada";
                orderBtn.Size = new System.Drawing.Size(400, 50);
                orderBtn.Tag = restaurant.Id;
                orderBtn.Click += OrderBtn_Click;
                orderBtn.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
                orderBtn.ForeColor = System.Drawing.Color.White;
                orderBtn.FlatStyle = FlatStyle.Flat;

                flowLayoutPanel1.Controls.Add(orderBtn);
            }
        }

        private void OrderBtn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int restaurantId = (int)btn.Tag;
            string orderId = DataStore.CreateOrder(restaurantId);

            MessageBox.Show($"Narudžba izvršena!\nNarudžba ID: {orderId}", "Uspeh");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Login_Form loginForm = new Login_Form();
            loginForm.Show();
            this.Close();
        }
    }
}
