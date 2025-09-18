//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Const_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private ConstSO[] _ConstSOItems;

	public ConstSO GetConstSO(int id) {
		int min = 0;
		int max = _ConstSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			ConstSO item = _ConstSOItems[index];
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
		ConstSO GetConstSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, ConstSO> _GetConstSO;
		public ConstSO GetConstSO(int id) {
			return _GetConstSO(id);
		}
		public DataGetter(Func<int, ConstSO> getConstSO) {
			_GetConstSO = getConstSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetConstSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class ConstSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Const_value;
	public int const_value { get { return _Const_value; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Const_table.IDataGetter mGetter;

	public ConstSO Init(int version, Const_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[ConstSO]{{id:{0}, const_value:{1}}}",
			id, const_value);
	}

}

