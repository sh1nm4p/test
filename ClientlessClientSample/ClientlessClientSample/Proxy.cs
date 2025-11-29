using ClientlessClientSample.Objects;
using SRProxyNET;
using SRProxyNET.Network;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientlessClientSample
{
    public class Proxy
    {
        //!!! CrossThreaded !!!
        public delegate void LogEventHandler(string text);
        public event LogEventHandler Log;

        #region Gateway Fields

        private Server m_gatewaySocket;

        private string m_GatewayIP;
        public string GatewayIP
        {
            get { return m_GatewayIP; }
            set { m_GatewayIP = value; }
        }

        private ushort m_GatewayPort;
        public ushort GatewayPort
        {
            get { return m_GatewayPort; }
            set { m_GatewayPort = value; }
        }

        private bool m_GatewayConnected;
        public bool GatewayConnected
        {
            get { return m_GatewayConnected; }
            set { m_GatewayConnected = value; }
        }

        #endregion

        #region Agent Fields

        private Server m_agentSocket;

        private string m_AgentIP;
        public string AgentIP
        {
            get { return m_AgentIP; }
            set { m_AgentIP = value; }
        }

        private ushort m_AgentPort;
        public ushort AgentPort
        {
            get { return m_AgentPort; }
            set { m_AgentPort = value; }
        }

        private bool m_AgentConnected;
        public bool AgentConnected
        {
            get { return m_AgentConnected; }
            set { m_AgentConnected = value; }
        }

        #endregion

        #region Client Fields

        private Client m_clientSocket;

        private uint m_ClientVersion;
        public uint ClientVersion
        {
            get { return m_ClientVersion; }
            set { m_ClientVersion = value; }
        }

        private byte m_ClientLocal;
        public byte ClientLocal
        {
            get { return m_ClientLocal; }
            set { m_ClientLocal = value; }
        }

        private bool m_ClientConnected;
        public bool ClientConnected
        {
            get { return m_ClientConnected; }
        }

        private ushort m_LocalPort;
        public ushort LocalPort
        {
            get { return m_LocalPort; }
            set { m_LocalPort = value; }
        }

        #endregion

        private bool m_Clientless;
        private bool m_SwitchClient;
        private bool m_ConnectToAgent;

        private bool m_ClientWaitingForData;
        private bool m_ClientWatingForFinish;

        #region 0x6102/0x6103 logindata storage

        private uint m_SessionID;
        private string m_Username;
        private string m_Password;
        private ushort m_ServerID;

        #endregion

        public Proxy()
        {
            m_gatewaySocket = new Server();
            m_gatewaySocket.Connected += m_gatewaySocket_Connected;
            m_gatewaySocket.Disconnected += m_gatewaySocket_Disconnected;
            m_gatewaySocket.Kicked += m_gatewaySocket_Kicked;
            m_gatewaySocket.PacketReceived += m_gatewaySocket_PacketReceived;

            m_agentSocket = new Server();
            m_agentSocket.Connected += m_agentSocket_Connected;
            m_agentSocket.Disconnected += m_agentSocket_Disconnected;
            m_agentSocket.Kicked += m_agentSocket_Kicked;
            m_agentSocket.PacketReceived += m_agentSocket_PacketReceived;

            m_clientSocket = new Client();
            m_clientSocket.Connected += m_clientSocket_Connected;
            m_clientSocket.Disconnected += m_clientSocket_Disconnected;
            m_clientSocket.PacketReceived += m_clientSocket_PacketReceived;
        }

        public void PerformClientless(string GatewayIP, ushort GatewayPort, uint ClientVersion, byte ClientLocal)
        {
            m_GatewayIP = GatewayIP;
            m_GatewayPort = GatewayPort;
            m_ClientVersion = ClientVersion;
            m_ClientLocal = ClientLocal;

            m_Clientless = true; //FLAG CLIENTLESS

            m_gatewaySocket.Connect(m_GatewayIP, m_GatewayPort);
        }

        internal void Connect(string GatewayIP, ushort GatewayPort, uint ClientVersion, byte ClientLocal)
        {
            m_GatewayIP = GatewayIP;
            m_GatewayPort = GatewayPort;
            m_ClientVersion = ClientVersion;
            m_ClientLocal = ClientLocal;

            m_Clientless = false; //FLAG CLIENTLESS

            m_gatewaySocket.Connect(m_GatewayIP, m_GatewayPort);
        }

        public void SendLogin(string username, string password, Shard Server)
        {
            //[C -> S][6102][22 bytes][Enc]
            //16 //Local
            //06 00 //UsernameLenght
            //64 61 78 74 65 72 //Username
            //09 00 //PasswordLenght
            //31 33 62 69 74 74 65 32 34 //Password
            //40 00  //ShardID                     

            m_Username = username;
            m_Password = password;
            m_ServerID = Server.ID;

            Packet packet = new Packet(0x6102, true);
            packet.WriteByte(m_ClientLocal);
            packet.WriteAscii(m_Username);
            packet.WriteAscii(m_Password);
            packet.WriteUShort(m_ServerID);
            packet.Lock();

            m_gatewaySocket.Send(packet);
        }

        public void SendCaptcha(string captcha)
        {
            Packet packet = new Packet(0x6323);
            packet.WriteAscii(captcha);
            packet.Lock();
            m_gatewaySocket.Send(packet);
        }

        public void Listen()
        {
            ushort testPort = 16000;
            bool validPort = false;
            System.Net.Sockets.Socket socket = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp);
            do
            {
                try
                {
                    socket.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Loopback, testPort));
                    m_LocalPort = testPort;
                    validPort = true;
                }
                catch { testPort++; }

            } while (!validPort);
            socket.Close();
            socket = null;

            m_clientSocket.Listen(m_LocalPort);
        }

        #region Gateway-EventHandlers

        void m_gatewaySocket_PacketReceived(Packet packet)
        {
            if (m_Clientless)
            {
                if (!m_SwitchClient)  //Clientless connection packets should end up here
                {
                    #region Request Patches

                    if (packet.Opcode == 0x2001)
                    {
                        //Generate the Patchverification
                        Packet response = new Packet(0x6100, true);
                        response.WriteByte(m_ClientLocal);
                        response.WriteAscii("SR_Client"); //ServiceName
                        response.WriteUInt(m_ClientVersion);

                        m_gatewaySocket.Send(response);
                    }

                    #endregion

                    #region Request the Serverlist.

                    if (packet.Opcode == 0xA100)
                    {
                        byte errorCode = packet.ReadByte();
                        if (errorCode == 1) //Success
                        {
                            Packet response = new Packet(0x6101, true);
                            m_gatewaySocket.Send(response);
                        }
                        else
                        {
                            Console.WriteLine("There is an update or you are using an invalid silkroad version.");
                        }
                    }

                    #endregion

                    #region Reconnect to AgentServer on successfull login

                    if (packet.Opcode == 0xA102)
                    {
                        byte result = packet.ReadByte();
                        if (result == 1)
                        {
                            m_SessionID = packet.ReadUInt();
                            m_AgentIP = packet.ReadAscii();
                            m_AgentPort = packet.ReadUShort();
                            //doAgentServerConnect = true;                        

                            m_gatewaySocket.Disconnect();
                            m_agentSocket.Connect(m_AgentIP, m_AgentPort);
                        }
                    }

                    #endregion

                    #region ServerList

                    if (packet.Opcode == 0xA101)
                    {

                        //GlobalServer
                        bool nextGlobalServer = packet.ReadBool();
                        do
                        {
                            packet.ReadByte(); //GlobalOperationID
                            packet.ReadAscii(); //GlobalOperationName

                            nextGlobalServer = packet.ReadBool();
                        } while (nextGlobalServer);

                        //ShardList
                        ObjectCollection.ShardList = new List<Objects.Shard>();
                        bool nextShard = packet.ReadBool();
                        do
                        {
                            ObjectCollection.ShardList.Add(new Shard(packet));
                            nextShard = packet.ReadBool();
                        } while (nextShard);

                        Program.main.cbServer.Items.AddRange(ObjectCollection.ShardList.ToArray());
                    }

                    #endregion

                    #region ImageCode/Login

                    //ImageCode Challenge
                    if (packet.Opcode == 0x2322)
                    {
                        var captcha = Captcha.GeneratePacketCaptcha(packet);
                        Captcha.SaveCaptchaToBMP(captcha, Environment.CurrentDirectory + "\\captcha.bmp");
                        Program.main.picCaptcha.Image = Bitmap.FromFile(Environment.CurrentDirectory + "\\captcha.bmp");
                        Program.main.groupImageCode.Enabled = true;
                    }

                    //ImageCode Response
                    if (packet.Opcode == 0xA323)
                    {
                        var result = packet.ReadByte();
                        if (result != 1)
                        {
                            Program.main.groupImageCode.Enabled = true;
                        }
                    }

                    #endregion
                } //Else? Else would be clientless and switching client, you could implement Gateway Clientless->Client function, but thats kinda useless.       
            }
            else //Proxy Mode - Forwarding Packets between Client and Server
            {
                #region Redirect client to local AgentListener

                if (packet.Opcode == 0xA102)
                {
                    byte result = packet.ReadByte();
                    if (result == 1)
                    {
                        m_SessionID = packet.ReadUInt();
                        m_AgentIP = packet.ReadAscii();
                        m_AgentPort = packet.ReadUShort();


                        //Create fake response for Client to redirect to localIP/localPort
                        Packet response = new Packet(0xA102, true);
                        response.WriteByte(result);
                        response.WriteUInt(m_SessionID);
                        response.WriteAscii(System.Net.IPAddress.Loopback.ToString());
                        response.WriteUShort(m_LocalPort);
                        response.Lock();
                        m_ConnectToAgent = true;
                        packet = response;
                    }
                    else
                    {
                        Program.main.groupLogin.Enabled = true;
                    }
                }

                #endregion

                m_clientSocket.Send(packet);
            }
        }

        void m_gatewaySocket_Kicked()
        {
            m_GatewayConnected = false;
            m_gatewaySocket.Disconnect();
            m_clientSocket.Disconnect();

            if (Log != null)
            {
                Log("Gateway kicked");
            }
        }

        void m_gatewaySocket_Disconnected()
        {
            m_GatewayConnected = false;

            if (Log != null)
            {
                Log("Gateway disconnected");
            }
        }

        void m_gatewaySocket_Connected(string ip, ushort port)
        {
            m_GatewayConnected = true;

            if (Log != null)
            {
                Log(string.Format("GatewaySocket connected to {0}:{1}", ip, port));
            }

            ///!!! CrossThreading !!!
            Program.main.groupLogin.Enabled = true;
        }

        #endregion

        #region Agent-EventHandlers

        void m_agentSocket_PacketReceived(Packet packet)
        {
            if (m_Clientless)
            {
                if (!m_SwitchClient) //Normal Clientless connection should end up here
                {
                    #region Login

                    if (packet.Opcode == 0x6005)
                    {
                        Packet response = new Packet(0x6103, true);
                        response.WriteUInt(m_SessionID);
                        response.WriteAscii(m_Username);
                        response.WriteAscii(m_Password);
                        response.WriteByte(m_ClientLocal);

                        Random random = new Random();
                        byte[] MAC = new byte[6];
                        random.NextBytes(MAC);
                        response.WriteByteArray(MAC);
                        response.Lock();

                        m_agentSocket.Send(response);
                    }


                    if (packet.Opcode == 0xA103)
                    {
                        var sucess = packet.ReadByte();
                        if (sucess == 1)
                        {
                            Packet response = new Packet(0x7007);
                            response.WriteByte(2);
                            response.Lock();

                            m_agentSocket.Send(response);
                        }
                        else
                        {
                            ///!!! CrossThreading !!!
                            Program.main.groupLogin.Enabled = true;
                        }
                    }

                    #endregion

                    #region CharacterSelection

                    if (packet.Opcode == 0xB007)
                    {
                        byte type = packet.ReadByte();
                        if (type == 2)
                        {
                            byte sucess = packet.ReadByte();
                            if (sucess == 1)
                            {
                                Program.main.groupCharacterSelection.Enabled = true;
                                ObjectCollection.CharacterList = new List<Character>();

                                byte characterCount = packet.ReadByte();
                                for (byte i = 0; i < characterCount; i++)
                                {
                                    ObjectCollection.CharacterList.Add(new Character(packet));
                                }

                                ///!!! CrossThreading !!!
                                Program.main.cbCharacter.Items.Clear();
                                Program.main.cbCharacter.Items.AddRange(ObjectCollection.CharacterList.ToArray());
                            }
                        }
                    }

                    #endregion

                    #region Ingame

                    if (packet.Opcode == 0x3020)
                    {
                        Packet response = new Packet(0x3012);
                        m_agentSocket.Send(response);
                        Packet response2 = new Packet(0x750E); //CLIENT_REQUEST_WEATHER
                        m_agentSocket.Send(response2);
                    }


                    if (packet.Opcode == 0x34A6) //End CharacterData
                    {
                        ///!!! CrossThreading !!!
                        Program.main.groupClientlessClient.Enabled = true;
                        Program.main.lblStatus.Text = "Clientless conncetion established. Please use a ReturnScroll";
                    }

                    if (packet.Opcode == 0xB04C)
                    {
                        byte sucess = packet.ReadByte();
                        if (sucess == 1)
                        {
                            ///!!! CrossThreading !!!
                            Program.main.lblStatus.Text = "Waiting for Return Scroll";
                            Program.main.ReturnScrollStarted();
                        }
                        else
                        {
                            ///!!! CrossThreading !!!
                            Program.main.lblStatus.Text = "ReturnScroll faild, please check Slot (NO INSTANT-RETURN-SCROLLS SIPPORTED YET)";
                        }
                    }

                    #endregion

                }
                else //For SwitchingService
                {
                    #region Ingame

                    //Teleport Request
                    if (packet.Opcode == 0x30D2)
                    {

                        //Wait for Client
                        //!!! Create Callback here, because this would freeze the thread resulting in connection lost when taking too long!!!
                        while (m_ClientWaitingForData == false && m_ClientWatingForFinish == false)
                        {
                            System.Threading.Thread.Sleep(1);
                        }

                        //Client is ready
                        if (m_ClientWaitingForData)
                        {
                            //Accept Teleport
                            Packet respone = new Packet(0x34B6);
                            m_agentSocket.Send(respone);

                            m_ClientWatingForFinish = true;

                            //!!! CrossThreading!!!
                            Program.main.lblStatus.Text = "Waiting for Teleport to finish";
                        }
                    }

                    //Incoming CharacterData
                    if (packet.Opcode == 0x34A5)
                    {
                        if (m_ClientWatingForFinish)
                        {
                            m_SwitchClient = false;
                            m_Clientless = false;

                            //!!! CrossThreading!!!
                            Program.main.lblStatus.Text = "Sucessfully switched";
                        }
                    }

                    #endregion
                }
            }
            else //Proxy Mode - Forwarding Packets between Client and Server
            {
                m_clientSocket.Send(packet);
            }
        }

        void m_agentSocket_Kicked()
        {
            m_AgentConnected = false;
            m_agentSocket.Disconnect();
            m_clientSocket.Disconnect();
            if (Log != null)
            {
                Log("Agent kicked");
            }
        }

        void m_agentSocket_Disconnected()
        {
            m_AgentConnected = false;
            if (Log != null)
            {
                Log("Agent disconnected");
            }
        }

        void m_agentSocket_Connected(string ip, ushort port)
        {
            m_AgentConnected = true;
            if (Log != null)
            {
                Log(string.Format("AgentServer connected to {0}:{1}", ip, port));
            }
        }

        #endregion

        #region Client-EventHandlers

        byte m_AgentLoginFixCounter;

        void m_clientSocket_PacketReceived(Packet packet)
        {
            //For ClientlessSwitcher
            if (m_SwitchClient)
            {
                #region Fake Client

                #region 0x2001
                if (packet.Opcode == 0x2001)
                {

                    //[S -> C][2001][16 bytes]
                    //0D 00 47 61 74 65 77 61 79 53 65 72 76 65 72 00   ..GatewayServer.
                    Packet response = new Packet(0x2001);
                    if (!m_ConnectToAgent)
                    {
                        response.WriteAscii("GatewayServer");
                    }
                    else
                    {
                        response.WriteAscii("AgentServer");
                        m_ConnectToAgent = false;
                    }
                    response.WriteByte(0); //Client-Connection
                    response.Lock();
                    m_clientSocket.Send(response);

                    //S->P:2005 Data:01 00 01 BA 02 05 00 00 00 02
                    response = new Packet(0x2005, false, true);
                    response.WriteByte(0x01);
                    response.WriteByte(0x00);
                    response.WriteByte(0x01);
                    response.WriteByte(0xBA);
                    response.WriteByte(0x02);
                    response.WriteByte(0x05);
                    response.WriteByte(0x00);
                    response.WriteByte(0x00);
                    response.WriteByte(0x00);
                    response.WriteByte(0x02);
                    response.Lock();
                    m_clientSocket.Send(response);

                    //S->P:6005 Data:03 00 02 00 02
                    response = new Packet(0x6005, false, true);
                    response.WriteByte(0x03);
                    response.WriteByte(0x00);
                    response.WriteByte(0x02);
                    response.WriteByte(0x00);
                    response.WriteByte(0x02);
                    response.Lock();
                    m_clientSocket.Send(response);
                }
                #endregion

                #region 0x6100
                if (packet.Opcode == 0x6100)
                {
                    byte local = packet.ReadByte();
                    string client = packet.ReadAscii();
                    uint version = packet.ReadUInt();

                    //S->P:A100 Data:01
                    Packet response = new Packet(0xA100, false, true);

                    if (local != m_ClientLocal)
                    {
                        response.WriteByte(0x02); //Faild
                        response.WriteByte(0x01); //Faild to connect to server.(C4)                   
                    }
                    else if (client != "SR_Client")
                    {
                        response.WriteByte(0x02); //Faild
                        response.WriteByte(0x03); //Faild to connect to server.(C4)                 
                    }
                    else if (version != m_ClientVersion)
                    {
                        response.WriteByte(0x02); //Faild
                        response.WriteByte(0x02); //Update - Missing bytes but still trigger update message on Client, launcher will crash :/
                    }
                    else
                    {
                        response.WriteByte(0x01); //Sucess
                    }

                    response.Lock();
                    m_clientSocket.Send(response);
                }
                #endregion

                #region 0x6101

                if (packet.Opcode == 0x6101 && m_ConnectToAgent == false)
                {
                    Packet response = new Packet(0xA102);
                    response.WriteByte(0x01); //Sucess
                    response.WriteUInt(uint.MaxValue); //SessionID
                    response.WriteAscii("127.0.0.1"); //AgentIP
                    response.WriteUShort(m_LocalPort);
                    response.Lock();

                    m_ConnectToAgent = true;
                    m_clientSocket.Send(response);
                }

                #endregion

                #region 0x6103

                if (packet.Opcode == 0x6103)
                {
                    //FF FF FF FF 00 00 00 00 16 00 00 9D 53 84 00
                    uint sessionID = packet.ReadUInt();
                    string username = packet.ReadAscii();
                    string password = packet.ReadAscii();
                    byte local = packet.ReadByte();
                    //byte[] mac = packet.ReadByteArray(6); //No need

                    Packet response = new Packet(0xA103);
                    if (sessionID != uint.MaxValue)
                    {
                        response.WriteByte(0x02);
                        response.WriteByte(0x02);
                    }
                    else if (username != "")
                    {
                        response.WriteByte(0x02);
                        response.WriteByte(0x02);
                    }
                    else if (password != "")
                    {
                        response.WriteByte(0x02);
                        response.WriteByte(0x02);
                    }
                    else if (local != m_ClientLocal)
                    {
                        response.WriteByte(0x02);
                        response.WriteByte(0x02);
                    }
                    else
                    {
                        response.WriteByte(0x01); //Sucess
                    }
                    response.Lock();
                    m_clientSocket.Send(response);
                }

                #endregion

                #region 0x7007

                if (packet.Opcode == 0x7007)
                {
                    byte type = packet.ReadByte();
                    if (type == 0x02)
                    {
                        Packet responseEndCS = new Packet(0xB001);
                        responseEndCS.WriteByte(0x01);

                        Packet responseInitLoad = new Packet(0x34A5);

                        m_clientSocket.Send(responseEndCS);
                        m_clientSocket.Send(responseInitLoad);
                        m_ClientWaitingForData = true;
                    }
                }

                #endregion

                #endregion
            }
            else
            {
                //Not sure why but after clientless->client the clients preferes to send 0x6103 twice.
                if (packet.Opcode == 0x6103)
                {
                    if (m_AgentLoginFixCounter > 0)
                    {
                        return;
                    }
                    m_AgentLoginFixCounter++;
                }

                if (packet.Opcode == 0x6102)
                {
                    m_AgentLoginFixCounter = 0;
                }

                if (m_AgentConnected)
                {
                    m_agentSocket.Send(packet);
                }
                else
                {
                    m_gatewaySocket.Send(packet);
                }
            }
        }

        void m_clientSocket_Disconnected()
        {
            m_ClientConnected = false;

            if (!m_AgentConnected)
            {
                m_gatewaySocket.Disconnect();
            }
        }

        void m_clientSocket_Connected()
        {
            m_ClientConnected = true;

            //If a clients connects while having a clientless connection enable clientless switch
            if (m_Clientless)
            {
                m_SwitchClient = true;

                m_ClientWaitingForData = false;
                m_ClientWatingForFinish = false;
            }
            else
            {
                // m_doClientlessSwitch = false;                   

                if (m_ConnectToAgent)
                {
                    if (m_GatewayConnected)
                        m_gatewaySocket.Disconnect();

                    m_ConnectToAgent = false;
                    m_ClientWaitingForData = false;
                    m_ClientWatingForFinish = false;

                    m_agentSocket.Connect(m_AgentIP, m_AgentPort);
                }
                else
                {
                    if (m_AgentConnected)
                        m_agentSocket.Disconnect();
                    m_gatewaySocket.Connect(m_GatewayIP, m_GatewayPort);
                }
            }
        }

        #endregion


        internal void SendCharacterSelection(Character character)
        {
            Packet packet = new Packet(0x7001);
            packet.WriteAscii(character.Name);
            packet.Lock();
            m_agentSocket.Send(packet);
        }

        internal void SendUseReturnScroll()
        {
            Packet packet = new Packet(0x704C, true);
            packet.WriteByte(0x0D); //Slot: 13 (First)
            packet.WriteByte(0xEC);
            packet.WriteByte(0x09);
            packet.Lock();
            m_agentSocket.Send(packet);
        }

    }
}
