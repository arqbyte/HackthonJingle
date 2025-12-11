// Updated Christmas-themed (dark mode) UI
namespace test
{
    partial class server
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            panelConfig = new Panel();
            lblPasswordLabel = new Label();
            txtPassword = new TextBox();
            lblPortLabel = new Label();
            txtPort = new TextBox();
            btnStartServer = new Button();
            btnStopServer = new Button();
            panelStatus = new Panel();
            lblStatusLabel = new Label();
            lblStatus = new Label();
            txtLog = new RichTextBox();
            lblLogLabel = new Label();
            panelHeader.SuspendLayout();
            panelConfig.SuspendLayout();
            panelStatus.SuspendLayout();
            SuspendLayout();

            // PANEL HEADER (Christmas Dark Theme)
            panelHeader.BackColor = Color.FromArgb(25, 28, 30);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1600, 162);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80); // Christmas red
            lblTitle.Location = new Point(40, 46);
            lblTitle.Text = "🎄 Christmas Server 🎅";

            // CONFIG PANEL
            panelConfig.BackColor = Color.FromArgb(40, 45, 48);
            panelConfig.Controls.Add(lblPasswordLabel);
            panelConfig.Controls.Add(txtPassword);
            panelConfig.Controls.Add(lblPortLabel);
            panelConfig.Controls.Add(txtPort);
            panelConfig.Controls.Add(btnStartServer);
            panelConfig.Controls.Add(btnStopServer);
            panelConfig.Location = new Point(40, 208);
            panelConfig.Size = new Size(720, 554);

            lblPasswordLabel.AutoSize = true;
            lblPasswordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPasswordLabel.ForeColor = Color.FromArgb(200, 255, 200); // soft green
            lblPasswordLabel.Location = new Point(40, 46);
            lblPasswordLabel.Text = "Server Password";

            txtPassword.BackColor = Color.FromArgb(60, 65, 70);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(40, 104);
            txtPassword.Size = new Size(638, 39);
            txtPassword.UseSystemPasswordChar = true;

            lblPortLabel.AutoSize = true;
            lblPortLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPortLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblPortLabel.Location = new Point(40, 196);
            lblPortLabel.Text = "Port";

            txtPort.BackColor = Color.FromArgb(60, 65, 70);
            txtPort.BorderStyle = BorderStyle.FixedSingle;
            txtPort.ForeColor = Color.White;
            txtPort.Location = new Point(40, 254);
            txtPort.Size = new Size(298, 39);
            txtPort.Text = "22";

            btnStartServer.BackColor = Color.FromArgb(0, 140, 70); // Christmas green
            btnStartServer.Cursor = Cursors.Hand;
            btnStartServer.FlatAppearance.BorderSize = 0;
            btnStartServer.FlatStyle = FlatStyle.Flat;
            btnStartServer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStartServer.ForeColor = Color.White;
            btnStartServer.Location = new Point(40, 392);
            btnStartServer.Size = new Size(300, 92);
            btnStartServer.Text = "Start Server";
            btnStartServer.Click += btnStartServer_Click;

            btnStopServer.BackColor = Color.FromArgb(190, 40, 40); // deep red
            btnStopServer.Cursor = Cursors.Hand;
            btnStopServer.Enabled = false;
            btnStopServer.FlatAppearance.BorderSize = 0;
            btnStopServer.FlatStyle = FlatStyle.Flat;
            btnStopServer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStopServer.ForeColor = Color.White;
            btnStopServer.Location = new Point(380, 392);
            btnStopServer.Size = new Size(300, 92);
            btnStopServer.Text = "Stop Server";
            btnStopServer.Click += btnStopServer_Click;

            // STATUS PANEL
            panelStatus.BackColor = Color.FromArgb(40, 45, 48);
            panelStatus.Controls.Add(lblStatusLabel);
            panelStatus.Controls.Add(lblStatus);
            panelStatus.Location = new Point(800, 208);
            panelStatus.Size = new Size(760, 231);

            lblStatusLabel.AutoSize = true;
            lblStatusLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatusLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblStatusLabel.Location = new Point(40, 46);
            lblStatusLabel.Text = "Server Status";

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(255, 140, 0); // warm orange
            lblStatus.Location = new Point(40, 115);
            lblStatus.Text = "OFFLINE";

            // LOG
            txtLog.BackColor = Color.FromArgb(25, 28, 30);
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.FromArgb(230, 230, 230);
            txtLog.Location = new Point(800, 531);
            txtLog.Size = new Size(756, 456);

            lblLogLabel.AutoSize = true;
            lblLogLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLogLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblLogLabel.Location = new Point(800, 462);
            lblLogLabel.Text = "Server Log";

            // MAIN FORM
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 22, 25);
            ClientSize = new Size(1600, 1038);
            Controls.Add(txtLog);
            Controls.Add(lblLogLabel);
            Controls.Add(panelStatus);
            Controls.Add(panelConfig);
            Controls.Add(panelHeader);
            Name = "server";
            Text = "Christmas Jingle Server";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelConfig.ResumeLayout(false);
            panelConfig.PerformLayout();
            panelStatus.ResumeLayout(false);
            panelStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelConfig;
        private Label lblPasswordLabel;
        private TextBox txtPassword;
        private Label lblPortLabel;
        private TextBox txtPort;
        private Button btnStartServer;
        private Button btnStopServer;
        private Panel panelStatus;
        private Label lblStatusLabel;
        private Label lblStatus;
        private Label lblLogLabel;
        private RichTextBox txtLog;
    }
}
