using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zastita18553
{
    public partial class Form1 : Form
    {
        private FileWatcherService fileWatcherService;
        private FileTransferServer server;
        private byte[] key = Encoding.UTF8.GetBytes("SixteenByteKeyGn");
        private string foursquareKey = "SixteenByteKeyGn";
        private byte[] iv = Encoding.UTF8.GetBytes("9876543210ABCDEF");

        //private void Test_LEA_PCBC_Self()
        //{
        //    byte[] key = Encoding.UTF8.GetBytes("SixteenByteKeyGn"); // tvoje
        //    byte[] iv = Encoding.UTF8.GetBytes("9876543212345678"); // MORAJ biti 16 B!
        //    var pc = new LEA_PCBC(key);

        //    string plainText = "Ovo je test poruka da proverimo LEA PCBC.123";
        //    byte[] plain = Encoding.UTF8.GetBytes(plainText);

        //    byte[] enc = pc.Encrypt(plain, iv);
        //    byte[] dec = null;
        //    try
        //    {
        //        dec = pc.Decrypt(enc, iv);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Decrypt threw: " + ex.Message);
        //        Console.WriteLine(ex);
        //        return;
        //    }

        //    string decText = Encoding.UTF8.GetString(dec);
        //    bool ok = dec.SequenceEqual(plain);
        //    MessageBox.Show($"Self test ok = {ok}\nPlain len={plain.Length}, Enc len={enc.Length}, Dec len={dec.Length}\nDecoded text: {decText}");
        //    Console.WriteLine($"enc hex (last 32): {BitConverter.ToString(enc.Skip(Math.Max(0, enc.Length - 32)).ToArray())}");
        //    Console.WriteLine($"dec hex (last 32): {BitConverter.ToString(dec.Skip(Math.Max(0, dec.Length - 32)).ToArray())}");
        //}



        public Form1()
        {
            InitializeComponent();
            Settings.Load();

            //Test_LEA_PCBC_Self();

            //var pc = new LEA_PCBC(key);
            //byte[] ivBytes = Encoding.UTF8.GetBytes("9876543210ABCDEF");

            //string testStr = "Ovo je test poruka za LEA PCBC!";
            //byte[] plaintext = Encoding.UTF8.GetBytes(testStr);

            //byte[] encrypted = pc.Encrypt(plaintext, ivBytes);
            //byte[] decrypted = pc.Decrypt(encrypted, ivBytes);

            //bool ok = decrypted.SequenceEqual(plaintext);
            //Console.WriteLine($"Self test ok: {ok}");


            if (!string.IsNullOrEmpty(Settings.TargetFolder))
                txtTargetFilePath.Text = Settings.TargetFolder;

            if (!string.IsNullOrEmpty(Settings.XFolder))
                txtXFilePath.Text = Settings.XFolder;
            cbxChooseAlgorithm.Items.AddRange(new string[] { "Foursquare cipher", "LEA (PCBC)" });
            cbxChooseAlgorithm.SelectedIndex = 0;
            lblStatusCoding.Text = "";
            lblStatusDecoding.Text = "";
            lblClientServer.Text = "Client";
            //StartServer();
        }

        private void btnChooseTargetPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                Settings.TargetFolder = fbd.SelectedPath;
                txtTargetFilePath.Text = Settings.TargetFolder;
            }
        }

        private void btnChooseXPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                Settings.XFolder = fbd.SelectedPath;
                txtXFilePath.Text = Settings.XFolder;
            }
        }

        private void btnChooseFileCoding_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFilePathCoding.Text = ofd.FileName;
            }
        }

        private void btnCode_Click(object sender, EventArgs e)
        {
            string inputPath = txtFilePathCoding.Text;

            if (!File.Exists(inputPath))
            {
                lblStatusCoding.Text = "Error: file does not exist.";
                return;
            }

            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string extension = Path.GetExtension(inputPath);
            string algoritam = cbxChooseAlgorithm.SelectedItem.ToString();
            string suffix = algoritam == "Foursquare cipher" ? "F" : "L";
            string outputPath = Path.Combine(Settings.XFolder, $"{fileName}{suffix}{extension}");


            try
            {
                if (algoritam == "Foursquare cipher")
                {
                    FileProcessor.EncryptFileFoursquare(inputPath, outputPath, foursquareKey);
                }
                else
                {
                    FileProcessor.EncryptFileLEA_PCBC(inputPath, outputPath, key, iv);
                }

                lblStatusCoding.Text = $"File coded: {outputPath}";
            }
            catch (Exception ex)
            {
                lblStatusCoding.Text = "Error: " + ex.Message;
            }
        }

        private void btnChooseFileDecoding_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFilePathDecoding.Text = ofd.FileName;
            }
        }

        private void btnChooseDecodedPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtDecodedFilePath.Text = fbd.SelectedPath;
            }
        }

        private void btnDecode_Click(object sender, EventArgs e)
        {
            string inputPath = txtFilePathDecoding.Text;
            string outputFolder = txtDecodedFilePath.Text;

            if (!File.Exists(inputPath) || !Directory.Exists(outputFolder))
            {
                lblStatusDecoding.Text = "Error: chosen file is not valid.";
                return;
            }

            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string extension = Path.GetExtension(inputPath);


            char algMarker = fileName[fileName.Length - 1];
            string algoritam = (algMarker == 'F') ? "FoursquareCipher" : (algMarker == 'L') ? "LEA_PCBC" : null;

            if (algoritam == null)
            {
                lblStatusDecoding.Text = "Invalid input. Must be F or L.";
                return;
            }


            string outputPath = Path.Combine(outputFolder, fileName + "Decoded" + extension);

            try
            {
                if (algoritam == "FoursquareCipher")
                {
                    FileProcessor.DecryptFileFoursquare(inputPath, outputPath, foursquareKey);
                }
                else
                {
                    FileProcessor.DecryptFileLEA_PCBC(inputPath, outputPath, key, iv);
                }

                lblStatusDecoding.Text = $"File decoded: {outputPath}";
            }
            catch (Exception ex)
            {
                lblStatusDecoding.Text = "Error: " + ex.Message;
            }
        }

        private void cbxToggleFileWatcher_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxToggleFileWatcher.Checked)
            {
                fileWatcherService = new FileWatcherService();
                fileWatcherService.FileCreated += path =>
                {
                    Invoke((MethodInvoker)delegate
                    {
                        string output = Path.Combine(Settings.XFolder, $"{Path.GetFileNameWithoutExtension(path)}X{Path.GetExtension(path)}");
                        FileProcessor.EncryptFileLEA_PCBC(path, output, key, iv);
                        lblFileWatcherStatus.Text = $"Coded file: {path}";
                    });
                };
                fileWatcherService.Start(Settings.TargetFolder);
                lblFileWatcherStatus.Text = "FSW running.";
            }
            else
            {
                fileWatcherService.Stop();
                lblFileWatcherStatus.Text = "FSW stopped.";
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            lblStatusT.Text = "Ready to send the file.";
            lbxSelectedFiles.Items.Clear();

            if (Directory.Exists(Settings.XFolder))
            {
                foreach (var file in Directory.GetFiles(Settings.XFolder))
                {
                    lbxSelectedFiles.Items.Add(file);
                }
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (lbxSelectedFiles.SelectedItem == null)
            {
                lblStatusT.Text = "Choose file";
                return;
            }

            string filePath = lbxSelectedFiles.SelectedItem.ToString();
            byte[] content = File.ReadAllBytes(filePath);
            byte[] hash = SHA2.ComputeHash(content);

            try
            {
                FileTransferClient.SendFile(filePath, txtIPAddress.Text, int.Parse(txtPort.Text));
                lblStatusT.Text = "File sent";
            }
            catch (Exception ex)
            {
                lblStatusT.Text = "Error: " + ex.Message;
            }
        }

        private void StartServer()
        {
            lblClientServer.Text = "Server";
            string saveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "RecievedFiles");

            server = new FileTransferServer();
            server.Start(9000, (fileName, content) =>
            {
                Invoke((MethodInvoker)(() =>
                {
                    lblStatusT.Text = $"Recieved file: {fileName} (valid hash)";
                }));
            }, saveFolder);

            Console.WriteLine($"Server started, files will be saved in: {saveFolder}");
        }
    }
}
