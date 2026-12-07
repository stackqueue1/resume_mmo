using Common.Data;
using GameServer.Entities;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Models
{
    internal class Map
    {
        internal class MapCharacter
        {
            public NetConnection<NetSession> Connection;
            public Character Character;
            internal MapCharacter(NetConnection<NetSession> connection, Character character)
            {
                this.Connection = connection;
                this.Character = character;
            }
        }
        internal MapDefine Define;
        internal Map(MapDefine define)
        {
            this.Define = define;
        }
        Dictionary<int, MapCharacter> MapCharacters = new Dictionary<int, MapCharacter>();
        internal void CharacterEnter(NetConnection<NetSession> sender, Character character)
        {
            NetMessage msg = new NetMessage();
            msg.Response = new NetMessageResponse();
            msg.Response.mapCharacterEnter = new MapCharacterEnterResponse();
            
        }
    }
}
