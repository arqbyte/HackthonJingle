using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test
{
    public partial class server : Form
    {
        private FileTransferServer fileServer;

        public server()
        {
            InitializeComponent();
            this.FormClosed += Server_FormClosed;  // Use FormClosed (fires after close)
        }

        private void Server_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Show the owner form (Form1) again when server is closed
            if (this.Owner is Form1 mainForm)
            {
                mainForm.Show();
            }
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            fileServer = new FileTransferServer();
            fileServer.OnLog += (msg) =>
            {
                txtLog.Invoke(new Action(() =>
                {
                    txtLog.AppendText(msg + "\n");
                }));
            };

            int port = int.Parse(txtPort.Text);
            string password = txtPassword.Text;

            lblStatus.Text = "ONLINE";
            lblStatus.ForeColor = Color.Green;
            btnStartServer.Enabled = false;
            btnStopServer.Enabled = true;

            await Task.Run(() => fileServer.StartServer(port, password));
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            fileServer?.StopServer();
            lblStatus.Text = "OFFLINE";
            lblStatus.ForeColor = Color.Orange;
            btnStartServer.Enabled = true;
            btnStopServer.Enabled = false;
        }
    }
}
