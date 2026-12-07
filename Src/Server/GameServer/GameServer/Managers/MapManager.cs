using Common;
using GameServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Managers
{
    internal class MapManager : Singleton<MapManager>
    {
        public Dictionary<int, Map> Maps = new Dictionary<int, Map>();

        public void Init()
        {

            foreach (var map in DataManager.Instance.Maps)
            {
                
                Maps[map.Value.ID] = new Map(map.Value);
            }
        }
    }
}
