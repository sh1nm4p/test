using SRProxyNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientlessClientSample.Objects
{
    public class Shard
    {
        public Shard(Packet packet)
        {
            m_ID = packet.ReadUShort();
            m_Name = packet.ReadAscii();
            m_Players = packet.ReadUShort();
            m_Capacity = packet.ReadUShort();
            m_Status = (ShardStatus)packet.ReadByte();
            packet.ReadByte(); //GlobalOperationID
        }

        private ushort m_ID;
        public ushort ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        private string m_Name;
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        private ushort m_Players;
        public ushort Players
        {
            get { return m_Players; }
            set { m_Players = value; }
        }

        private ushort m_Capacity;
        public ushort Capacity
        {
            get { return m_Capacity; }
            set { m_Capacity = value; }
        }

        public enum ShardStatus : byte
        {
            Online = 0,
            Check = 1
        }
        private ShardStatus m_Status;
        public ShardStatus Status
        {
            get { return m_Status; }
            set { m_Status = value; }
        }

        public override string ToString()
        {
            return m_Name;
        }
    }
}

