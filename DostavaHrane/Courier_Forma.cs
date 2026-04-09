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
    public partial class Courier_Forma : Form
    {
        private System.Timers.Timer refreshTimer;
        private bool isOnDuty = false;

        public Courier_Forma()
        {
            InitializeComponent();
            StartTimer();
            UpdateUI();
        }

        private void btnDuty_Click_1(object sender, EventArgs e)
        {
            isOnDuty = !isOnDuty;
            UpdateUI();

            if (isOnDuty)
            {
                LoadOrders();
            }
            else
            {
                flowLayoutPanel1.Controls.Clear();
            }
        }

        private void UpdateUI()
        {
            if (isOnDuty)
            {
                btnDuty.Text = "ZAVRŠITI SMENU";
                btnDuty.BackColor = System.Drawing.Color.FromArgb(150, 0, 0);
                lblStatus.Text = "Status: NA DUŽNOSTI";
            }
            else
            {
                btnDuty.Text = "OTIĆI NA DUŽNOST";
                btnDuty.BackColor = System.Drawing.Color.FromArgb(0, 100, 0);
                lblStatus.Text = "Status: IZVAN DUŽNOSTI";
            }
        }

        private void StartTimer()
        {
            refreshTimer = new System.Timers.Timer(2000);
            refreshTimer.Elapsed += (sender, e) =>
            {
                this.Invoke(new Action(() =>
                {
                    if (isOnDuty)
                    {
                        LoadOrders();
                    }
                }));
            };
            refreshTimer.Start();
        }

        private void LoadOrders()
        {
            flowLayoutPanel1.Controls.Clear();

            if (!isOnDuty)
            {
                Label offLabel = new Label();
                offLabel.Text = "NISTE NA DUŽNOSTI\n\nKliknite 'POČNI DUŽNOST' da vidite dostupne isporuke";
                offLabel.Font = new System.Drawing.Font("Segoe UI", 12);
                offLabel.Size = new System.Drawing.Size(550, 80);
                offLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                flowLayoutPanel1.Controls.Add(offLabel);
                return;
            }

            var readyOrders = DataStore.GetOrdersByStatus("Ready");

            if (readyOrders.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "Nema dostupnih dostava\n\nNove narudžbe će se ovde automatski pojaviti";
                emptyLabel.Font = new System.Drawing.Font("Segoe UI", 12);
                emptyLabel.Size = new System.Drawing.Size(550, 80);
                emptyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                flowLayoutPanel1.Controls.Add(emptyLabel);
                return;
            }

            foreach (var order in readyOrders)
            {
                var restaurant = DataStore.Restaurants.Find(r => r.Id == order.RestaurantId);
                string restaurantName = restaurant != null ? restaurant.Name : "Nepoznato";

                Button completeBtn = new Button();
                completeBtn.Text = $"Dostava #{order.Id}\nPreuzimanje sa: {restaurantName}\nKreirano: {order.CreatedAt.ToString("HH:mm:ss")}";
                completeBtn.Size = new System.Drawing.Size(550, 70);
                completeBtn.Tag = order.Id;
                completeBtn.Click += CompleteBtn_Click;
                completeBtn.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
                completeBtn.FlatStyle = FlatStyle.Flat;
                completeBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                completeBtn.Font = new System.Drawing.Font("Segoe UI", 10);

                flowLayoutPanel1.Controls.Add(completeBtn);
            }
        }

        private void CompleteBtn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string orderId = btn.Tag.ToString();

            if (DataStore.CompleteOrder(orderId))
            {
                MessageBox.Show($"Isporuka {orderId} završena!\r\nPlaćanje primljeno.",
                    "Dostava završena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders();
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            refreshTimer.Stop();
            refreshTimer.Dispose();

            Login_Form loginForm = new Login_Form();
            loginForm.Show();
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            refreshTimer?.Stop();
            refreshTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
