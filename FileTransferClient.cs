using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    public class FileTransferClient
    {
        private TcpClient client;
        private NetworkStream stream;
        private bool isConnected;

        public event Action<string> OnLog;
        public event Action<int> OnProgress;

        public bool isDoingSomething = false;

        public async Task<bool> ConnectToServer(string host, int port, string password)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync(host, port);
                stream = client.GetStream();

                Log($"Connected to {host}:{port}");

                // Send password for authentication
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                await stream.WriteAsync(passwordBytes, 0, passwordBytes.Length);

                // Wait for authentication response
                byte[] response = new byte[1024];
                int bytesRead = await stream.ReadAsync(response, 0, response.Length);
                string authResult = Encoding.UTF8.GetString(response, 0, bytesRead);

                if (authResult == "AUTH_OK")
                {
                    isConnected = true;
                    Log("Authentication successful");
                    return true;
                }
                else
                {
                    Log("Authentication failed");
                    Disconnect();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log($"Connection error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UploadFile(string localFilePath)
        {
            if (!isConnected)
            {
                Log("Not connected to server");
                return false;
            }

            try
            {
                FileInfo fileInfo = new FileInfo(localFilePath);

                if (!fileInfo.Exists)
                {
                    Log("File not found");
                    return false;
                }

                // Send upload command with filename
                string command = $"UPLOAD:{fileInfo.Name}";
                byte[] commandBytes = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(commandBytes, 0, commandBytes.Length);

                // Wait for ready signal
                byte[] readyBuffer = new byte[1024];
                await stream.ReadAsync(readyBuffer, 0, readyBuffer.Length);

                Log($"Uploading: {fileInfo.Name} ({fileInfo.Length} bytes)");

                // Send file size
                byte[] sizeBytes = BitConverter.GetBytes(fileInfo.Length);
                await stream.WriteAsync(sizeBytes, 0, sizeBytes.Length);

                // Send file data with progress
                using (FileStream fs = new FileStream(localFilePath, FileMode.Open))
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead;
                    long totalSent = 0;

                    while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await stream.WriteAsync(buffer, 0, bytesRead);
                        totalSent += bytesRead;

                       

                        int progress = (int)((totalSent * 100) / fileInfo.Length);
                        OnProgress?.Invoke(progress);
                    }
                }

                // Wait for success response
                byte[] response = new byte[1024];
                int responseBytes = await stream.ReadAsync(response, 0, response.Length);
                string result = Encoding.UTF8.GetString(response, 0, responseBytes);

                if (result == "SUCCESS")
                {
                    Log($"Upload complete: {fileInfo.Name}");
                    return true;
                }
                else
                {
                    Log("Upload failed");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log($"Upload error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DownloadFile(string remoteFileName, string localSavePath)
        {
            if (!isConnected)
            {
                Log("Not connected to server");
                return false;
            }

            try
            {
                // Send download command
                string command = $"DOWNLOAD:{remoteFileName}";
                byte[] commandBytes = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(commandBytes, 0, commandBytes.Length);

                // Receive file size or error
                byte[] sizeBuffer = new byte[8];
                int bytesRead = await stream.ReadAsync(sizeBuffer, 0, sizeBuffer.Length);

                string response = Encoding.UTF8.GetString(sizeBuffer, 0, bytesRead);
                if (response.StartsWith("FILE_NOT_FOUND"))
                {
                    Log("File not found on server");
                    return false;
                }

                long fileSize = BitConverter.ToInt64(sizeBuffer, 0);
                Log($"Downloading: {remoteFileName} ({fileSize} bytes)");

                // Receive file data
                using (FileStream fs = new FileStream(localSavePath, FileMode.Create))
                {
                    byte[] buffer = new byte[8192];
                    long totalReceived = 0;

                    while (totalReceived < fileSize)
                    {
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        await fs.WriteAsync(buffer, 0, bytesRead);
                        totalReceived += bytesRead;

                        int progress = (int)((totalReceived * 100) / fileSize);
                        OnProgress?.Invoke(progress);
                    }
                }

                Log($"Download complete: {remoteFileName}");
                return true;
            }
            catch (Exception ex)
            {
                Log($"Download error: {ex.Message}");
                return false;
            }
        }

        public async Task<string> GetFileList()
        {
            if (!isConnected)
            {
                Log("Not connected to server");
                return string.Empty;
            }

            try
            {
                // Send list command
                byte[] command = Encoding.UTF8.GetBytes("LIST");
                await stream.WriteAsync(command, 0, command.Length);

                // Receive file list
                byte[] buffer = new byte[8192];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string fileList = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Log("File list received");
                return fileList;
            }
            catch (Exception ex)
            {
                Log($"Error getting file list: {ex.Message}");
                return string.Empty;
            }
        }

        public async Task<bool> DeleteFile(string remoteFileName)
        {
            if (!isConnected)
            {
                Log("Not connected to server");
                return false;
            }

            try
            {
                // Send delete command
                string command = $"DELETE:{remoteFileName}";
                byte[] commandBytes = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(commandBytes, 0, commandBytes.Length);

                // Receive response
                byte[] response = new byte[1024];
                int bytesRead = await stream.ReadAsync(response, 0, response.Length);
                string result = Encoding.UTF8.GetString(response, 0, bytesRead);

                if (result == "DELETED")
                {
                    Log($"File deleted: {remoteFileName}");
                    return true;
                }
                else
                {
                    Log($"Delete failed: {result}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log($"Delete error: {ex.Message}");
                return false;
            }
        }

        public void Disconnect()
        {
            isConnected = false;
            stream?.Close();
            client?.Close();
            Log("Disconnected from server");
        }

        private void Log(string message)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        public bool IsConnected => isConnected;
    }
}