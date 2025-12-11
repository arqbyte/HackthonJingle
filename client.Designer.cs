// Christmas-themed dark-mode UI for client
// (Full updated InitializeComponent() with festive colors, matching server)
namespace test
{
    partial class client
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
            panelConnection = new Panel();
            lblHostLabel = new Label();
            txtHost = new TextBox();
            lblPortLabel = new Label();
            txtPort = new TextBox();
            lblPasswordLabel = new Label();
            txtPassword = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            panelStatus = new Panel();
            lblConnectionStatus = new Label();
            lblStatus = new Label();
            panelFileOperations = new Panel();
            lblFileOpsLabel = new Label();
            btnSelectFile = new Button();
            txtSelectedFile = new TextBox();
            btnUpload = new Button();
            btnDownload = new Button();
            btnDeleteFile = new Button();
            progressBar = new ProgressBar();
            lblProgress = new Label();
            panelRemoteFiles = new Panel();
            lblRemoteFilesLabel = new Label();
            listViewRemoteFiles = new ListView();
            columnFileName = new ColumnHeader();
            columnFileSize = new ColumnHeader();
            columnFileDate = new ColumnHeader();
            btnRefresh = new Button();
            txtLog = new RichTextBox();
            lblLogLabel = new Label();
            panelHeader.SuspendLayout();
            panelConnection.SuspendLayout();
            panelStatus.SuspendLayout();
            panelFileOperations.SuspendLayout();
            panelRemoteFiles.SuspendLayout();
            SuspendLayout();

            // HEADER
            panelHeader.BackColor = Color.FromArgb(25, 28, 30);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Size = new Size(2000, 162);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80);
            lblTitle.Location = new Point(40, 46);
            lblTitle.Text = "🎄 Christmas Client 🎁";

            // CONNECTION PANEL
            panelConnection.BackColor = Color.FromArgb(40, 45, 48);
            panelConnection.Controls.Add(lblHostLabel);
            panelConnection.Controls.Add(txtHost);
            panelConnection.Controls.Add(lblPortLabel);
            panelConnection.Controls.Add(txtPort);
            panelConnection.Controls.Add(lblPasswordLabel);
            panelConnection.Controls.Add(txtPassword);
            panelConnection.Controls.Add(btnConnect);
            panelConnection.Controls.Add(btnDisconnect);
            panelConnection.Location = new Point(40, 208);
            panelConnection.Size = new Size(760, 554);

            lblHostLabel.AutoSize = true;
            lblHostLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHostLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblHostLabel.Location = new Point(40, 46);
            lblHostLabel.Text = "Host Address";

            txtHost.BackColor = Color.FromArgb(62, 62, 66);
            txtHost.ForeColor = Color.White;
            txtHost.Location = new Point(40, 104);
            txtHost.Size = new Size(478, 39);
            txtHost.Text = "127.0.0.1";

            lblPortLabel.AutoSize = true;
            lblPortLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPortLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblPortLabel.Location = new Point(560, 46);
            lblPortLabel.Text = "Port";

            txtPort.BackColor = Color.FromArgb(62, 62, 66);
            txtPort.ForeColor = Color.White;
            txtPort.Location = new Point(560, 104);
            txtPort.Size = new Size(158, 39);
            txtPort.Text = "22";

            lblPasswordLabel.AutoSize = true;
            lblPasswordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPasswordLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblPasswordLabel.Location = new Point(40, 196);
            lblPasswordLabel.Text = "Password";

            txtPassword.BackColor = Color.FromArgb(62, 62, 66);
            txtPassword.ForeColor = Color.White;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Location = new Point(40, 254);
            txtPassword.Size = new Size(678, 39);

            btnConnect.BackColor = Color.FromArgb(0, 140, 70);
            btnConnect.ForeColor = Color.White;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Location = new Point(40, 392);
            btnConnect.Size = new Size(320, 92);
            btnConnect.Text = "Connect";
            btnConnect.Click += btnConnect_Click_1;

            btnDisconnect.BackColor = Color.FromArgb(190, 40, 40);
            btnDisconnect.ForeColor = Color.White;
            btnDisconnect.Enabled = false;
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.Location = new Point(400, 392);
            btnDisconnect.Size = new Size(320, 92);
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.Click += btnDisconnect_Click;

            // STATUS PANEL
            panelStatus.BackColor = Color.FromArgb(40, 45, 48);
            panelStatus.Controls.Add(lblConnectionStatus);
            panelStatus.Controls.Add(lblStatus);
            panelStatus.Location = new Point(840, 208);
            panelStatus.Size = new Size(560, 231);

            lblConnectionStatus.AutoSize = true;
            lblConnectionStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConnectionStatus.ForeColor = Color.FromArgb(200, 255, 200);
            lblConnectionStatus.Location = new Point(40, 46);
            lblConnectionStatus.Text = "Connection Status";

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(255, 140, 0);
            lblStatus.Location = new Point(40, 115);
            lblStatus.Text = "DISCONNECTED";

            // FILE OPERATIONS PANEL
            panelFileOperations.BackColor = Color.FromArgb(40, 45, 48);
            panelFileOperations.Controls.Add(lblFileOpsLabel);
            panelFileOperations.Controls.Add(btnSelectFile);
            panelFileOperations.Controls.Add(txtSelectedFile);
            panelFileOperations.Controls.Add(btnUpload);
            panelFileOperations.Controls.Add(btnDownload);
            panelFileOperations.Controls.Add(btnDeleteFile);
            panelFileOperations.Controls.Add(progressBar);
            panelFileOperations.Controls.Add(lblProgress);
            panelFileOperations.Location = new Point(840, 485);
            panelFileOperations.Size = new Size(1120, 508);

            lblFileOpsLabel.AutoSize = true;
            lblFileOpsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFileOpsLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblFileOpsLabel.Location = new Point(40, 46);
            lblFileOpsLabel.Text = "File Operations";

            btnSelectFile.BackColor = Color.FromArgb(70, 70, 74);
            btnSelectFile.ForeColor = Color.White;
            btnSelectFile.FlatStyle = FlatStyle.Flat;
            btnSelectFile.Location = new Point(40, 115);
            btnSelectFile.Size = new Size(240, 69);
            btnSelectFile.Text = "Select File";
            btnSelectFile.Click += btnSelectFile_Click;

            txtSelectedFile.BackColor = Color.FromArgb(62, 62, 66);
            txtSelectedFile.ForeColor = Color.White;
            txtSelectedFile.Location = new Point(300, 115);
            txtSelectedFile.Size = new Size(778, 35);
            txtSelectedFile.ReadOnly = true;
            txtSelectedFile.Text = "No file selected";

            btnUpload.BackColor = Color.FromArgb(0, 140, 70);
            btnUpload.ForeColor = Color.White;
            btnUpload.FlatStyle = FlatStyle.Flat;
            btnUpload.Enabled = false;
            btnUpload.Location = new Point(40, 219);
            btnUpload.Size = new Size(240, 81);
            btnUpload.Text = "Upload File";
            btnUpload.Click += btnUpload_Click;

            btnDownload.BackColor = Color.FromArgb(0, 122, 204);
            btnDownload.ForeColor = Color.White;
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Enabled = false;
            btnDownload.Location = new Point(320, 219);
            btnDownload.Size = new Size(240, 81);
            btnDownload.Text = "Download File";
            btnDownload.Click += btnDownload_Click;

            btnDeleteFile.BackColor = Color.FromArgb(190, 40, 40);
            btnDeleteFile.ForeColor = Color.White;
            btnDeleteFile.FlatStyle = FlatStyle.Flat;
            btnDeleteFile.Enabled = false;
            btnDeleteFile.Location = new Point(600, 219);
            btnDeleteFile.Size = new Size(240, 81);
            btnDeleteFile.Text = "Delete File";
            btnDeleteFile.Click += btnDeleteFile_Click;

            lblProgress.Font = new Font("Segoe UI", 9F);
            lblProgress.ForeColor = Color.LightGray;
            lblProgress.Location = new Point(40, 346);
            lblProgress.Text = "Transfer: 0%";

            progressBar.Location = new Point(360, 404);
            progressBar.Size = new Size(720, 58);

            // REMOTE FILES PANEL
            panelRemoteFiles.BackColor = Color.FromArgb(40, 45, 48);
            panelRemoteFiles.Controls.Add(lblRemoteFilesLabel);
            panelRemoteFiles.Controls.Add(listViewRemoteFiles);
            panelRemoteFiles.Controls.Add(btnRefresh);
            panelRemoteFiles.Location = new Point(40, 808);
            panelRemoteFiles.Size = new Size(1120, 577);

            lblRemoteFilesLabel.AutoSize = true;
            lblRemoteFilesLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRemoteFilesLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblRemoteFilesLabel.Location = new Point(40, 35);
            lblRemoteFilesLabel.Text = "Remote Files";

            listViewRemoteFiles.BackColor = Color.FromArgb(30, 30, 30);
            listViewRemoteFiles.ForeColor = Color.White;
            listViewRemoteFiles.Columns.AddRange(new[] { columnFileName, columnFileSize, columnFileDate });
            listViewRemoteFiles.Location = new Point(40, 104);
            listViewRemoteFiles.Size = new Size(1036, 352);
            listViewRemoteFiles.FullRowSelect = true;
            listViewRemoteFiles.GridLines = true;
            listViewRemoteFiles.View = View.Details;

            columnFileName.Text = "File Name";
            columnFileName.Width = 250;
            columnFileSize.Text = "Size";
            columnFileSize.Width = 120;
            columnFileDate.Text = "Modified Date";
            columnFileDate.Width = 145;

            btnRefresh.BackColor = Color.FromArgb(70, 70, 74);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Enabled = false;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(880, 485);
            btnRefresh.Size = new Size(200, 69);
            btnRefresh.Text = "Refresh";

            // LOG
            txtLog.BackColor = Color.FromArgb(25, 28, 30);
            txtLog.ForeColor = Color.LightGray;
            txtLog.Location = new Point(1200, 1108);
            txtLog.Size = new Size(756, 272);
            txtLog.ReadOnly = true;

            lblLogLabel.AutoSize = true;
            lblLogLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLogLabel.ForeColor = Color.FromArgb(200, 255, 200);
            lblLogLabel.Location = new Point(1200, 1038);
            lblLogLabel.Text = "Activity Log";

            // MAIN FORM
            BackColor = Color.FromArgb(20, 22, 25);
            ClientSize = new Size(2000, 1431);
            Controls.Add(txtLog);
            Controls.Add(lblLogLabel);
            Controls.Add(panelRemoteFiles);
            Controls.Add(panelFileOperations);
            Controls.Add(panelStatus);
            Controls.Add(panelConnection);
            Controls.Add(panelHeader);
            Name = "client";
            Text = "Christmas Jingle Client";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelConnection.ResumeLayout(false);
            panelConnection.PerformLayout();
            panelStatus.ResumeLayout(false);
            panelStatus.PerformLayout();
            panelFileOperations.ResumeLayout(false);
            panelFileOperations.PerformLayout();
            panelRemoteFiles.ResumeLayout(false);
            panelRemoteFiles.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelConnection;
        private Label lblHostLabel;
        private TextBox txtHost;
        private Label lblPortLabel;
        private TextBox txtPort;
        private Label lblPasswordLabel;
        private TextBox txtPassword;
        private Button btnConnect;
        private Button btnDisconnect;
        private Panel panelStatus;
        private Label lblConnectionStatus;
        private Label lblStatus;
        private Panel panelFileOperations;
        private Label lblFileOpsLabel;
        private Button btnSelectFile;
        private TextBox txtSelectedFile;
        private Button btnUpload;
        private Button btnDownload;
        private Button btnDeleteFile;
        private ProgressBar progressBar;
        private Label lblProgress;
        private Panel panelRemoteFiles;
        private Label lblRemoteFilesLabel;
        private ListView listViewRemoteFiles;
        private ColumnHeader columnFileName;
        private ColumnHeader columnFileSize;
        private ColumnHeader columnFileDate;
        private Button btnRefresh;
        private Label lblLogLabel;
        private RichTextBox txtLog;
    }
}
