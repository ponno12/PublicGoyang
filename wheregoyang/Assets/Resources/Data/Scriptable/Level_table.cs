//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Level_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public LevelSO[] _LevelSOItems;

	public LevelSO GetLevelSO(int id) {
		int min = 0;
		int max = _LevelSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			LevelSO item = _LevelSOItems[index];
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
		LevelSO GetLevelSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, LevelSO> _GetLevelSO;
		public LevelSO GetLevelSO(int id) {
			return _GetLevelSO(id);
		}
		public DataGetter(Func<int, LevelSO> getLevelSO) {
			_GetLevelSO = getLevelSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetLevelSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class LevelSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int[] _Level_start;
	public int[] level_start { get { return _Level_start; } }

	[SerializeField]
	private string _Level_background_prefab;
	public string level_background_prefab { get { return _Level_background_prefab; } }

	[SerializeField]
	private string _Level_background_music;
	public string level_background_music { get { return _Level_background_music; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Level_table.IDataGetter mGetter;

	public LevelSO Init(int version, Level_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[LevelSO]{{id:{0}, level_start:{1}, level_background_prefab:{2}, level_background_music:{3}}}",
			id, array2string(level_start), level_background_prefab, level_background_music);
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

