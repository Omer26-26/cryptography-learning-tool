using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MailKit.Net.Smtp;
using MailKit.Net.Imap;
using MailKit;
using MimeKit;

namespace CryptographyLearningTool
{
    public partial class Form1 : Form
    {

        private List<string> emailBodies = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }




        private void cmbMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmbMethod.SelectedIndex;
            txtKey1.Clear();
            txtKey2.Clear();

            switch (idx)
            {
                case 0:
                    lblKey1.Text = "Key (k):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = false; txtKey2.Visible = false;
                    break;
                case 1:
                    lblKey1.Text = "Key (a):";
                    lblKey2.Text = "Key (b):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = true; txtKey2.Visible = true;
                    break;
                case 2:
                    lblKey1.Text = "Key Alphabet (29 letters):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = false; txtKey2.Visible = false;
                    break;
                case 3:
                    lblKey1.Text = "Column Count (k):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = false; txtKey2.Visible = false;
                    break;
                case 4:
                    lblKey1.Text = "Permutation (e.g. 2,0,3,1):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = false; txtKey2.Visible = false;
                    break;
                case 5:
                    lblKey1.Text = "Row count:";
                    lblKey2.Text = "Column count:";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = true; txtKey2.Visible = true;
                    break;
                case 6:
                    lblKey1.Text = "Rail count:";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = false; txtKey2.Visible = false;
                    break;
                case 7:
                    lblKey1.Text = "Key Word:";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = false; txtKey2.Visible = false;
                    break;
                case 8:
                    lblKey1.Text = "Matrix Size (2 or 3):";
                    lblKey2.Text = "Matrix Values (e.g. 3,3,2,5):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = true; txtKey2.Visible = true;
                    break;
                case 9:
                    lblKey1.Text = "Upper-Right Alphabet (30 letters):";
                    lblKey2.Text = "Lower-Left Alphabet (30 letters):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = true; txtKey2.Visible = true;

                    txtKey1.Text = "MPJŞVÜXYRGZUDNCSÖOKEIHATĞBLFİÇ";
                    txtKey2.Text = "HTFNJUÜSLBVPOIEÇYAÖCZGŞMĞRXDİK";
                    break;
                case 10:
                    lblKey1.Text = "Key (e):";
                    lblKey2.Text = "Private Key (d):";
                    lblKey3.Text = "Prime Number (p):";
                    lblKey4.Text = "Prime Number (q):";
                    lblKey1.Visible = true; txtKey1.Visible = true;
                    lblKey2.Visible = true; txtKey2.Visible = true;
                    lblKey3.Visible = true; txtKey3.Visible = true;
                    lblKey4.Visible = true; txtKey4.Visible = true;
                    btnGenerateRSA.Visible = true;
                    break;
            }

            if (idx != 10)
            {
                btnGenerateRSA.Visible = false;
                lblKey3.Visible = false; txtKey3.Visible = false;
                lblKey4.Visible = false; txtKey4.Visible = false;
            }
        }




        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtInput.Text;
                string result = "";
                int idx = cmbMethod.SelectedIndex;

                switch (idx)
                {
                    case 0:
                        result = CipherEngine.CaesarEncrypt(input, int.Parse(txtKey1.Text));
                        break;
                    case 1:
                        result = CipherEngine.AffineEncrypt(input, int.Parse(txtKey1.Text), int.Parse(txtKey2.Text));
                        break;
                    case 2:
                        result = CipherEngine.SubstitutionEncrypt(input, txtKey1.Text);
                        break;
                    case 3:
                        result = CipherEngine.NumberKeyEncrypt(input, int.Parse(txtKey1.Text));
                        break;
                    case 4:
                        result = CipherEngine.PermutationEncrypt(input, CipherEngine.ParsePermutation(txtKey1.Text));
                        break;
                    case 5:
                        result = CipherEngine.RouteEncrypt(input, int.Parse(txtKey1.Text), int.Parse(txtKey2.Text));
                        break;
                    case 6:
                        result = CipherEngine.ZigzagEncrypt(input, int.Parse(txtKey1.Text));
                        break;
                    case 7:
                        result = CipherEngine.VigenereEncrypt(input, txtKey1.Text);
                        break;
                    case 8:
                        int[] hillKeyE = CipherEngine.ParsePermutation(txtKey2.Text);
                        result = CipherEngine.HillTransform(input, hillKeyE, true);
                        break;
                    case 9:
                        result = CipherEngine.FourSquareEncrypt(input, txtKey1.Text, txtKey2.Text);
                        break;
                    case 10:
                        result = ApplyRsaDemo(input, true);
                        break;
                }

                txtOutput.Text = result;
                lblStatus.Text = "Encryption completed.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Encryption Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtInput.Text;
                string result = "";
                int idx = cmbMethod.SelectedIndex;

                switch (idx)
                {
                    case 0:
                        result = CipherEngine.CaesarDecrypt(input, int.Parse(txtKey1.Text));
                        break;
                    case 1:
                        result = CipherEngine.AffineDecrypt(input, int.Parse(txtKey1.Text), int.Parse(txtKey2.Text));
                        break;
                    case 2:
                        result = CipherEngine.SubstitutionDecrypt(input, txtKey1.Text);
                        break;
                    case 3:
                        if (int.TryParse(txtKey1.Text, out int keyValue))
                        {
                            result = CipherEngine.NumberKeyDecrypt(input, keyValue);
                        }
                        else
                        {
                            MessageBox.Show("Enter a valid number for the key.", "Error");
                            return;
                        }
                        break;
                    case 4:
                        result = CipherEngine.PermutationDecrypt(input, CipherEngine.ParsePermutation(txtKey1.Text));
                        break;
                    case 5:
                        result = CipherEngine.RouteDecrypt(input, int.Parse(txtKey1.Text), int.Parse(txtKey2.Text));
                        break;
                    case 6:
                        result = CipherEngine.ZigzagDecrypt(input, int.Parse(txtKey1.Text));
                        break;
                    case 7:
                        result = CipherEngine.VigenereDecrypt(input, txtKey1.Text);
                        break;
                    case 8:
                        int[] hillKeyD = CipherEngine.ParsePermutation(txtKey2.Text);
                        result = CipherEngine.HillTransform(input, hillKeyD, false);
                        break;
                    case 9:
                        result = CipherEngine.FourSquareDecrypt(input, txtKey1.Text, txtKey2.Text);
                        break;
                    case 10:
                        result = ApplyRsaDemo(input, false);
                        break;
                }

                txtOutput.Text = result;
                lblStatus.Text = "Decryption completed.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Decryption Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtOutput.Text))
                {
                    MessageBox.Show("Encrypt a message first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Cryptography Learning Tool", txtSmtpUser.Text));
                message.To.Add(new MailboxAddress("Recipient", txtRecipient.Text));
                message.Subject = "Encrypted Message";

                message.Body = new TextPart("plain") { Text = txtOutput.Text };

                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    client.Connect(txtSmtpServer.Text, int.Parse(txtSmtpPort.Text), MailKit.Security.SecureSocketOptions.StartTls);
                    client.Authenticate(txtSmtpUser.Text, txtSmtpPass.Text);
                    client.Send(message);
                    client.Disconnect(true);
                }

                lblStatus.Text = "Email sent successfully!";
                MessageBox.Show("Email sent!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email could not be sent:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnReceiveEmail_Click(object sender, EventArgs e)
        {
            try
            {
                lstEmails.Items.Clear();
                emailBodies.Clear();

                using (var client = new ImapClient())
                {
                    client.Connect(txtImapServer.Text, int.Parse(txtImapPort.Text), true);
                    client.Authenticate(txtImapUser.Text, txtImapPass.Text);

                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadOnly);


                    for (int i = inbox.Count - 1; i >= 0; i--)
                    {
                        var msg = inbox.GetMessage(i);
                        string subject = msg.Subject ?? "(No subject)";
                        string from = msg.From.ToString();
                        string date = msg.Date.LocalDateTime.ToString("dd.MM.yyyy HH:mm");
                        string body = msg.TextBody ?? "";
                        body = body.Trim();

                        lstEmails.Items.Add($"[{date}] {from} — {subject}");
                        emailBodies.Add(body);
                    }

                    client.Disconnect(true);
                }

                lblStatus.Text = $"{lstEmails.Items.Count} emails downloaded.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email could not be downloaded:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void lstEmails_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = lstEmails.SelectedIndex;
            if (idx >= 0 && idx < emailBodies.Count)
            {
                txtInput.Text = emailBodies[idx];
                lblStatus.Text = "Email text was copied into Input Text. Select a method and key, then click Decrypt.";
            }
        }

        private void btnGenerateRSA_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtKey3.Text)) txtKey3.Text = "5";
            if (string.IsNullOrWhiteSpace(txtKey4.Text)) txtKey4.Text = "7";

            if (!long.TryParse(txtKey3.Text.Trim(), out long p) || p <= 1 ||
                !long.TryParse(txtKey4.Text.Trim(), out long q) || q <= 1)
            {
                MessageBox.Show("Enter valid prime numbers (p and q).", "Error");
                return;
            }


            if (string.IsNullOrWhiteSpace(txtKey1.Text))
                txtKey1.Text = "5";

            if (!long.TryParse(txtKey1.Text.Trim(), out long eVal) || eVal <= 0)
            {
                MessageBox.Show("Enter a valid value for 'e'.", "Error");
                return;
            }

            long phi = (p - 1) * (q - 1);
            if (Gcd(eVal, phi) != 1)
            {
                MessageBox.Show($"e={eVal} is not coprime with phi={phi}!\nChoose another value for 'e'.", "Error");
                return;
            }

            long d = ModularInverseLong(eVal, phi);
            txtKey2.Text = d.ToString();
            lblStatus.Text = $"e={eVal}, d={d} was calculated. Using p={p}, q={q} (n={p * q}).";
        }




        public string ApplyRsaDemo(string text, bool encrypt)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            try
            {

                long p = 5, q = 7, e = 0, d = 0;
                long.TryParse(txtKey3.Text.Trim(), out p);
                long.TryParse(txtKey4.Text.Trim(), out q);
                long.TryParse(txtKey1.Text.Trim(), out e);
                long.TryParse(txtKey2.Text.Trim(), out d);

                if (p <= 1) p = 5;
                if (q <= 1) q = 7;

                long n = p * q;


                if (d <= 0 && e > 0)
                {
                    long phi = (p - 1) * (q - 1);
                    d = ModularInverseLong(e, phi);
                    txtKey2.Text = d.ToString();
                }

                if (n <= 0) return "Error: 'n' must be greater than zero!";

                if (encrypt)
                {
                    if (e <= 0) return "Error: enter a valid 'e' for encryption!";

                    List<string> results = new List<string>();
                    foreach (char letter in text)
                    {
                        string asciiStr = ((int)letter).ToString();
                        foreach (char digitChar in asciiStr)
                        {
                            long digit = long.Parse(digitChar.ToString());
                            long encryptedDigit = ModPowDemo(digit, e, n);
                            results.Add(encryptedDigit.ToString("D2"));
                        }
                    }
                    return string.Join(" ", results);
                }
                else
                {
                    if (d <= 0) return "Error: enter a valid 'd' for decryption!";

                    string[] parts = text.Split(new char[] { ' ', ',', '|', ';', '-' }, StringSplitOptions.RemoveEmptyEntries);
                    string combinedAscii = "";
                    string fullResult = "";

                    foreach (string part in parts)
                    {
                        if (long.TryParse(part.Trim(), out long c))
                        {
                            long m = ModPowDemo(c, d, n);
                            combinedAscii += m.ToString();

                            if (combinedAscii.Length >= 2)
                            {
                                if (int.TryParse(combinedAscii, out int asciiCode))
                                {
                                    if (asciiCode >= 32)
                                    {
                                        fullResult += (char)asciiCode;
                                        combinedAscii = "";
                                    }
                                }
                            }
                        }
                    }
                    return fullResult;
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        private long ModularInverseLong(long a, long m)
        {
            long m0 = m, t, q;
            long x0 = 0, x1 = 1;

            if (m == 1) return 0;

            while (a > 1)
            {
                if (m == 0) return 0;
                q = a / m;
                t = m;
                m = a % m;
                a = t;
                t = x0;
                x0 = x1 - q * x0;
                x1 = t;
            }

            if (x1 < 0) x1 += m0;
            return x1;
        }

        private long Gcd(long a, long b)
        {
            while (b != 0)
            {
                long t = b;
                b = a % b;
                a = t;
            }
            return a;
        }

        private long ModPowDemo(long taban, long us, long mod)
        {
            long result = 1;
            taban %= mod;
            while (us > 0)
            {
                if (us % 2 == 1) result = (result * taban) % mod;
                taban = (taban * taban) % mod;
                us /= 2;
            }
            return result;
        }
    }
}
