//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Wall_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private WallSO[] _WallSOItems;

	public WallSO GetWallSO(int id) {
		int min = 0;
		int max = _WallSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			WallSO item = _WallSOItems[index];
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
		WallSO GetWallSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, WallSO> _GetWallSO;
		public WallSO GetWallSO(int id) {
			return _GetWallSO(id);
		}
		public DataGetter(Func<int, WallSO> getWallSO) {
			_GetWallSO = getWallSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetWallSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class WallSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Obstacle_type;
	public int obstacle_type { get { return _Obstacle_type; } }

	[SerializeField]
	private int _Obstacle_direction;
	public int obstacle_direction { get { return _Obstacle_direction; } }

	[SerializeField]
	private int _Obstacle_value;
	public int obstacle_value { get { return _Obstacle_value; } }

	[SerializeField]
	private int _Obstable_hit;
	public int obstable_hit { get { return _Obstable_hit; } }

	[SerializeField]
	private int _Obstacle_ad;
	public int obstacle_ad { get { return _Obstacle_ad; } }

	[SerializeField]
	private int[] _Bonus_need;
	public int[] bonus_need { get { return _Bonus_need; } }

	[SerializeField]
	private int[] _Bonus_add_stat;
	public int[] bonus_add_stat { get { return _Bonus_add_stat; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Wall_table.IDataGetter mGetter;

	public WallSO Init(int version, Wall_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[WallSO]{{id:{0}, obstacle_type:{1}, obstacle_direction:{2}, obstacle_value:{3}, obstable_hit:{4}, obstacle_ad:{5}, bonus_need:{6}, bonus_add_stat:{7}}}",
			id, obstacle_type, obstacle_direction, obstacle_value, obstable_hit, obstacle_ad, array2string(bonus_need), array2string(bonus_add_stat));
	}

	private string array2string(Array array) {
		int len = array.Length;
		string[] strs = new string[len];
		for (int i = 0; i < len; i++) {
			strs[i] = string.Format("{0}", array.GetValue(i));
		}
		return string.Concat("[", string.Join(", ", strs), "]");
	}

}

