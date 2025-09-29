using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.IO;

namespace Zastita18553
{
    public static class FileTransferClient
    {
        public static void SendFile(string filePath, string ip, int port)
        {
            try
            {
                byte[] data = File.ReadAllBytes(filePath);
                string fileName = Path.GetFileName(filePath);

                byte[] hash = SHA2.ComputeHash(data);

                using (TcpClient client = new TcpClient(ip, port))
                using (NetworkStream stream = client.GetStream())
                using (BinaryWriter writer = new BinaryWriter(stream))
                {

                    writer.Write(fileName);
                    writer.Write((long)data.Length);
                    writer.Write(hash.Length);
                    writer.Write(hash);
                    writer.Write(data);
                }

                Console.WriteLine($"Successfully sent file {fileName}");
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error while trying to send the file: {e.Message}");
            }
            
        }
    }
}
