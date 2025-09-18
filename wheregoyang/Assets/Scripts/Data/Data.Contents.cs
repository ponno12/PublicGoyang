using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

namespace Data
{
    #region PlayerData
    public class PlayerData
    {
		public int Level;
		public int MaxHp;
		public float Attack;
        public float Distance;
        public float AttackRapid;
	}
    #endregion

    // 로비씬에서 미리 할당되어있을 슬롯
    public class ComponentSlot
    {
        public int SlotIndex = 0;
        public MergeComponent mergeComponent = null;
    }

    public class  MergeComponent
    {
        public int ID;
        public int ComponentLevel;
        public int NextMerge;
        public string Prefab;
        // 증감치는 고정?

    }

    public class EquipCat
    {
        public int id;


        public MergeComponent boxComponent;
        public MergeComponent flyComponent;
        public MergeComponent chokeComponent;
    }

    public class Codex
    {

    }
}