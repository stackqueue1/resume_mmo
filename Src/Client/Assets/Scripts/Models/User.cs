using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TJGenerators.UI;

namespace Assets.Scripts.Models
{
    class User : Singleton<User>
    {
        SkillBridge.Message.NUserInfo userInfo;

        public SkillBridge.Message.NUserInfo Info
        {
            get { return userInfo; }
        }
        public void SetupUserInfo(SkillBridge.Message.NUserInfo info) { this.userInfo = info; }
        public SkillBridge.Message.NCharacterInfo CurrentCharacter { get; set; }
    }
}
