using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System.Collections;

namespace Zastita18553
{
    public class FileTransferServer
    {
        private TcpListener listener;

        public void Start(int port, Action<string, byte[]> onFileRecieved, string saveFolder)
        {
            if (!Directory.Exists(saveFolder))
                Directory.CreateDirectory(saveFolder);

            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Server started on port: {port}");
            listener.BeginAcceptTcpClient(HandleClient, new Tuple<Action<string, byte[]>, string>(onFileRecieved, saveFolder));
        }

        private void HandleClient(IAsyncResult result)
        {
            var state = (Tuple<Action<string, byte[]>, string>)result.AsyncState;
            var callback = state.Item1;
            var saveFolder = state.Item2;
            TcpClient client = null;

            try
            {
                client = listener.EndAcceptTcpClient(result);
                listener.BeginAcceptTcpClient(HandleClient, state);

                //using (var stream = client.GetStream())
                //using (var reader = new BinaryReader(stream))
                //{
                //    string fileName = reader.ReadString();
                //    long fileSize = reader.ReadInt64();
                //    int hashLen = reader.ReadInt32();

                //    if (fileSize < 0 || fileSize > 99_999_999)
                //        throw new Exception("Inadequate file size!");
                //    if (hashLen <= 0 || hashLen > 512)
                //        throw new Exception("Inadequate hash length!");

                //    byte[] hash = reader.ReadBytes(hashLen);
                //    byte[] content = reader.ReadBytes((int)fileSize);

                //    byte[] calculated = SHA2.ComputeHash(content);
                //    bool valid = StructuralComparisons.StructuralEqualityComparer.Equals(calculated, hash);

                //    if (!valid)
                //        throw new Exception("Hash check unsuccessfull!");

                //    callback(fileName, content);
                //}
                Task.Run(() => ProcessClient(client,callback,saveFolder));
            }

            catch (Exception e)
            {
                Console.WriteLine($"[Server] Error: {e.Message}");
            }
        }

        private void ProcessClient(TcpClient client, Action<string, byte[]> callback, string saveFolder)
        {
            try
            {
                using (var stream = client.GetStream())
                using (var reader = new BinaryReader(stream))
                {
                    string fileName = reader.ReadString();
                    long fileSize = reader.ReadInt64();
                    int hashLen = reader.ReadInt32();

                    if (fileSize < 0 || fileSize > 100_000_000)
                        throw new Exception("Inadequate file size!");
                    if (hashLen <= 0 || hashLen > 512)
                        throw new Exception("Inadequate hash length!");

                    byte[] hash = ReadExactly(stream, hashLen);
                    byte[] content = ReadExactly(stream, (int)fileSize);

                    byte[] calculated = SHA2.ComputeHash(content);
                    bool valid = StructuralComparisons.StructuralEqualityComparer.Equals(calculated, hash);

                    if (!valid)
                        throw new Exception("Hash check unsuccessfull!");

                    string path = Path.Combine(saveFolder, fileName);
                    File.WriteAllBytes(path, content);
                    Console.WriteLine($"File delievered at {path}");

                    callback(fileName, content);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"[Server] Error while processing file: {e.Message}");
            }
            finally
            {
                client?.Close();
            }
        }

        private byte[] ReadExactly(NetworkStream stream, int count)
        {
            byte[] buffer = new byte[count];
            int read = 0;
            while (read < count)
            {
                int r = stream.Read(buffer, read, count - read);
                if ( r == 0)
                {
                    throw new EndOfStreamException("Error while reading stream.");
                }
                read = read + r;
            }
            return buffer;
        }

        public void Stop()
        {
            listener?.Stop();
        }
    }
}
