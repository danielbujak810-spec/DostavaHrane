using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;

namespace DostavaHrane
{
    public partial class Restaurant_Forma : Form
    {
        private System.Timers.Timer refreshTimer;

        public Restaurant_Forma()
        {
            InitializeComponent();
            StartTimer();
            LoadOrders();
        }

        private void StartTimer()
        {
            refreshTimer = new System.Timers.Timer(2000);
            refreshTimer.Elapsed += (sender, e) =>
            {
                this.Invoke(new Action(() => LoadOrders()));
            };
            refreshTimer.Start();
        }

        private void LoadOrders()
        {
            flowLayoutPanel1.Controls.Clear();
            var activeOrders = DataStore.Orders.FindAll(o => o.Status == "Created");

            foreach (var order in activeOrders)
            {
                var restaurant = DataStore.Restaurants.Find(r => r.Id == order.RestaurantId);

                Button readyBtn = new Button();
                readyBtn.Text = $"Narudžbina #{order.Id} - {restaurant?.Name}\nStatus: {order.Status}";
                readyBtn.Size = new System.Drawing.Size(550, 60);
                readyBtn.Tag = order.Id;
                readyBtn.Click += ReadyBtn_Click;
                readyBtn.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
                readyBtn.ForeColor = System.Drawing.Color.White;
                readyBtn.FlatStyle = FlatStyle.Flat;
                readyBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

                flowLayoutPanel1.Controls.Add(readyBtn);
            }
        }

        private void ReadyBtn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string orderId = btn.Tag.ToString();
            DataStore.SetOrderReady(orderId);
            MessageBox.Show($"Narudžbina {orderId} je spremna!", "Spremno");
            LoadOrders();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            refreshTimer.Stop();
            Login_Form loginForm = new Login_Form();
            loginForm.Show();
            this.Close();
        }
    }
}
