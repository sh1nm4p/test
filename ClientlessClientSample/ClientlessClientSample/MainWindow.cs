using ClientlessClientSample.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientlessClientSample
{
    public partial class MainWindow : Form
    {

        Loader m_loader;
        Proxy m_proxy;

        public MainWindow()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;

            m_loader = new Loader();

            m_proxy = new Proxy();
            m_proxy.Log += m_proxy_Log;
            m_proxy.Listen();
        }

        void m_proxy_Log(string text)
        {
            lbLog.Items.Add(text);
            lbLog.SetSelected(lbLog.Items.Count - 1, true);
        }

        private void btnBrowsePath_Click(object sender, EventArgs e)
        {
            var result = fbdSilkroadPath.ShowDialog(this);
            if (result == System.Windows.Forms.DialogResult.OK)
                tbSilkroadPath.Text = fbdSilkroadPath.SelectedPath;
            if (ValidateSilkroadPath(tbSilkroadPath.Text))
            {
                tbSilkroadPath.BackColor = Color.Lime;
            }
            else
            {
                tbSilkroadPath.BackColor = Color.Red;
            }
        }


        private bool ValidateSilkroadPath(string path)
        {
            bool isValid = true;
            if (!System.IO.File.Exists(path + "\\sro_client.exe"))
                isValid = false;

            if (!System.IO.File.Exists(path + "\\Media.pk2"))
                isValid = false;

            if (!System.IO.File.Exists(path + "\\Data.pk2"))
                isValid = false;

            return isValid;
        }


        private void btnConnectGateway_Click(object sender, EventArgs e)
        {
            groupGateway.Enabled = false;
            m_proxy.PerformClientless(tbIP.Text, Convert.ToUInt16(tbPort.Text), Convert.ToUInt32(tbVersion.Text), Convert.ToByte(tbLocal.Text));
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            groupLogin.Enabled = false;
            m_proxy.SendLogin(tbUsername.Text, tbPassword.Text, (Shard)cbServer.SelectedItem);
        }

        private void btnSendCaptcha_Click(object sender, EventArgs e)
        {
            groupImageCode.Enabled = false;
            m_proxy.SendCaptcha(tbCaptchaInput.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            m_proxy.GatewayIP = tbIP.Text;
            m_proxy.GatewayPort = Convert.ToUInt16(tbPort.Text);
            m_proxy.ClientLocal = Convert.ToByte(tbLocal.Text);
            m_proxy.ClientVersion = Convert.ToUInt32(tbVersion.Text);
            m_loader.StartClient(tbSilkroadPath.Text, m_proxy.LocalPort, m_proxy.ClientLocal);
        }

        private void btnPerformClientlessClient_Click(object sender, EventArgs e)
        {
            m_loader.StartClient(tbSilkroadPath.Text, m_proxy.LocalPort, m_proxy.ClientLocal);
            m_proxy.SendUseReturnScroll();
        }

        private void btnSelectCharacter_Click(object sender, EventArgs e)
        {
            m_proxy.SendCharacterSelection((Character)cbCharacter.SelectedItem);
        }

        private void cbCharacter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCharacter.SelectedItem != null)
            {
                btnSelectCharacter.Enabled = true;
            }
            else
            {
                btnSelectCharacter.Enabled = false;
            }
        }

        int returnScrollTime;
        System.Timers.Timer tmrScroll;

        public void ReturnScrollStarted()
        {
            returnScrollTime = 0;
            progressBar1.Value = 0;

            tmrScroll = new System.Timers.Timer(1000);
            tmrScroll.Elapsed += tmrScroll_Elapsed;
            tmrScroll.Start();
        }

        void tmrScroll_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            returnScrollTime++;
            progressBar1.Value = Convert.ToInt32((double)returnScrollTime / 30.0 * 100.0);
            if (returnScrollTime >= 30)
            {
                tmrScroll.Stop();
                tmrScroll.Dispose();
            }
        }
    }
}
