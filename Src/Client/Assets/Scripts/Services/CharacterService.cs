using Assets.Scripts.Models;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Services
{
    internal class CharacterService : Singleton<CharacterService>, IDisposable
    {
        public UnityEngine.Events.UnityAction<Result, string> OnCharacterCreate;
        public UnityEngine.Events.UnityAction<Result, string> OnCharacterDelete;
        public UnityEngine.Events.UnityAction<Result, string> OnCharacterEnter;

        public void Init()
        {
            MessageDistributer.Instance.Subscribe<CharacterEnterResponse>(this.OnCharacterEnterResponse);
            MessageDistributer.Instance.Subscribe<CharacterCreateResponse>(this.OnCharacterCreateResponse);
        }
        public void Dispose()
        {
            MessageDistributer.Instance.Unsubscribe<CharacterEnterResponse>(this.OnCharacterEnterResponse);
            MessageDistributer.Instance.Unsubscribe<CharacterCreateResponse>(this.OnCharacterCreateResponse);
        }

        public void SendCharacterCreateRequest(string name, CharacterClass @class)
        {
            NetMessage msg = new NetMessage();
            msg.Request = new NetMessageRequest();
            msg.Request.characterCreate = new CharacterCreateRequest();
            msg.Request.characterCreate.Name = name;
            msg.Request.characterCreate.Class = @class;
            msg.Request.characterCreate.isCreate = true;
            NetClient.Instance.SendMessage(msg);
        }
        internal void SendCharacterDeleteRequest(NCharacterInfo characterInfo)
        {
            NetMessage msg = new NetMessage();
            msg.Request = new NetMessageRequest();
            msg.Request.characterCreate = new CharacterCreateRequest();
            msg.Request.characterCreate.characterId = characterInfo.Id;
            msg.Request.characterCreate.isCreate = false;
            NetClient.Instance.SendMessage(msg);
        }
        public void OnCharacterCreateResponse(object sender, CharacterCreateResponse message)
        {
            if (message.isCreate)
            {
                User.Instance.Info.Player.Characters.Add(message.charInfo);
                if(this.OnCharacterCreate != null)
                    this.OnCharacterCreate(message.Result, message.Errormsg);
            }
            else
            {
                if (message.Result == Result.Success && message.charInfo != null)
                {
                    var characters = User.Instance.Info.Player.Characters;
                    int index = characters.FindIndex(character => character.Id == message.charInfo.Id);
                    if (index >= 0)
                        characters.RemoveAt(index);
                }
                this.OnCharacterDelete?.Invoke(message.Result, message.Errormsg);
            }
        }

        internal void SendCharacterEnterRequest(NCharacterInfo info)
        {
            NetMessage msg = new NetMessage();
            msg.Request = new NetMessageRequest();
            msg.Request.characterEnter = new CharacterEnterRequest();
            msg.Request.characterEnter.characterId = info.Id;
            NetClient.Instance.SendMessage(msg);
        }
        private void OnCharacterEnterResponse(object sender, CharacterEnterResponse message)
        {
            User.Instance.CurrentCharacter = message.charInfo;
            if(this.OnCharacterEnter != null)
                this.OnCharacterEnter(message.Result, message.Errormsg);
        }


    }
}
