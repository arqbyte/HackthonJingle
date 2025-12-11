using System;
using System.IO;
using System.Windows.Forms;

namespace test
{
    public partial class client : Form
    {
        private FileTransferClient fileClient = new FileTransferClient();
        private bool isTransferInProgress = false;
        private string selectedFilePath;

        public client()
        {
            InitializeComponent();
            this.FormClosed += Client_FormClosed;
        }

        private void Client_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Show the owner form (Form1) again when server is closed
            if (this.Owner is Form1 mainForm)
            {
                mainForm.Show();
                fileClient.isDoingSomething = false;
            }
        }

        private async void btnConnect_Click_1(object sender, EventArgs e)
        {
            if (fileClient != null && fileClient.IsConnected)
            {
                MessageBox.Show("Already connected!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            fileClient = new FileTransferClient();

            // Hook up logging and progress
            fileClient.OnLog += (msg) =>
            {
                this.InvokeIfNeeded(() => txtLog.AppendText(msg + "\r\n"));
            };

            fileClient.OnProgress += (progress) =>
            {
                this.InvokeIfNeeded(() =>
                {
                    progressBar.Value = Math.Clamp(progress, 0, 100);
                    lblProgress.Text = $"Transfer: {progress}%";
                });
            };

            bool connected = await fileClient.ConnectToServer(txtHost.Text, int.Parse(txtPort.Text), txtPassword.Text);

            if (connected)
            {
                lblStatus.Text = "CONNECTED";
                lblStatus.ForeColor = Color.Green;

                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                btnUpload.Enabled = true;
                btnDownload.Enabled = true;
                btnDeleteFile.Enabled = true;
                btnRefresh.Enabled = true;

                await RefreshFileList();
            }
            else
            {
                lblStatus.Text = "FAILED";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            fileClient?.Disconnect();
            fileClient = null;

            lblStatus.Text = "DISCONNECTED";
            lblStatus.ForeColor = Color.Orange;

            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            btnUpload.Enabled = false;
            btnDownload.Enabled = false;
            btnDeleteFile.Enabled = false;
            btnRefresh.Enabled = false;

            listViewRemoteFiles.Items.Clear();
            progressBar.Value = 0;
            lblProgress.Text = "Transfer: 0%";
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = false;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = ofd.FileName;
                    txtSelectedFile.Text = Path.GetFileName(selectedFilePath);
                }
            }
        }

        private async void btnUpload_Click(object sender, EventArgs e)
        {

            if (fileClient.isDoingSomething)
                return;

            if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Please select a valid file to upload.", "No File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            fileClient.isDoingSomething = true;

            btnUpload.Enabled = false;
            progressBar.Value = 0;
            lblProgress.Text = "Transfer: 0%";

            bool success = await fileClient.UploadFile(selectedFilePath);

            btnUpload.Enabled = true;

            if (isTransferInProgress)
            {
                MessageBox.Show("Please wait for the current transfer to finish.");
                return;
            }

            if (success)
            {
                MessageBox.Show("File uploaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshFileList();
            }
            else
            {
                MessageBox.Show("Upload failed. Check log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            fileClient.isDoingSomething = false;
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            if (fileClient.isDoingSomething)
                return;

            if (listViewRemoteFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a file to download.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            fileClient.isDoingSomething = true;

            string remoteFileName = listViewRemoteFiles.SelectedItems[0].Text;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.FileName = remoteFileName;
                sfd.Title = "Save downloaded file as...";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                btnDownload.Enabled = false;
                progressBar.Value = 0;
                lblProgress.Text = "Transfer: 0%";

                bool success = await fileClient.DownloadFile(remoteFileName, sfd.FileName);

                btnDownload.Enabled = true;

                if (success)
                {
                    MessageBox.Show($"File downloaded successfully!\nSaved to:\n{sfd.FileName}", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Download failed. Check log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            fileClient.isDoingSomething = false;
        }

        private async void btnDeleteFile_Click(object sender, EventArgs e)
        {
            if (listViewRemoteFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a file to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fileName = listViewRemoteFiles.SelectedItems[0].Text;

            if (MessageBox.Show($"Are you sure you want to delete:\n{fileName}?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool success = await fileClient.DeleteFile(fileName);

            if (success)
            {
                MessageBox.Show("File deleted from server.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshFileList();
            }
            else
            {
                MessageBox.Show("Failed to delete file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshFileList();
        }

        private async Task RefreshFileList()
        {
            if (fileClient == null || !fileClient.IsConnected)
                return;

            listViewRemoteFiles.Items.Clear();
            string fileList = await fileClient.GetFileList();

            if (string.IsNullOrEmpty(fileList))
            {
                // No files or error
                return;
            }

            foreach (string line in fileList.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = line.Split('|');
                if (parts.Length < 3) continue;

                var item = new ListViewItem(parts[0]); // Name
                item.SubItems.Add(parts[1]);           // Size
                item.SubItems.Add(parts[2]);           // Date

                listViewRemoteFiles.Items.Add(item);
            }
        }

        // Double-click on file = download
        private async void listViewRemoteFiles_DoubleClick(object sender, EventArgs e)
        {
            if (listViewRemoteFiles.SelectedItems.Count > 0)
                btnDownload_Click(sender, e);
        }

        // Helper extension to avoid "control invoked from wrong thread"
        private void InvokeIfNeeded(Action action)
        {
            if (this.InvokeRequired)
                this.Invoke(action);
            else
                action();
        }
    }
}