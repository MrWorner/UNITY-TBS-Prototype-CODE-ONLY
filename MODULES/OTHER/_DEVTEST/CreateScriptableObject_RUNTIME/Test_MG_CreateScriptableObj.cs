using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MG_HexGameTBS.Map;

namespace MG_HexGameTBS
{
    public class Test_MG_CreateScriptableObj : MonoBehaviour
    {
        public MG_HexCellType template;
        public MG_HexCellType created;

        private void Start()
        {
            Create();
        }

        public void Create()
        {
            created = Instantiate(template);
            created.name = "AAAAAAAAA";
            //-------- created.CellName = "AAAAAAAAA"; <----- Метод должен быть переименовки думаю, а не Свойства открывать
        }
    }
}
