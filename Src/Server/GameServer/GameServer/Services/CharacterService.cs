using Common;
using GameServer.Entities;
using GameServer.Managers;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Services
{
    internal class CharacterService : Singleton<CharacterService>
    {
        public void Init()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<CharacterCreateRequest>(this.OnCharacterCreateRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<CharacterEnterRequest>(this.OnCharacterEnterRequest);
        }

        private void OnCharacterCreateRequest(NetConnection<NetSession> sender, CharacterCreateRequest message)
        {
            NetMessage msg = new NetMessage();
            msg.Response = new NetMessageResponse();
            msg.Response.characterCreate = new CharacterCreateResponse();
            if (message.isCreate)
            {
                Log.InfoFormat("OnCharacterCreateRequest: characterName:{0} characterClass:{1}", message.Name, message.Class.GetType().Name);
                TCharacter tch = DBService.Instance.Entities.Characters.Add(new TCharacter()
                {
                    Name = message.Name,
                    Class = (int)message.Class,
                    TID = (int)message.Class,
                    Level = 1,
                    Equips = new byte[28],
                    CharacterBag = new CharacterBag { Items = Array.Empty<byte>() },
                    MapID = 1,
                    MapPosX = 5000,
                    MapPosY = 4000,
                    MapPosZ = 820,
                    Player = sender.Session.User.Player
                });
                DBService.Instance.Entities.SaveChanges();
                sender.Session.User.Player.Characters.Add(tch);
                msg.Response.characterCreate.isCreate = true;
                msg.Response.characterCreate.Result = Result.Success;
                msg.Response.characterCreate.Errormsg = "None";
                msg.Response.characterCreate.charInfo = new NCharacterInfo()
                {
                    Id = tch.ID,
                    Level = tch.Level,
                    mapId = tch.MapID,
                    Name = tch.Name,
                    Tid = tch.TID,
                    Class = (CharacterClass)tch.Class,
                    Type = CharacterType.Player
                };
            }
            else
            {
                Log.InfoFormat("OnCharacterDeleteRequest: userId:{0} characterId:{1}", sender.Session.User.ID, message.characterId);
                var entities = DBService.Instance.Entities;
                TCharacter character = entities.Characters.Find(message.characterId);
                if (character != null)
                {
                    entities.Characters.Remove(character);
                    entities.SaveChanges();
                }
                msg.Response.characterCreate.charInfo = new NCharacterInfo();
                msg.Response.characterCreate.charInfo.Id = message.characterId;
                msg.Response.characterCreate.isCreate = false;
                msg.Response.characterCreate.Result = Result.Success;
                msg.Response.characterCreate.Errormsg = "None";
            }
            byte[] data = PackageHandler.PackMessage(msg);
            sender.SendData(data, 0, data.Length);
        }

        private void OnCharacterEnterRequest(NetConnection<NetSession> sender, CharacterEnterRequest message)
        {
            // 查全服玩家下的某个角色
            //TCharacter character = DBService.Instance.Entities.Characters.ElementAt(message.characterId);
            // 查当前玩家下的某个角色
            TCharacter dbChar = sender.Session.User.Player.Characters.ElementAt(message.characterId);
            Log.InfoFormat("OnCharacterEnterRequest: characterId:{0}", message.characterId);
            NetMessage msg = new NetMessage();
            msg.Response = new NetMessageResponse();
            msg.Response.characterEnter = new CharacterEnterResponse();
            Character character = CharacterManager.Instance.AddCharacter(dbChar);
            
            
            byte[] data = PackageHandler.PackMessage(msg);
            sender.SendData(data, 0, data.Length);
            MapManager.Instance.Maps[dbChar.MapID].CharacterEnter(sender, character);
        }

    }
}
