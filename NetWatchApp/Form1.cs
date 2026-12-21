using System;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace NetWatchApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();s

            Button button = new Button { Text = "Ping", Left = 20, Top = 20, Width = 100, Height = 35 };
            Label label = new Label { Text = "Ready", Left = 20, Top = 70, AutoSize = true };
            Controls.Add(button);
            Controls.Add(label);

            button.Click += async (sender, e) =>
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync("127.0.0.1", 1000);
                    label.Text = reply.Status + ", " + reply.RoundtripTime + " ms";
                }
            };
        }
    }
}