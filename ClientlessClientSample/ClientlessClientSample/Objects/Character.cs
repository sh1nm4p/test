
using SRProxyNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientlessClientSample.Objects
{
    public class Character
    {
        private string m_Name;

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        private byte m_Level;

        public byte Level
        {
            get { return m_Level; }
            set { m_Level = value; }
        }



        public Character(Packet packet)
        {
            packet.ReadUInt(); //Model
            m_Name = packet.ReadAscii();
            packet.ReadByte(); //Volume
            m_Level = packet.ReadByte(); //Level
            packet.ReadULong(); //EXP
            packet.ReadUShort(); //STR
            packet.ReadUShort(); //INT
            packet.ReadUShort(); //STAT
            packet.ReadUInt(); //HP
            packet.ReadUInt(); //MP
            var restoreFlag = packet.ReadBool();
            if (restoreFlag)
                packet.ReadUInt(); //Delete Time

            packet.ReadByte(); //Something
            packet.ReadByte(); //with
            packet.ReadByte(); //Guild,Trader etc...

            var itemCount = packet.ReadByte();
            for (int i = 0; i < itemCount; i++)
            {
                packet.ReadUInt();
                packet.ReadByte();
            }

            var avatarCount = packet.ReadByte();
            for (int i = 0; i < avatarCount; i++)
            {
                packet.ReadUInt();
                packet.ReadByte();
            }
        }

        public override string ToString()
        {
            return string.Format("{0} - [Lv. {1}]", m_Name, m_Level);
        }
    }
}

//02 //Type
//01 //Sucess
//02 //Amount of Characters

//73 07 00 00 //Model
//06 00 //NameLenght
//44 61 78 74 65 72 //Name
//22 //Volume
//01 //Level
//00 00 00 00 00 00 00 00
//14 00 //STR
//14 00 //INT
//00 00 //Stat Points
//C8 00 00 00 //HP
//C8 00 00 00 //MP
//00 //Delete FLAG- if dword
//00 00 //?
//00 //?
//00 //ItemCount - Items from slot 0 to 8 for each item: item_id && item_plus
//00 //AvatarCount -  for each avatar_item: item_id && item_plus


