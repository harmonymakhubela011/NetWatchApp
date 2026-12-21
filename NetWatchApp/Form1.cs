using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetWatchApp
{
    public partial class Form1 : Form
    {
        // A built-in Windows function that sends an ARP request
        [DllImport("iphlpapi.dll")]
        private static extern int SendARP(uint destIp, uint srcIp, byte[] mac, ref int length);

        public Form1()
        {
            InitializeComponent();
            Text = "NetWatch";
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Width = 600;
            Height = 450;

            Button button = new Button { Text = "Scan", Left = 20, Top = 20, Width = 100, Height = 35 };
            Label label = new Label { Text = "Ready", Left = 140, Top = 30, AutoSize = true };
            ListBox list = new ListBox { Left = 20, Top = 70, Width = 540, Height = 300 };
            Controls.Add(button);
            Controls.Add(label);
            Controls.Add(list);

            button.Click += async (sender, e) =>
            {
                string myIp = GetMyIp();
                if (myIp == null) { label.Text = "No network found"; return; }

                button.Enabled = false;
                list.Items.Clear();
                label.Text = "Scanning...";

                string prefix = myIp.Substring(0, myIp.LastIndexOf('.') + 1);

                var tasks = new List<Task<string>>();
                for (int i = 1; i <= 254; i++)
                {
                    string ip = prefix + i;
                    tasks.Add(Task.Factory.StartNew(() => Check(ip), TaskCreationOptions.LongRunning));
                }

                foreach (string result in await Task.WhenAll(tasks))
                    if (result != null) list.Items.Add(result);

                label.Text = "Found " + list.Items.Count + " devices";
                button.Enabled = true;
            };
        }

        private static string GetMyIp()
        {
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up) continue;
                IPInterfaceProperties props = nic.GetIPProperties();
                if (props.GatewayAddresses.Count == 0) continue;

                foreach (var address in props.UnicastAddresses)
                    if (address.Address.AddressFamily == AddressFamily.InterNetwork)
                        return address.Address.ToString();
            }
            return null;
        }

        // Returns null if nothing answers at this address
        private static string Check(string ip)
        {
            byte[] mac = new byte[6];
            int length = mac.Length;
            uint dest = BitConverter.ToUInt32(IPAddress.Parse(ip).GetAddressBytes(), 0);

            if (SendARP(dest, 0, mac, ref length) != 0) return null;

            string name;
            try { name = Dns.GetHostEntry(ip).HostName; }
            catch (SocketException) { name = "(name unknown)"; }

            return ip + "    " + BitConverter.ToString(mac, 0, length) + "    " + name;
        }
    }
}