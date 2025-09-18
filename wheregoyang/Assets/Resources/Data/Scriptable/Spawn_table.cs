//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Spawn_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public SpawnSO[] _SpawnSOItems;

	public SpawnSO GetSpawnSO(int id) {
		int min = 0;
		int max = _SpawnSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			SpawnSO item = _SpawnSOItems[index];
			if (item.id == id) { return item.Init(mVersion, DataGetterObject); }
			if (id < item.id) {
				max = index;
			} else {
				min = index + 1;
			}
		}
		return null;
	}

	public void Reset() {
		mVersion++;
	}

	public interface IDataGetter {
		SpawnSO GetSpawnSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, SpawnSO> _GetSpawnSO;
		public SpawnSO GetSpawnSO(int id) {
			return _GetSpawnSO(id);
		}
		public DataGetter(Func<int, SpawnSO> getSpawnSO) {
			_GetSpawnSO = getSpawnSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetSpawnSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class SpawnSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Level_param;
	public int level_param { get { return _Level_param; } }

	[SerializeField]
	private int _Level_section;
	public int level_section { get { return _Level_section; } }

	[SerializeField]
	private int _Location_x;
	public int location_x { get { return _Location_x; } }

	[SerializeField]
	private float _Location_y;
	public float location_y { get { return _Location_y; } }

	[SerializeField]
	private int _Obstacle_type;
	public int obstacle_type { get { return _Obstacle_type; } }

	[SerializeField]
	private int _Obstacle_item_type;
	public int obstacle_item_type { get { return _Obstacle_item_type; } }

	[SerializeField]
	private float _Obstacle_hp;
	public float obstacle_hp { get { return _Obstacle_hp; } }

	[SerializeField]
	private float _Obstacle_weight;
	public float obstacle_weight { get { return _Obstacle_weight; } }

	[SerializeField]
	private int _Obstacle_reward_value_min;
	public int obstacle_reward_value_min { get { return _Obstacle_reward_value_min; } }

	[SerializeField]
	private int _Obstacle_reward_value_max;
	public int obstacle_reward_value_max { get { return _Obstacle_reward_value_max; } }

	[SerializeField]
	private int _Obstacle_add1;
	public int obstacle_add1 { get { return _Obstacle_add1; } }

	[SerializeField]
	private int _Obstacle_add2;
	public int obstacle_add2 { get { return _Obstacle_add2; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Spawn_table.IDataGetter mGetter;

	public SpawnSO Init(int version, Spawn_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[SpawnSO]{{id:{0}, level_param:{1}, level_section:{2}, location_x:{3}, location_y:{4}, obstacle_type:{5}, obstacle_item_type:{6}, obstacle_hp:{7}, obstacle_weight:{8}, obstacle_reward_value_min:{9}, obstacle_reward_value_max:{10}, obstacle_add1:{11}, obstacle_add2:{12}}}",
			id, level_param, level_section, location_x, location_y, obstacle_type, obstacle_item_type, obstacle_hp, obstacle_weight, obstacle_reward_value_min, obstacle_reward_value_max, obstacle_add1, obstacle_add2);
	}

}

