using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Common;
using Network;
using SkillBridge.Message;

namespace GameServer.Services
{
    class UserService : Singleton<UserService>
    {

        public void Init()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<UserRegisterRequest>(this.OnRegisterRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<UserLoginRequest>(this.OnUserLoginRequest);
        }
        private void OnRegisterRequest(NetConnection<NetSession> sender, UserRegisterRequest request)
        {
            Log.InfoFormat("OnUserRegisterRequest: {0}, {1}", request.User, request.Password);

            NetMessage msg = new NetMessage();
            msg.Response = new NetMessageResponse();
            msg.Response.userRegister = new UserRegisterResponse();
            TUser user = DBService.Instance.Entities.Users.Where(u => u.Username == request.User).FirstOrDefault();
            if(user != null)
            { // 重名
                msg.Response.userRegister.Result = Result.Failed;
                msg.Response.userRegister.Errormsg = "用户已存在";
            }
            else
            {
                TPlayer player = DBService.Instance.Entities.Players.Add(new TPlayer());
                DBService.Instance.Entities.Users.Add(new TUser() { Username = request.User, Password = request.Password, Player = player });
                DBService.Instance.Entities.SaveChanges();
                msg.Response.userRegister.Result = Result.Success;
                msg.Response.userRegister.Errormsg = "None";
            }
            byte[] data = PackageHandler.PackMessage(msg);
            sender.SendData(data, 0, data.Length);
        }

        void OnUserLoginRequest(NetConnection<NetSession> sender, UserLoginRequest request)
        {
            Log.InfoFormat("OnUserLoginRequest: {0}, {1}", request.User, request.Password);
            NetMessage msg = new NetMessage();
            msg.Response = new NetMessageResponse();
            msg.Response.userLogin = new UserLoginResponse();
            TUser user = DBService.Instance.Entities.Users.Where(u => u.Username == request.User && u.Password == request.Password).FirstOrDefault();
            if (user == null)
            { // 密码错误
                msg.Response.userLogin.Result = Result.Failed;
                msg.Response.userLogin.Errormsg = "账号或密码错误";
            }
            else
            {
                // 绑定Session
                sender.Session.User = user;

                msg.Response.userLogin.Result = Result.Success;
                msg.Response.userLogin.Errormsg = "None";
                msg.Response.userLogin.Userinfo = new NUserInfo();
                msg.Response.userLogin.Userinfo.Id = 1;
                msg.Response.userLogin.Userinfo.Player = new NPlayerInfo();
                msg.Response.userLogin.Userinfo.Player.Id = user.Player.ID;
                foreach (var ch in user.Player.Characters)
                {
                    NCharacterInfo info = new NCharacterInfo();
                    info.Id = ch.ID;
                    info.Name = ch.Name;
                    info.Class = (CharacterClass)ch.Class;
                    msg.Response.userLogin.Userinfo.Player.Characters.Add(info);
                }
            }
            byte[] data = PackageHandler.PackMessage(msg);
            sender.SendData(data, 0, data.Length);
        }
    }
}
