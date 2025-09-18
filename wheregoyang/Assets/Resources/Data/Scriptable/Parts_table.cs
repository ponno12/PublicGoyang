//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Parts_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public PartsSO[] _PartsSOItems;

	public PartsSO GetPartsSO(int id) {
		int min = 0;
		int max = _PartsSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			PartsSO item = _PartsSOItems[index];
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
		PartsSO GetPartsSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, PartsSO> _GetPartsSO;
		public PartsSO GetPartsSO(int id) {
			return _GetPartsSO(id);
		}
		public DataGetter(Func<int, PartsSO> getPartsSO) {
			_GetPartsSO = getPartsSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetPartsSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class PartsSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Parts_type;
	public int parts_type { get { return _Parts_type; } }

	[SerializeField]
	private int _Parts_level;
	public int parts_level { get { return _Parts_level; } }

	[SerializeField]
	private float _Parts_rate;
	public float parts_rate { get { return _Parts_rate; } }

	[SerializeField]
	private float _Parts_range;
	public float parts_range { get { return _Parts_range; } }

	[SerializeField]
	private string _Parts_prefab;
	public string parts_prefab { get { return _Parts_prefab; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Parts_table.IDataGetter mGetter;

	public PartsSO Init(int version, Parts_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[PartsSO]{{id:{0}, parts_type:{1}, parts_level:{2}, parts_rate:{3}, parts_range:{4}, parts_prefab:{5}}}",
			id, parts_type, parts_level, parts_rate, parts_range, parts_prefab);
	}

}

