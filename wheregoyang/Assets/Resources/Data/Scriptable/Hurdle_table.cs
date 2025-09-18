//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Hurdle_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public HurdleSO[] _HurdleSOItems;

	public HurdleSO GetHurdleSO(int id) {
		int min = 0;
		int max = _HurdleSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			HurdleSO item = _HurdleSOItems[index];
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
		HurdleSO GetHurdleSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, HurdleSO> _GetHurdleSO;
		public HurdleSO GetHurdleSO(int id) {
			return _GetHurdleSO(id);
		}
		public DataGetter(Func<int, HurdleSO> getHurdleSO) {
			_GetHurdleSO = getHurdleSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetHurdleSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class HurdleSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Huddle_count;
	public int huddle_count { get { return _Huddle_count; } }

	[SerializeField]
	private int[] _Huddle_hp_value_add;
	public int[] huddle_hp_value_add { get { return _Huddle_hp_value_add; } }

	[SerializeField]
	private int[] _Huddle_reward;
	public int[] huddle_reward { get { return _Huddle_reward; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Hurdle_table.IDataGetter mGetter;

	public HurdleSO Init(int version, Hurdle_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[HurdleSO]{{id:{0}, huddle_count:{1}, huddle_hp_value_add:{2}, huddle_reward:{3}}}",
			id, huddle_count, array2string(huddle_hp_value_add), array2string(huddle_reward));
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

