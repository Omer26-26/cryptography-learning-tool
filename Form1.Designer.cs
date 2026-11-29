namespace CryptographyLearningTool
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {

            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 720);
            this.Text = "Cryptography Learning Tool";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(1060, 720);


            grpCipher = new System.Windows.Forms.GroupBox();
            grpCipher.Text = "Encrypt / Decrypt";
            grpCipher.Location = new System.Drawing.Point(12, 12);
            grpCipher.Size = new System.Drawing.Size(520, 450);


            lblMethod = new System.Windows.Forms.Label();
            lblMethod.Text = "Method:";
            lblMethod.Location = new System.Drawing.Point(15, 25);
            lblMethod.AutoSize = true;

            cmbMethod = new System.Windows.Forms.ComboBox();
            cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMethod.Location = new System.Drawing.Point(15, 45);
            cmbMethod.Size = new System.Drawing.Size(260, 23);
            cmbMethod.Items.AddRange(new object[] {
                "Caesar Shift Cipher",
                "Affine Cipher",
                "Substitution Cipher",
                "Columnar Transposition",
                "Permutation Cipher",
                "Route Cipher",
                "Rail Fence Cipher",
                "Vigenere Cipher",
                "Hill Cipher",
                "Four-Square Cipher",
                "RSA Demonstration"
            });
            cmbMethod.SelectedIndex = 0;
            cmbMethod.SelectedIndexChanged += new System.EventHandler(this.cmbMethod_SelectedIndexChanged);


            lblKey1 = new System.Windows.Forms.Label();
            lblKey1.Text = "Key (k):";
            lblKey1.Location = new System.Drawing.Point(290, 25);
            lblKey1.AutoSize = true;

            txtKey1 = new System.Windows.Forms.TextBox();
            txtKey1.Location = new System.Drawing.Point(290, 45);
            txtKey1.Size = new System.Drawing.Size(210, 23);


            lblKey2 = new System.Windows.Forms.Label();
            lblKey2.Text = "Key 2 (b):";
            lblKey2.Location = new System.Drawing.Point(290, 72);
            lblKey2.AutoSize = true;
            lblKey2.Visible = false;

            txtKey2 = new System.Windows.Forms.TextBox();
            txtKey2.Location = new System.Drawing.Point(290, 92);
            txtKey2.Size = new System.Drawing.Size(210, 23);
            txtKey2.Visible = false;


            lblKey3 = new System.Windows.Forms.Label();
            lblKey3.Text = "Prime 1 (p):";
            lblKey3.Location = new System.Drawing.Point(15, 80);
            lblKey3.AutoSize = true;
            lblKey3.Visible = false;

            txtKey3 = new System.Windows.Forms.TextBox();
            txtKey3.Location = new System.Drawing.Point(15, 100);
            txtKey3.Size = new System.Drawing.Size(125, 23);
            txtKey3.Visible = false;


            lblKey4 = new System.Windows.Forms.Label();
            lblKey4.Text = "Prime 2 (q):";
            lblKey4.Location = new System.Drawing.Point(150, 80);
            lblKey4.AutoSize = true;
            lblKey4.Visible = false;

            txtKey4 = new System.Windows.Forms.TextBox();
            txtKey4.Location = new System.Drawing.Point(150, 100);
            txtKey4.Size = new System.Drawing.Size(125, 23);
            txtKey4.Visible = false;


            lblInput = new System.Windows.Forms.Label();
            lblInput.Text = "Input Text:";
            lblInput.Location = new System.Drawing.Point(15, 195);
            lblInput.AutoSize = true;

            txtInput = new System.Windows.Forms.TextBox();
            txtInput.Location = new System.Drawing.Point(15, 215);
            txtInput.Size = new System.Drawing.Size(485, 110);
            txtInput.Multiline = true;
            txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;


            btnEncrypt = new System.Windows.Forms.Button();
            btnEncrypt.Text = "Encrypt";
            btnEncrypt.Location = new System.Drawing.Point(15, 335);
            btnEncrypt.Size = new System.Drawing.Size(235, 35);
            btnEncrypt.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnEncrypt.ForeColor = System.Drawing.Color.White;
            btnEncrypt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);

            btnDecrypt = new System.Windows.Forms.Button();
            btnDecrypt.Text = "Decrypt";
            btnDecrypt.Location = new System.Drawing.Point(265, 335);
            btnDecrypt.Size = new System.Drawing.Size(235, 35);
            btnDecrypt.BackColor = System.Drawing.Color.FromArgb(16, 137, 62);
            btnDecrypt.ForeColor = System.Drawing.Color.White;
            btnDecrypt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);


            lblOutput = new System.Windows.Forms.Label();
            lblOutput.Text = "Output:";
            lblOutput.Location = new System.Drawing.Point(15, 380);
            lblOutput.AutoSize = true;

            txtOutput = new System.Windows.Forms.TextBox();
            txtOutput.Location = new System.Drawing.Point(15, 400);
            txtOutput.Size = new System.Drawing.Size(485, 110);
            txtOutput.Multiline = true;
            txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtOutput.ReadOnly = true;
            txtOutput.BackColor = System.Drawing.Color.White;


            btnGenerateRSA = new System.Windows.Forms.Button();
            btnGenerateRSA.Text = "Generate RSA Keys";
            btnGenerateRSA.Location = new System.Drawing.Point(15, 135);
            btnGenerateRSA.Size = new System.Drawing.Size(260, 30);
            btnGenerateRSA.Visible = false;
            btnGenerateRSA.Click += new System.EventHandler(this.btnGenerateRSA_Click);

            grpCipher.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblMethod, cmbMethod, lblKey1, txtKey1, lblKey2, txtKey2,
                lblKey3, txtKey3, lblKey4, txtKey4,
                lblInput, txtInput, btnEncrypt, btnDecrypt, lblOutput, txtOutput,
                btnGenerateRSA
            });


            grpSmtp = new System.Windows.Forms.GroupBox();
            grpSmtp.Text = "Send Email (SMTP)";
            grpSmtp.Location = new System.Drawing.Point(545, 12);
            grpSmtp.Size = new System.Drawing.Size(500, 210);

            lblSmtpServer = new System.Windows.Forms.Label();
            lblSmtpServer.Text = "SMTP Server:";
            lblSmtpServer.Location = new System.Drawing.Point(15, 25);
            lblSmtpServer.AutoSize = true;

            txtSmtpServer = new System.Windows.Forms.TextBox();
            txtSmtpServer.Text = "smtp.gmail.com";
            txtSmtpServer.Location = new System.Drawing.Point(15, 45);
            txtSmtpServer.Size = new System.Drawing.Size(220, 23);

            lblSmtpPort = new System.Windows.Forms.Label();
            lblSmtpPort.Text = "Port:";
            lblSmtpPort.Location = new System.Drawing.Point(245, 25);
            lblSmtpPort.AutoSize = true;

            txtSmtpPort = new System.Windows.Forms.TextBox();
            txtSmtpPort.Text = "587";
            txtSmtpPort.Location = new System.Drawing.Point(245, 45);
            txtSmtpPort.Size = new System.Drawing.Size(60, 23);

            lblSmtpUser = new System.Windows.Forms.Label();
            lblSmtpUser.Text = "Email:";
            lblSmtpUser.Location = new System.Drawing.Point(15, 72);
            lblSmtpUser.AutoSize = true;

            txtSmtpUser = new System.Windows.Forms.TextBox();
            txtSmtpUser.Location = new System.Drawing.Point(15, 92);
            txtSmtpUser.Size = new System.Drawing.Size(220, 23);

            lblSmtpPass = new System.Windows.Forms.Label();
            lblSmtpPass.Text = "App Password:";
            lblSmtpPass.Location = new System.Drawing.Point(245, 72);
            lblSmtpPass.AutoSize = true;

            txtSmtpPass = new System.Windows.Forms.TextBox();
            txtSmtpPass.Location = new System.Drawing.Point(245, 92);
            txtSmtpPass.Size = new System.Drawing.Size(240, 23);
            txtSmtpPass.UseSystemPasswordChar = true;

            lblRecipient = new System.Windows.Forms.Label();
            lblRecipient.Text = "Recipient Email:";
            lblRecipient.Location = new System.Drawing.Point(15, 120);
            lblRecipient.AutoSize = true;

            txtRecipient = new System.Windows.Forms.TextBox();
            txtRecipient.Location = new System.Drawing.Point(15, 140);
            txtRecipient.Size = new System.Drawing.Size(220, 23);

            btnSendEmail = new System.Windows.Forms.Button();
            btnSendEmail.Text = "📧 Email Encrypted Text";
            btnSendEmail.Location = new System.Drawing.Point(245, 135);
            btnSendEmail.Size = new System.Drawing.Size(240, 35);
            btnSendEmail.BackColor = System.Drawing.Color.FromArgb(200, 80, 20);
            btnSendEmail.ForeColor = System.Drawing.Color.White;
            btnSendEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);

            grpSmtp.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblSmtpServer, txtSmtpServer, lblSmtpPort, txtSmtpPort,
                lblSmtpUser, txtSmtpUser, lblSmtpPass, txtSmtpPass,
                lblRecipient, txtRecipient, btnSendEmail
            });


            grpImap = new System.Windows.Forms.GroupBox();
            grpImap.Text = "Receive Email (IMAP)";
            grpImap.Location = new System.Drawing.Point(545, 230);
            grpImap.Size = new System.Drawing.Size(500, 395);

            lblImapServer = new System.Windows.Forms.Label();
            lblImapServer.Text = "IMAP Server:";
            lblImapServer.Location = new System.Drawing.Point(15, 25);
            lblImapServer.AutoSize = true;

            txtImapServer = new System.Windows.Forms.TextBox();
            txtImapServer.Text = "imap.gmail.com";
            txtImapServer.Location = new System.Drawing.Point(15, 45);
            txtImapServer.Size = new System.Drawing.Size(220, 23);

            lblImapPort = new System.Windows.Forms.Label();
            lblImapPort.Text = "Port:";
            lblImapPort.Location = new System.Drawing.Point(245, 25);
            lblImapPort.AutoSize = true;

            txtImapPort = new System.Windows.Forms.TextBox();
            txtImapPort.Text = "993";
            txtImapPort.Location = new System.Drawing.Point(245, 45);
            txtImapPort.Size = new System.Drawing.Size(60, 23);

            lblImapUser = new System.Windows.Forms.Label();
            lblImapUser.Text = "Email:";
            lblImapUser.Location = new System.Drawing.Point(15, 72);
            lblImapUser.AutoSize = true;

            txtImapUser = new System.Windows.Forms.TextBox();
            txtImapUser.Location = new System.Drawing.Point(15, 92);
            txtImapUser.Size = new System.Drawing.Size(220, 23);

            lblImapPass = new System.Windows.Forms.Label();
            lblImapPass.Text = "App Password:";
            lblImapPass.Location = new System.Drawing.Point(245, 72);
            lblImapPass.AutoSize = true;

            txtImapPass = new System.Windows.Forms.TextBox();
            txtImapPass.Location = new System.Drawing.Point(245, 92);
            txtImapPass.Size = new System.Drawing.Size(240, 23);
            txtImapPass.UseSystemPasswordChar = true;

            btnReceiveEmail = new System.Windows.Forms.Button();
            btnReceiveEmail.Text = "📥 Download Emails";
            btnReceiveEmail.Location = new System.Drawing.Point(15, 125);
            btnReceiveEmail.Size = new System.Drawing.Size(470, 35);
            btnReceiveEmail.BackColor = System.Drawing.Color.FromArgb(100, 65, 165);
            btnReceiveEmail.ForeColor = System.Drawing.Color.White;
            btnReceiveEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReceiveEmail.Click += new System.EventHandler(this.btnReceiveEmail_Click);

            lblEmails = new System.Windows.Forms.Label();
            lblEmails.Text = "Received Emails (click to copy into Input Text):";
            lblEmails.Location = new System.Drawing.Point(15, 168);
            lblEmails.AutoSize = true;

            lstEmails = new System.Windows.Forms.ListBox();
            lstEmails.Location = new System.Drawing.Point(15, 188);
            lstEmails.Size = new System.Drawing.Size(470, 195);
            lstEmails.HorizontalScrollbar = true;
            lstEmails.SelectedIndexChanged += new System.EventHandler(this.lstEmails_SelectedIndexChanged);

            grpImap.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblImapServer, txtImapServer, lblImapPort, txtImapPort,
                lblImapUser, txtImapUser, lblImapPass, txtImapPass,
                btnReceiveEmail, lblEmails, lstEmails
            });


            statusStrip = new System.Windows.Forms.StatusStrip();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            lblStatus.Text = "Ready";
            statusStrip.Items.Add(lblStatus);


            lblAlphabet = new System.Windows.Forms.Label();
            lblAlphabet.Text = "Turkish Alphabet (29): A B C Ç D E F G Ğ H I İ J K L M N O Ö P R S Ş T U Ü V Y Z";
            lblAlphabet.Location = new System.Drawing.Point(12, 540);
            lblAlphabet.AutoSize = true;
            lblAlphabet.ForeColor = System.Drawing.Color.Gray;
            lblAlphabet.Font = new System.Drawing.Font("Consolas", 8.5F);


            this.Controls.Add(grpCipher);
            this.Controls.Add(grpSmtp);
            this.Controls.Add(grpImap);
            this.Controls.Add(statusStrip);
            this.Controls.Add(lblAlphabet);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion


        private System.Windows.Forms.GroupBox grpCipher;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblKey1;
        private System.Windows.Forms.TextBox txtKey1;
        private System.Windows.Forms.Label lblKey2;
        private System.Windows.Forms.TextBox txtKey2;
        private System.Windows.Forms.Label lblKey3;
        private System.Windows.Forms.TextBox txtKey3;
        private System.Windows.Forms.Label lblKey4;
        private System.Windows.Forms.TextBox txtKey4;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.Button btnDecrypt;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;


        private System.Windows.Forms.GroupBox grpSmtp;
        private System.Windows.Forms.Label lblSmtpServer;
        private System.Windows.Forms.TextBox txtSmtpServer;
        private System.Windows.Forms.Label lblSmtpPort;
        private System.Windows.Forms.TextBox txtSmtpPort;
        private System.Windows.Forms.Label lblSmtpUser;
        private System.Windows.Forms.TextBox txtSmtpUser;
        private System.Windows.Forms.Label lblSmtpPass;
        private System.Windows.Forms.TextBox txtSmtpPass;
        private System.Windows.Forms.Label lblRecipient;
        private System.Windows.Forms.TextBox txtRecipient;
        private System.Windows.Forms.Button btnSendEmail;


        private System.Windows.Forms.GroupBox grpImap;
        private System.Windows.Forms.Label lblImapServer;
        private System.Windows.Forms.TextBox txtImapServer;
        private System.Windows.Forms.Label lblImapPort;
        private System.Windows.Forms.TextBox txtImapPort;
        private System.Windows.Forms.Label lblImapUser;
        private System.Windows.Forms.TextBox txtImapUser;
        private System.Windows.Forms.Label lblImapPass;
        private System.Windows.Forms.TextBox txtImapPass;
        private System.Windows.Forms.Button btnReceiveEmail;
        private System.Windows.Forms.Label lblEmails;
        private System.Windows.Forms.ListBox lstEmails;


        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Label lblAlphabet;
        private System.Windows.Forms.Button btnGenerateRSA;
    }
}
