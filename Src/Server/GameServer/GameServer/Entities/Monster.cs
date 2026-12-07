using GameServer.Core;
using Common.Data;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Entities
{
    class Monster : CharacterBase
    {
        public Monster(int tid, int level, Vector3Int pos, Vector3Int dir, CharacterDefine define = null)
            : base(CharacterType.Monster, tid, level, pos, dir, define)
        {

        }
    }
}
