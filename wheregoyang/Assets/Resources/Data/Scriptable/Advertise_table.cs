//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;
using System.Collections.Generic;

public partial class Advertise_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private AdType[] _AdTypeItems;

	public AdType GetAdType(int group_id) {
		int min = 0;
		int max = _AdTypeItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			AdType item = _AdTypeItems[index];
			if (item.group_id == group_id) { return item.Init(mVersion, DataGetterObject); }
			if (group_id < item.group_id) {
				max = index;
			} else {
				min = index + 1;
			}
		}
		return null;
	}

	[SerializeField]
	private AdList[] _AdListItems;

	private int GetAdListList(int group_id, List<AdList> list) {
		int min = 0;
		int len = _AdListItems.Length;
		int max = len;
		int index = -1;
		while (min < max) {
			int i = (min + max) >> 1;
			AdList item = _AdListItems[i];
			if (item.group_id == group_id) {
				index = i;
				break;
			}
			if (group_id < item.group_id) {
				max = i;
			} else {
				min = i + 1;
			}
		}
		if (index < 0) { return 0; }
		int l = index;
		while (l - 1 >= 0 && _AdListItems[l - 1].group_id == group_id) { l--; }
		int r = index;
		while (r + 1 < len && _AdListItems[r + 1].group_id == group_id) { r++; }
		for (int i = l; i <= r; i++) {
			list.Add(_AdListItems[i].Init(mVersion, DataGetterObject));
		}
		return r - l + 1;
	}

	public void Reset() {
		mVersion++;
	}

	public interface IDataGetter {
		AdType GetAdType(int group_id);
		int GetAdListList(int group_id, List<AdList> list);
	}

	private class DataGetter : IDataGetter {
		private Func<int, AdType> _GetAdType;
		public AdType GetAdType(int group_id) {
			return _GetAdType(group_id);
		}
		private Func<int, List<AdList>, int> _GetAdListList;
		public int GetAdListList(int group_id, List<AdList> items) {
			return _GetAdListList(group_id, items);
		}
		public DataGetter(Func<int, AdType> getAdType, Func<int, List<AdList>, int> getAdListList) {
			_GetAdType = getAdType;
			_GetAdListList = getAdListList;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetAdType, GetAdListList);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class AdType {

	[SerializeField]
	private int _Group_id;
	public int group_id { get { return _Group_id; } }

	[SerializeField]
	private string _Name;
	public string name { get { return _Name; } }

	[SerializeField]
	private int _Members;
	private static List<AdList> s_Members = new List<AdList>();
	private AdList[] _Members_;
	public AdList[] members {
		get {
			return _Members_;
		}
	}

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Advertise_table.IDataGetter mGetter;

	public AdType Init(int version, Advertise_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		s_Members.Clear();
		getter.GetAdListList(_Members, s_Members);
		_Members_ = s_Members.ToArray();
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[AdType]{{group_id:{0}, name:{1}, members:{2}}}",
			group_id, name, array2string(members));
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

[Serializable]
public class AdList {

	[SerializeField]
	private int _Group_id;
	public int group_id { get { return _Group_id; } }

	[SerializeField]
	private string _Name;
	public string name { get { return _Name; } }

	[SerializeField]
	private string _Reward_prefab;
	public string reward_prefab { get { return _Reward_prefab; } }

	[SerializeField]
	private int _Reward_id;
	public int reward_id { get { return _Reward_id; } }

	[SerializeField]
	private float _Popup_prob;
	public float popup_prob { get { return _Popup_prob; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Advertise_table.IDataGetter mGetter;

	public AdList Init(int version, Advertise_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[AdList]{{group_id:{0}, name:{1}, reward_prefab:{2}, reward_id:{3}, popup_prob:{4}}}",
			group_id, name, reward_prefab, reward_id, popup_prob);
	}

}

