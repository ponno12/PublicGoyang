//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class TextName_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public NameSO[] _NameSOItems;

	public NameSO GetNameSO(int text_id) {
		int min = 0;
		int max = _NameSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			NameSO item = _NameSOItems[index];
			if (item.text_id == text_id) { return item.Init(mVersion, DataGetterObject); }
			if (text_id < item.text_id) {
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
		NameSO GetNameSO(int text_id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, NameSO> _GetNameSO;
		public NameSO GetNameSO(int text_id) {
			return _GetNameSO(text_id);
		}
		public DataGetter(Func<int, NameSO> getNameSO) {
			_GetNameSO = getNameSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetNameSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class NameSO {

	[SerializeField]
	private int _Text_id;
	public int text_id { get { return _Text_id; } }

	[SerializeField]
	private string _Text_kr;
	public string text_kr { get { return _Text_kr; } }

	[SerializeField]
	private string _Text_eng;
	public string text_eng { get { return _Text_eng; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private TextName_table.IDataGetter mGetter;

	public NameSO Init(int version, TextName_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[NameSO]{{text_id:{0}, text_kr:{1}, text_eng:{2}}}",
			text_id, text_kr, text_eng);
	}

}

