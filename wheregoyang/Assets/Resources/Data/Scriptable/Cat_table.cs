//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Cat_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public CatSO[] _CatSOItems;

	public CatSO GetCatSO(int id) {
		int min = 0;
		int max = _CatSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			CatSO item = _CatSOItems[index];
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
		CatSO GetCatSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, CatSO> _GetCatSO;
		public CatSO GetCatSO(int id) {
			return _GetCatSO(id);
		}
		public DataGetter(Func<int, CatSO> getCatSO) {
			_GetCatSO = getCatSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetCatSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class CatSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Cat_level;
	public int cat_level { get { return _Cat_level; } }

	[SerializeField]
	private int _Cat_name;
	public int cat_name { get { return _Cat_name; } }

	[SerializeField]
	private int _Stats_power_value;
	public int stats_power_value { get { return _Stats_power_value; } }

	[SerializeField]
	private int _Stats_rate_value;
	public int stats_rate_value { get { return _Stats_rate_value; } }

	[SerializeField]
	private float _Stats_range_value;
	public float stats_range_value { get { return _Stats_range_value; } }

	[SerializeField]
	private string _Cat_image;
	public string cat_image { get { return _Cat_image; } }

	[SerializeField]
	private string _Cat_projectile_image;
	public string cat_projectile_image { get { return _Cat_projectile_image; } }

	[SerializeField]
	private string _Cat_codex_image;
	public string cat_codex_image { get { return _Cat_codex_image; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Cat_table.IDataGetter mGetter;

	public CatSO Init(int version, Cat_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[CatSO]{{id:{0}, cat_level:{1}, cat_name:{2}, stats_power_value:{3}, stats_rate_value:{4}, stats_range_value:{5}, cat_image:{6}, cat_projectile_image:{7}, cat_codex_image:{8}}}",
			id, cat_level, cat_name, stats_power_value, stats_rate_value, stats_range_value, cat_image, cat_projectile_image, cat_codex_image);
	}

}

