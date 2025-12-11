using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    public class FileTransferServer
    {
        private TcpListener server;
        private bool isRunning;
        private string password;
        private string serverDirectory = @"C:\ServerFiles"; // Change to your preferred directory

        public event Action<string> OnLog;

        public async Task StartServer(int port, string serverPassword)
        {
            try
            {
                password = serverPassword;

                // Create server directory if it doesn't exist
                if (!Directory.Exists(serverDirectory))
                    Directory.CreateDirectory(serverDirectory);

                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                isRunning = true;

                Log($"Server started on port {port}");
                Log($"Server directory: {serverDirectory}");

                // Accept clients in a loop
                while (isRunning)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    Log($"Client connected: {((IPEndPoint)client.Client.RemoteEndPoint).Address}");

                    // Handle each client in a separate task
                    _ = Task.Run(() => HandleClient(client));
                }
            }
            catch (Exception ex)
            {
                Log($"Server error: {ex.Message}");
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();

            try
            {
                // 1. Authenticate client
                if (!await AuthenticateClient(stream))
                {
                    Log("Client authentication failed");
                    client.Close();
                    return;
                }

                Log("Client authenticated successfully");

                // 2. Receive command
                while (client.Connected)
                {
                    byte[] commandBuffer = new byte[1024];
                    int bytesRead = await stream.ReadAsync(commandBuffer, 0, commandBuffer.Length);

                    if (bytesRead == 0) break;

                    string command = Encoding.UTF8.GetString(commandBuffer, 0, bytesRead);
                    Log($"Received command: {command}");

                    if (command.StartsWith("UPLOAD:"))
                    {
                        await ReceiveFile(stream, command);
                    }
                    else if (command.StartsWith("DOWNLOAD:"))
                    {
                        await SendFile(stream, command);
                    }
                    else if (command.StartsWith("LIST"))
                    {
                        await SendFileList(stream);
                    }
                    else if (command.StartsWith("DELETE:"))
                    {
                        await DeleteFile(stream, command);
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Client handler error: {ex.Message}");
            }
            finally
            {
                client.Close();
                Log("Client disconnected");
            }
        }

        private async Task<bool> AuthenticateClient(NetworkStream stream)
        {
            // Receive password from client
            byte[] buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            string clientPassword = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            // Send authentication result
            bool isAuthenticated = clientPassword == password;
            byte[] response = Encoding.UTF8.GetBytes(isAuthenticated ? "AUTH_OK" : "AUTH_FAIL");
            await stream.WriteAsync(response, 0, response.Length);

            return isAuthenticated;
        }

        private async Task ReceiveFile(NetworkStream stream, string command)
        {
            try
            {
                // Parse filename from command: "UPLOAD:filename.txt"
                string fileName = command.Substring(7);
                string filePath = Path.Combine(serverDirectory, fileName);

                // Send ready signal
                byte[] ready = Encoding.UTF8.GetBytes("READY");
                await stream.WriteAsync(ready, 0, ready.Length);

                // Receive file size
                byte[] sizeBuffer = new byte[8];
                await stream.ReadAsync(sizeBuffer, 0, 8);
                long fileSize = BitConverter.ToInt64(sizeBuffer, 0);

                Log($"Receiving file: {fileName} ({fileSize} bytes)");

                // Receive file data
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    byte[] buffer = new byte[8192];
                    long totalReceived = 0;

                    while (totalReceived < fileSize)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        await fs.WriteAsync(buffer, 0, bytesRead);
                        totalReceived += bytesRead;
                    }
                }

                Log($"File received successfully: {fileName}");

                // Send success response
                byte[] response = Encoding.UTF8.GetBytes("SUCCESS");
                await stream.WriteAsync(response, 0, response.Length);
            }
            catch (Exception ex)
            {
                Log($"Error receiving file: {ex.Message}");
                byte[] response = Encoding.UTF8.GetBytes("ERROR");
                await stream.WriteAsync(response, 0, response.Length);
            }
        }

        private async Task SendFile(NetworkStream stream, string command)
        {
            try
            {
                // Parse filename from command: "DOWNLOAD:filename.txt"
                string fileName = command.Substring(9);
                string filePath = Path.Combine(serverDirectory, fileName);

                if (!File.Exists(filePath))
                {
                    byte[] notFound = Encoding.UTF8.GetBytes("FILE_NOT_FOUND");
                    await stream.WriteAsync(notFound, 0, notFound.Length);
                    return;
                }

                FileInfo fileInfo = new FileInfo(filePath);

                // Send file size
                byte[] sizeBytes = BitConverter.GetBytes(fileInfo.Length);
                await stream.WriteAsync(sizeBytes, 0, sizeBytes.Length);

                Log($"Sending file: {fileName} ({fileInfo.Length} bytes)");

                // Send file data
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead;

                    while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await stream.WriteAsync(buffer, 0, bytesRead);
                    }
                }

                Log($"File sent successfully: {fileName}");
            }
            catch (Exception ex)
            {
                Log($"Error sending file: {ex.Message}");
            }
        }

        private async Task SendFileList(NetworkStream stream)
        {
            try
            {
                string[] files = Directory.GetFiles(serverDirectory);
                StringBuilder fileList = new StringBuilder();

                foreach (string file in files)
                {
                    FileInfo info = new FileInfo(file);
                    fileList.AppendLine($"{info.Name}|{info.Length}|{info.LastWriteTime}");
                }

                byte[] data = Encoding.UTF8.GetBytes(fileList.ToString());
                await stream.WriteAsync(data, 0, data.Length);

                Log("File list sent");
            }
            catch (Exception ex)
            {
                Log($"Error sending file list: {ex.Message}");
            }
        }

        private async Task DeleteFile(NetworkStream stream, string command)
        {
            try
            {
                string fileName = command.Substring(7);
                string filePath = Path.Combine(serverDirectory, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Log($"File deleted: {fileName}");

                    byte[] response = Encoding.UTF8.GetBytes("DELETED");
                    await stream.WriteAsync(response, 0, response.Length);
                }
                else
                {
                    byte[] response = Encoding.UTF8.GetBytes("NOT_FOUND");
                    await stream.WriteAsync(response, 0, response.Length);
                }
            }
            catch (Exception ex)
            {
                Log($"Error deleting file: {ex.Message}");
                byte[] response = Encoding.UTF8.GetBytes("ERROR");
                await stream.WriteAsync(response, 0, response.Length);
            }
        }

        public void StopServer()
        {
            isRunning = false;
            server?.Stop();
            Log("Server stopped");
        }

        private void Log(string message)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}