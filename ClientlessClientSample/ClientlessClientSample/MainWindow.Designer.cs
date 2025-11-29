namespace ClientlessClientSample
{
    partial class MainWindow
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupPatchInfo = new System.Windows.Forms.GroupBox();
            this.tbPort = new System.Windows.Forms.TextBox();
            this.tbIP = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbLocal = new System.Windows.Forms.TextBox();
            this.tbVersion = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupGateway = new System.Windows.Forms.GroupBox();
            this.btnConnectGateway = new System.Windows.Forms.Button();
            this.groupLogin = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbServer = new System.Windows.Forms.ComboBox();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.tbUsername = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.groupSilkroadPath = new System.Windows.Forms.GroupBox();
            this.btnBrowsePath = new System.Windows.Forms.Button();
            this.tbSilkroadPath = new System.Windows.Forms.TextBox();
            this.groupImageCode = new System.Windows.Forms.GroupBox();
            this.tbCaptchaInput = new System.Windows.Forms.TextBox();
            this.btnSendCaptcha = new System.Windows.Forms.Button();
            this.picCaptcha = new System.Windows.Forms.PictureBox();
            this.groupCharacterSelection = new System.Windows.Forms.GroupBox();
            this.btnSelectCharacter = new System.Windows.Forms.Button();
            this.cbCharacter = new System.Windows.Forms.ComboBox();
            this.groupClientlessClient = new System.Windows.Forms.GroupBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.rbMethodSync = new System.Windows.Forms.RadioButton();
            this.rbMethodReturnScroll = new System.Windows.Forms.RadioButton();
            this.btnPerformClientlessClient = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.fbdSilkroadPath = new System.Windows.Forms.FolderBrowserDialog();
            this.groupLog = new System.Windows.Forms.GroupBox();
            this.lbLog = new System.Windows.Forms.ListBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupPatchInfo.SuspendLayout();
            this.groupGateway.SuspendLayout();
            this.groupLogin.SuspendLayout();
            this.groupSilkroadPath.SuspendLayout();
            this.groupImageCode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCaptcha)).BeginInit();
            this.groupCharacterSelection.SuspendLayout();
            this.groupClientlessClient.SuspendLayout();
            this.groupLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupPatchInfo
            // 
            this.groupPatchInfo.Controls.Add(this.tbPort);
            this.groupPatchInfo.Controls.Add(this.tbIP);
            this.groupPatchInfo.Controls.Add(this.label4);
            this.groupPatchInfo.Controls.Add(this.tbLocal);
            this.groupPatchInfo.Controls.Add(this.tbVersion);
            this.groupPatchInfo.Controls.Add(this.label3);
            this.groupPatchInfo.Controls.Add(this.label2);
            this.groupPatchInfo.Location = new System.Drawing.Point(12, 70);
            this.groupPatchInfo.Name = "groupPatchInfo";
            this.groupPatchInfo.Size = new System.Drawing.Size(250, 115);
            this.groupPatchInfo.TabIndex = 3;
            this.groupPatchInfo.TabStop = false;
            this.groupPatchInfo.Text = "2. - GatewayInfo, PatchInfo";
            // 
            // tbPort
            // 
            this.tbPort.Location = new System.Drawing.Point(182, 25);
            this.tbPort.Name = "tbPort";
            this.tbPort.Size = new System.Drawing.Size(43, 20);
            this.tbPort.TabIndex = 11;
            this.tbPort.Text = "15779";
            // 
            // tbIP
            // 
            this.tbIP.Location = new System.Drawing.Point(76, 25);
            this.tbIP.Name = "tbIP";
            this.tbIP.Size = new System.Drawing.Size(100, 20);
            this.tbIP.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Gateway:";
            // 
            // tbLocal
            // 
            this.tbLocal.Location = new System.Drawing.Point(76, 77);
            this.tbLocal.Name = "tbLocal";
            this.tbLocal.Size = new System.Drawing.Size(40, 20);
            this.tbLocal.TabIndex = 8;
            this.tbLocal.Text = "22";
            // 
            // tbVersion
            // 
            this.tbVersion.Location = new System.Drawing.Point(76, 51);
            this.tbVersion.Name = "tbVersion";
            this.tbVersion.Size = new System.Drawing.Size(40, 20);
            this.tbVersion.TabIndex = 7;
            this.tbVersion.Text = "188";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Version:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Local:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(141, 19);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 23);
            this.button1.TabIndex = 20;
            this.button1.Text = "Start Client";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupGateway
            // 
            this.groupGateway.Controls.Add(this.button1);
            this.groupGateway.Controls.Add(this.btnConnectGateway);
            this.groupGateway.Location = new System.Drawing.Point(12, 191);
            this.groupGateway.Name = "groupGateway";
            this.groupGateway.Size = new System.Drawing.Size(250, 53);
            this.groupGateway.TabIndex = 10;
            this.groupGateway.TabStop = false;
            this.groupGateway.Text = "Step 3. - Connect to Gateway";
            // 
            // btnConnectGateway
            // 
            this.btnConnectGateway.Location = new System.Drawing.Point(28, 19);
            this.btnConnectGateway.Name = "btnConnectGateway";
            this.btnConnectGateway.Size = new System.Drawing.Size(94, 23);
            this.btnConnectGateway.TabIndex = 0;
            this.btnConnectGateway.Text = "Start Clientless";
            this.btnConnectGateway.UseVisualStyleBackColor = true;
            this.btnConnectGateway.Click += new System.EventHandler(this.btnConnectGateway_Click);
            // 
            // groupLogin
            // 
            this.groupLogin.Controls.Add(this.label6);
            this.groupLogin.Controls.Add(this.label5);
            this.groupLogin.Controls.Add(this.label1);
            this.groupLogin.Controls.Add(this.cbServer);
            this.groupLogin.Controls.Add(this.tbPassword);
            this.groupLogin.Controls.Add(this.tbUsername);
            this.groupLogin.Controls.Add(this.btnLogin);
            this.groupLogin.Enabled = false;
            this.groupLogin.Location = new System.Drawing.Point(12, 250);
            this.groupLogin.Name = "groupLogin";
            this.groupLogin.Size = new System.Drawing.Size(250, 144);
            this.groupLogin.TabIndex = 11;
            this.groupLogin.TabStop = false;
            this.groupLogin.Text = "Step 4. - Login";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(35, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Password:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Username:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Server:";
            // 
            // cbServer
            // 
            this.cbServer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbServer.FormattingEnabled = true;
            this.cbServer.Location = new System.Drawing.Point(97, 19);
            this.cbServer.Name = "cbServer";
            this.cbServer.Size = new System.Drawing.Size(121, 21);
            this.cbServer.TabIndex = 3;
            // 
            // tbPassword
            // 
            this.tbPassword.Location = new System.Drawing.Point(97, 75);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new System.Drawing.Size(121, 20);
            this.tbPassword.TabIndex = 2;
            this.tbPassword.UseSystemPasswordChar = true;
            // 
            // tbUsername
            // 
            this.tbUsername.Location = new System.Drawing.Point(97, 46);
            this.tbUsername.Name = "tbUsername";
            this.tbUsername.Size = new System.Drawing.Size(121, 20);
            this.tbUsername.TabIndex = 1;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(97, 101);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(121, 23);
            this.btnLogin.TabIndex = 0;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // groupSilkroadPath
            // 
            this.groupSilkroadPath.Controls.Add(this.btnBrowsePath);
            this.groupSilkroadPath.Controls.Add(this.tbSilkroadPath);
            this.groupSilkroadPath.Location = new System.Drawing.Point(12, 12);
            this.groupSilkroadPath.Name = "groupSilkroadPath";
            this.groupSilkroadPath.Size = new System.Drawing.Size(250, 52);
            this.groupSilkroadPath.TabIndex = 12;
            this.groupSilkroadPath.TabStop = false;
            this.groupSilkroadPath.Text = "1. - Select Silkroad Path";
            // 
            // btnBrowsePath
            // 
            this.btnBrowsePath.Location = new System.Drawing.Point(216, 19);
            this.btnBrowsePath.Name = "btnBrowsePath";
            this.btnBrowsePath.Size = new System.Drawing.Size(28, 23);
            this.btnBrowsePath.TabIndex = 1;
            this.btnBrowsePath.Text = "...";
            this.btnBrowsePath.UseVisualStyleBackColor = true;
            this.btnBrowsePath.Click += new System.EventHandler(this.btnBrowsePath_Click);
            // 
            // tbSilkroadPath
            // 
            this.tbSilkroadPath.Location = new System.Drawing.Point(6, 21);
            this.tbSilkroadPath.Name = "tbSilkroadPath";
            this.tbSilkroadPath.Size = new System.Drawing.Size(204, 20);
            this.tbSilkroadPath.TabIndex = 9;
            // 
            // groupImageCode
            // 
            this.groupImageCode.Controls.Add(this.tbCaptchaInput);
            this.groupImageCode.Controls.Add(this.btnSendCaptcha);
            this.groupImageCode.Controls.Add(this.picCaptcha);
            this.groupImageCode.Enabled = false;
            this.groupImageCode.Location = new System.Drawing.Point(12, 400);
            this.groupImageCode.Name = "groupImageCode";
            this.groupImageCode.Size = new System.Drawing.Size(250, 126);
            this.groupImageCode.TabIndex = 13;
            this.groupImageCode.TabStop = false;
            this.groupImageCode.Text = "5. - ImageCode, if there is one";
            // 
            // tbCaptchaInput
            // 
            this.tbCaptchaInput.Location = new System.Drawing.Point(25, 89);
            this.tbCaptchaInput.Name = "tbCaptchaInput";
            this.tbCaptchaInput.Size = new System.Drawing.Size(144, 20);
            this.tbCaptchaInput.TabIndex = 2;
            // 
            // btnSendCaptcha
            // 
            this.btnSendCaptcha.Location = new System.Drawing.Point(175, 89);
            this.btnSendCaptcha.Name = "btnSendCaptcha";
            this.btnSendCaptcha.Size = new System.Drawing.Size(50, 23);
            this.btnSendCaptcha.TabIndex = 1;
            this.btnSendCaptcha.Text = "Send";
            this.btnSendCaptcha.UseVisualStyleBackColor = true;
            this.btnSendCaptcha.Click += new System.EventHandler(this.btnSendCaptcha_Click);
            // 
            // picCaptcha
            // 
            this.picCaptcha.BackColor = System.Drawing.Color.CornflowerBlue;
            this.picCaptcha.Location = new System.Drawing.Point(25, 19);
            this.picCaptcha.Name = "picCaptcha";
            this.picCaptcha.Size = new System.Drawing.Size(200, 64);
            this.picCaptcha.TabIndex = 0;
            this.picCaptcha.TabStop = false;
            // 
            // groupCharacterSelection
            // 
            this.groupCharacterSelection.Controls.Add(this.btnSelectCharacter);
            this.groupCharacterSelection.Controls.Add(this.cbCharacter);
            this.groupCharacterSelection.Enabled = false;
            this.groupCharacterSelection.Location = new System.Drawing.Point(12, 532);
            this.groupCharacterSelection.Name = "groupCharacterSelection";
            this.groupCharacterSelection.Size = new System.Drawing.Size(250, 80);
            this.groupCharacterSelection.TabIndex = 14;
            this.groupCharacterSelection.TabStop = false;
            this.groupCharacterSelection.Text = "6. Character Selection";
            // 
            // btnSelectCharacter
            // 
            this.btnSelectCharacter.Enabled = false;
            this.btnSelectCharacter.Location = new System.Drawing.Point(88, 46);
            this.btnSelectCharacter.Name = "btnSelectCharacter";
            this.btnSelectCharacter.Size = new System.Drawing.Size(75, 23);
            this.btnSelectCharacter.TabIndex = 1;
            this.btnSelectCharacter.Text = "Select";
            this.btnSelectCharacter.UseVisualStyleBackColor = true;
            this.btnSelectCharacter.Click += new System.EventHandler(this.btnSelectCharacter_Click);
            // 
            // cbCharacter
            // 
            this.cbCharacter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCharacter.FormattingEnabled = true;
            this.cbCharacter.Location = new System.Drawing.Point(25, 19);
            this.cbCharacter.Name = "cbCharacter";
            this.cbCharacter.Size = new System.Drawing.Size(200, 21);
            this.cbCharacter.TabIndex = 0;
            this.cbCharacter.SelectedIndexChanged += new System.EventHandler(this.cbCharacter_SelectedIndexChanged);
            // 
            // groupClientlessClient
            // 
            this.groupClientlessClient.Controls.Add(this.label8);
            this.groupClientlessClient.Controls.Add(this.progressBar1);
            this.groupClientlessClient.Controls.Add(this.lblStatus);
            this.groupClientlessClient.Controls.Add(this.label7);
            this.groupClientlessClient.Controls.Add(this.label10);
            this.groupClientlessClient.Controls.Add(this.rbMethodSync);
            this.groupClientlessClient.Controls.Add(this.rbMethodReturnScroll);
            this.groupClientlessClient.Controls.Add(this.btnPerformClientlessClient);
            this.groupClientlessClient.Enabled = false;
            this.groupClientlessClient.Location = new System.Drawing.Point(275, 12);
            this.groupClientlessClient.Name = "groupClientlessClient";
            this.groupClientlessClient.Size = new System.Drawing.Size(269, 155);
            this.groupClientlessClient.TabIndex = 16;
            this.groupClientlessClient.TabStop = false;
            this.groupClientlessClient.Text = "8. Clientless -> Client";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 121);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(251, 23);
            this.progressBar1.TabIndex = 24;
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(52, 86);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(211, 32);
            this.lblStatus.TabIndex = 23;
            this.lblStatus.Text = "Waiting";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 20;
            this.label7.Text = "Status:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(3, 21);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(46, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Method:";
            // 
            // rbMethodSync
            // 
            this.rbMethodSync.AutoSize = true;
            this.rbMethodSync.Enabled = false;
            this.rbMethodSync.Location = new System.Drawing.Point(147, 19);
            this.rbMethodSync.Name = "rbMethodSync";
            this.rbMethodSync.Size = new System.Drawing.Size(118, 17);
            this.rbMethodSync.TabIndex = 21;
            this.rbMethodSync.Text = "Sync [Experimental]";
            this.rbMethodSync.UseVisualStyleBackColor = true;
            // 
            // rbMethodReturnScroll
            // 
            this.rbMethodReturnScroll.AutoSize = true;
            this.rbMethodReturnScroll.Checked = true;
            this.rbMethodReturnScroll.Location = new System.Drawing.Point(55, 19);
            this.rbMethodReturnScroll.Name = "rbMethodReturnScroll";
            this.rbMethodReturnScroll.Size = new System.Drawing.Size(86, 17);
            this.rbMethodReturnScroll.TabIndex = 20;
            this.rbMethodReturnScroll.TabStop = true;
            this.rbMethodReturnScroll.Text = "Return Scroll";
            this.rbMethodReturnScroll.UseVisualStyleBackColor = true;
            // 
            // btnPerformClientlessClient
            // 
            this.btnPerformClientlessClient.Location = new System.Drawing.Point(60, 58);
            this.btnPerformClientlessClient.Name = "btnPerformClientlessClient";
            this.btnPerformClientlessClient.Size = new System.Drawing.Size(149, 23);
            this.btnPerformClientlessClient.TabIndex = 18;
            this.btnPerformClientlessClient.Text = "Perform Clientless->Client";
            this.btnPerformClientlessClient.UseVisualStyleBackColor = true;
            this.btnPerformClientlessClient.Click += new System.EventHandler(this.btnPerformClientlessClient_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(268, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1, 600);
            this.panel1.TabIndex = 17;
            // 
            // fbdSilkroadPath
            // 
            this.fbdSilkroadPath.ShowNewFolderButton = false;
            // 
            // groupLog
            // 
            this.groupLog.Controls.Add(this.lbLog);
            this.groupLog.Location = new System.Drawing.Point(275, 332);
            this.groupLog.Name = "groupLog";
            this.groupLog.Size = new System.Drawing.Size(269, 280);
            this.groupLog.TabIndex = 19;
            this.groupLog.TabStop = false;
            this.groupLog.Text = "Log";
            // 
            // lbLog
            // 
            this.lbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbLog.FormattingEnabled = true;
            this.lbLog.Location = new System.Drawing.Point(3, 16);
            this.lbLog.Name = "lbLog";
            this.lbLog.Size = new System.Drawing.Size(263, 261);
            this.lbLog.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 39);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(247, 13);
            this.label8.TabIndex = 20;
            this.label8.Text = "Makre sure to have a Return Scroll at your first Slot";
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 624);
            this.Controls.Add(this.groupLog);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupClientlessClient);
            this.Controls.Add(this.groupCharacterSelection);
            this.Controls.Add(this.groupImageCode);
            this.Controls.Add(this.groupSilkroadPath);
            this.Controls.Add(this.groupLogin);
            this.Controls.Add(this.groupGateway);
            this.Controls.Add(this.groupPatchInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "MainWindow";
            this.Text = "ClientlessClientSample";
            this.groupPatchInfo.ResumeLayout(false);
            this.groupPatchInfo.PerformLayout();
            this.groupGateway.ResumeLayout(false);
            this.groupLogin.ResumeLayout(false);
            this.groupLogin.PerformLayout();
            this.groupSilkroadPath.ResumeLayout(false);
            this.groupSilkroadPath.PerformLayout();
            this.groupImageCode.ResumeLayout(false);
            this.groupImageCode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCaptcha)).EndInit();
            this.groupCharacterSelection.ResumeLayout(false);
            this.groupClientlessClient.ResumeLayout(false);
            this.groupClientlessClient.PerformLayout();
            this.groupLog.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.GroupBox groupPatchInfo;
        public System.Windows.Forms.TextBox tbPort;
        public System.Windows.Forms.TextBox tbIP;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox tbLocal;
        public System.Windows.Forms.TextBox tbVersion;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.GroupBox groupGateway;
        public System.Windows.Forms.Button btnConnectGateway;
        public System.Windows.Forms.GroupBox groupLogin;
        public System.Windows.Forms.Button btnLogin;
        public System.Windows.Forms.GroupBox groupSilkroadPath;
        public System.Windows.Forms.Button btnBrowsePath;
        public System.Windows.Forms.TextBox tbSilkroadPath;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.ComboBox cbServer;
        public System.Windows.Forms.TextBox tbPassword;
        public System.Windows.Forms.TextBox tbUsername;
        public System.Windows.Forms.GroupBox groupImageCode;
        public System.Windows.Forms.TextBox tbCaptchaInput;
        public System.Windows.Forms.Button btnSendCaptcha;
        public System.Windows.Forms.PictureBox picCaptcha;
        public System.Windows.Forms.GroupBox groupCharacterSelection;
        public System.Windows.Forms.Button btnSelectCharacter;
        public System.Windows.Forms.ComboBox cbCharacter;
        public System.Windows.Forms.GroupBox groupClientlessClient;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Button btnPerformClientlessClient;
        public System.Windows.Forms.FolderBrowserDialog fbdSilkroadPath;
        public System.Windows.Forms.Label label10;
        public System.Windows.Forms.RadioButton rbMethodSync;
        public System.Windows.Forms.RadioButton rbMethodReturnScroll;
        public System.Windows.Forms.GroupBox groupLog;
        public System.Windows.Forms.ListBox lbLog;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label8;
    }
}

