namespace Zastita18553
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblStatusCoding = new System.Windows.Forms.Label();
            this.btnCode = new System.Windows.Forms.Button();
            this.cbxChooseAlgorithm = new System.Windows.Forms.ComboBox();
            this.btnChooseFileCoding = new System.Windows.Forms.Button();
            this.txtFilePathCoding = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblStatusDecoding = new System.Windows.Forms.Label();
            this.btnDecode = new System.Windows.Forms.Button();
            this.btnChooseDecodedPath = new System.Windows.Forms.Button();
            this.btnChooseFileDecoding = new System.Windows.Forms.Button();
            this.txtDecodedFilePath = new System.Windows.Forms.TextBox();
            this.txtFilePathDecoding = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblClientServer = new System.Windows.Forms.Label();
            this.lblStatusT = new System.Windows.Forms.Label();
            this.btnSend = new System.Windows.Forms.Button();
            this.lbxSelectedFiles = new System.Windows.Forms.ListBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblIPAddress = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.lblFileWatcherStatus = new System.Windows.Forms.Label();
            this.cbxToggleFileWatcher = new System.Windows.Forms.CheckBox();
            this.btnChooseXPath = new System.Windows.Forms.Button();
            this.btnChooseTargetPath = new System.Windows.Forms.Button();
            this.txtXFilePath = new System.Windows.Forms.TextBox();
            this.txtTargetFilePath = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(13, 13);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(775, 425);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblStatusCoding);
            this.tabPage1.Controls.Add(this.btnCode);
            this.tabPage1.Controls.Add(this.cbxChooseAlgorithm);
            this.tabPage1.Controls.Add(this.btnChooseFileCoding);
            this.tabPage1.Controls.Add(this.txtFilePathCoding);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(767, 399);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Coding";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblStatusCoding
            // 
            this.lblStatusCoding.AutoSize = true;
            this.lblStatusCoding.Location = new System.Drawing.Point(46, 192);
            this.lblStatusCoding.Name = "lblStatusCoding";
            this.lblStatusCoding.Size = new System.Drawing.Size(43, 13);
            this.lblStatusCoding.TabIndex = 4;
            this.lblStatusCoding.Text = "Status: ";
            // 
            // btnCode
            // 
            this.btnCode.Location = new System.Drawing.Point(497, 93);
            this.btnCode.Name = "btnCode";
            this.btnCode.Size = new System.Drawing.Size(75, 23);
            this.btnCode.TabIndex = 3;
            this.btnCode.Text = "Code";
            this.btnCode.UseVisualStyleBackColor = true;
            this.btnCode.Click += new System.EventHandler(this.btnCode_Click);
            // 
            // cbxChooseAlgorithm
            // 
            this.cbxChooseAlgorithm.FormattingEnabled = true;
            this.cbxChooseAlgorithm.Location = new System.Drawing.Point(49, 95);
            this.cbxChooseAlgorithm.Name = "cbxChooseAlgorithm";
            this.cbxChooseAlgorithm.Size = new System.Drawing.Size(121, 21);
            this.cbxChooseAlgorithm.TabIndex = 2;
            this.cbxChooseAlgorithm.Text = "Choose algorithm";
            // 
            // btnChooseFileCoding
            // 
            this.btnChooseFileCoding.Location = new System.Drawing.Point(497, 43);
            this.btnChooseFileCoding.Name = "btnChooseFileCoding";
            this.btnChooseFileCoding.Size = new System.Drawing.Size(75, 23);
            this.btnChooseFileCoding.TabIndex = 1;
            this.btnChooseFileCoding.Text = "Choose file";
            this.btnChooseFileCoding.UseVisualStyleBackColor = true;
            this.btnChooseFileCoding.Click += new System.EventHandler(this.btnChooseFileCoding_Click);
            // 
            // txtFilePathCoding
            // 
            this.txtFilePathCoding.Location = new System.Drawing.Point(49, 45);
            this.txtFilePathCoding.Name = "txtFilePathCoding";
            this.txtFilePathCoding.Size = new System.Drawing.Size(410, 20);
            this.txtFilePathCoding.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lblStatusDecoding);
            this.tabPage2.Controls.Add(this.btnDecode);
            this.tabPage2.Controls.Add(this.btnChooseDecodedPath);
            this.tabPage2.Controls.Add(this.btnChooseFileDecoding);
            this.tabPage2.Controls.Add(this.txtDecodedFilePath);
            this.tabPage2.Controls.Add(this.txtFilePathDecoding);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(767, 399);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Decoding";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblStatusDecoding
            // 
            this.lblStatusDecoding.AutoSize = true;
            this.lblStatusDecoding.Location = new System.Drawing.Point(55, 231);
            this.lblStatusDecoding.Name = "lblStatusDecoding";
            this.lblStatusDecoding.Size = new System.Drawing.Size(40, 13);
            this.lblStatusDecoding.TabIndex = 5;
            this.lblStatusDecoding.Text = "Status:";
            // 
            // btnDecode
            // 
            this.btnDecode.Location = new System.Drawing.Point(511, 165);
            this.btnDecode.Name = "btnDecode";
            this.btnDecode.Size = new System.Drawing.Size(75, 23);
            this.btnDecode.TabIndex = 4;
            this.btnDecode.Text = "Decode";
            this.btnDecode.UseVisualStyleBackColor = true;
            this.btnDecode.Click += new System.EventHandler(this.btnDecode_Click);
            // 
            // btnChooseDecodedPath
            // 
            this.btnChooseDecodedPath.Location = new System.Drawing.Point(511, 100);
            this.btnChooseDecodedPath.Name = "btnChooseDecodedPath";
            this.btnChooseDecodedPath.Size = new System.Drawing.Size(75, 23);
            this.btnChooseDecodedPath.TabIndex = 3;
            this.btnChooseDecodedPath.Text = "Destination";
            this.btnChooseDecodedPath.UseVisualStyleBackColor = true;
            this.btnChooseDecodedPath.Click += new System.EventHandler(this.btnChooseDecodedPath_Click);
            // 
            // btnChooseFileDecoding
            // 
            this.btnChooseFileDecoding.Location = new System.Drawing.Point(511, 37);
            this.btnChooseFileDecoding.Name = "btnChooseFileDecoding";
            this.btnChooseFileDecoding.Size = new System.Drawing.Size(75, 23);
            this.btnChooseFileDecoding.TabIndex = 2;
            this.btnChooseFileDecoding.Text = "Choose file";
            this.btnChooseFileDecoding.UseVisualStyleBackColor = true;
            this.btnChooseFileDecoding.Click += new System.EventHandler(this.btnChooseFileDecoding_Click);
            // 
            // txtDecodedFilePath
            // 
            this.txtDecodedFilePath.Location = new System.Drawing.Point(58, 102);
            this.txtDecodedFilePath.Name = "txtDecodedFilePath";
            this.txtDecodedFilePath.Size = new System.Drawing.Size(402, 20);
            this.txtDecodedFilePath.TabIndex = 1;
            // 
            // txtFilePathDecoding
            // 
            this.txtFilePathDecoding.Location = new System.Drawing.Point(58, 39);
            this.txtFilePathDecoding.Name = "txtFilePathDecoding";
            this.txtFilePathDecoding.Size = new System.Drawing.Size(402, 20);
            this.txtFilePathDecoding.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblClientServer);
            this.tabPage3.Controls.Add(this.lblStatusT);
            this.tabPage3.Controls.Add(this.btnSend);
            this.tabPage3.Controls.Add(this.lbxSelectedFiles);
            this.tabPage3.Controls.Add(this.btnConnect);
            this.tabPage3.Controls.Add(this.txtPort);
            this.tabPage3.Controls.Add(this.txtIPAddress);
            this.tabPage3.Controls.Add(this.lblPort);
            this.tabPage3.Controls.Add(this.lblIPAddress);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(767, 399);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "File transfer";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblClientServer
            // 
            this.lblClientServer.AutoSize = true;
            this.lblClientServer.Location = new System.Drawing.Point(67, 370);
            this.lblClientServer.Name = "lblClientServer";
            this.lblClientServer.Size = new System.Drawing.Size(69, 13);
            this.lblClientServer.TabIndex = 8;
            this.lblClientServer.Text = "Client/Server";
            // 
            // lblStatusT
            // 
            this.lblStatusT.AutoSize = true;
            this.lblStatusT.Location = new System.Drawing.Point(65, 345);
            this.lblStatusT.Name = "lblStatusT";
            this.lblStatusT.Size = new System.Drawing.Size(37, 13);
            this.lblStatusT.TabIndex = 7;
            this.lblStatusT.Text = "Status";
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(65, 295);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 23);
            this.btnSend.TabIndex = 6;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // lbxSelectedFiles
            // 
            this.lbxSelectedFiles.FormattingEnabled = true;
            this.lbxSelectedFiles.Location = new System.Drawing.Point(65, 174);
            this.lbxSelectedFiles.Name = "lbxSelectedFiles";
            this.lbxSelectedFiles.Size = new System.Drawing.Size(240, 95);
            this.lbxSelectedFiles.TabIndex = 5;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(205, 131);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(205, 83);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 20);
            this.txtPort.TabIndex = 3;
            // 
            // txtIPAddress
            // 
            this.txtIPAddress.Location = new System.Drawing.Point(205, 41);
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.Size = new System.Drawing.Size(318, 20);
            this.txtIPAddress.TabIndex = 2;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(62, 83);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.TabIndex = 1;
            this.lblPort.Text = "Port:";
            // 
            // lblIPAddress
            // 
            this.lblIPAddress.AutoSize = true;
            this.lblIPAddress.Location = new System.Drawing.Point(62, 41);
            this.lblIPAddress.Name = "lblIPAddress";
            this.lblIPAddress.Size = new System.Drawing.Size(60, 13);
            this.lblIPAddress.TabIndex = 0;
            this.lblIPAddress.Text = "IP address:";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.lblFileWatcherStatus);
            this.tabPage4.Controls.Add(this.cbxToggleFileWatcher);
            this.tabPage4.Controls.Add(this.btnChooseXPath);
            this.tabPage4.Controls.Add(this.btnChooseTargetPath);
            this.tabPage4.Controls.Add(this.txtXFilePath);
            this.tabPage4.Controls.Add(this.txtTargetFilePath);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(767, 399);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Settings";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // lblFileWatcherStatus
            // 
            this.lblFileWatcherStatus.AutoSize = true;
            this.lblFileWatcherStatus.Location = new System.Drawing.Point(57, 152);
            this.lblFileWatcherStatus.Name = "lblFileWatcherStatus";
            this.lblFileWatcherStatus.Size = new System.Drawing.Size(120, 13);
            this.lblFileWatcherStatus.TabIndex = 5;
            this.lblFileWatcherStatus.Text = "FileWatcher not running";
            // 
            // cbxToggleFileWatcher
            // 
            this.cbxToggleFileWatcher.AutoSize = true;
            this.cbxToggleFileWatcher.Location = new System.Drawing.Point(60, 181);
            this.cbxToggleFileWatcher.Name = "cbxToggleFileWatcher";
            this.cbxToggleFileWatcher.Size = new System.Drawing.Size(123, 17);
            this.cbxToggleFileWatcher.TabIndex = 4;
            this.cbxToggleFileWatcher.Text = "Turn on FileWatcher";
            this.cbxToggleFileWatcher.UseVisualStyleBackColor = true;
            this.cbxToggleFileWatcher.CheckedChanged += new System.EventHandler(this.cbxToggleFileWatcher_CheckedChanged);
            // 
            // btnChooseXPath
            // 
            this.btnChooseXPath.Location = new System.Drawing.Point(512, 102);
            this.btnChooseXPath.Name = "btnChooseXPath";
            this.btnChooseXPath.Size = new System.Drawing.Size(206, 23);
            this.btnChooseXPath.TabIndex = 3;
            this.btnChooseXPath.Text = "Choose destination folder";
            this.btnChooseXPath.UseVisualStyleBackColor = true;
            this.btnChooseXPath.Click += new System.EventHandler(this.btnChooseXPath_Click);
            // 
            // btnChooseTargetPath
            // 
            this.btnChooseTargetPath.Location = new System.Drawing.Point(512, 46);
            this.btnChooseTargetPath.Name = "btnChooseTargetPath";
            this.btnChooseTargetPath.Size = new System.Drawing.Size(206, 23);
            this.btnChooseTargetPath.TabIndex = 2;
            this.btnChooseTargetPath.Text = "Choose watched folder";
            this.btnChooseTargetPath.UseVisualStyleBackColor = true;
            this.btnChooseTargetPath.Click += new System.EventHandler(this.btnChooseTargetPath_Click);
            // 
            // txtXFilePath
            // 
            this.txtXFilePath.Location = new System.Drawing.Point(60, 104);
            this.txtXFilePath.Name = "txtXFilePath";
            this.txtXFilePath.Size = new System.Drawing.Size(420, 20);
            this.txtXFilePath.TabIndex = 1;
            // 
            // txtTargetFilePath
            // 
            this.txtTargetFilePath.Location = new System.Drawing.Point(60, 48);
            this.txtTargetFilePath.Name = "txtTargetFilePath";
            this.txtTargetFilePath.Size = new System.Drawing.Size(420, 20);
            this.txtTargetFilePath.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label lblStatusCoding;
        private System.Windows.Forms.Button btnCode;
        private System.Windows.Forms.ComboBox cbxChooseAlgorithm;
        private System.Windows.Forms.Button btnChooseFileCoding;
        private System.Windows.Forms.TextBox txtFilePathCoding;
        private System.Windows.Forms.Label lblStatusDecoding;
        private System.Windows.Forms.Button btnDecode;
        private System.Windows.Forms.Button btnChooseDecodedPath;
        private System.Windows.Forms.Button btnChooseFileDecoding;
        private System.Windows.Forms.TextBox txtDecodedFilePath;
        private System.Windows.Forms.TextBox txtFilePathDecoding;
        private System.Windows.Forms.Label lblStatusT;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ListBox lbxSelectedFiles;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblIPAddress;
        private System.Windows.Forms.Label lblFileWatcherStatus;
        private System.Windows.Forms.CheckBox cbxToggleFileWatcher;
        private System.Windows.Forms.Button btnChooseXPath;
        private System.Windows.Forms.Button btnChooseTargetPath;
        private System.Windows.Forms.TextBox txtXFilePath;
        private System.Windows.Forms.TextBox txtTargetFilePath;
        private System.Windows.Forms.Label lblClientServer;
    }
}

