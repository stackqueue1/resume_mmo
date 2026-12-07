using Common;
using GameServer.Entities;
using SkillBridge.Message;
using System.Collections.Generic;


namespace GameServer.Managers
{
    internal class CharacterManager : Singleton<CharacterManager>
    {
        public Dictionary<int, Character> Characters = new Dictionary<int, Character>();

        public Character AddCharacter(TCharacter dbChar)
        {
            Character character = new Character(CharacterType.Player, dbChar);
            Characters[character.Id] = character;
            return character;
        }
        public void RemoveCharacter(int characterId)
        {
            Characters.Remove(characterId);
        }
    }
}
