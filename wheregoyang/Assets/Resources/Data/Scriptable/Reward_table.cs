//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;
using System.Collections.Generic;

public partial class Reward_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private RewardSO[] _RewardSOItems;

	public RewardSO GetRewardSO(int id) {
		int min = 0;
		int max = _RewardSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			RewardSO item = _RewardSOItems[index];
			if (item.id == id) { return item.Init(mVersion, DataGetterObject); }
			if (id < item.id) {
				max = index;
			} else {
				min = index + 1;
			}
		}
		return null;
	}

	[SerializeField]
	private Packagegroup[] _PackagegroupItems;

	private int GetPackagegroupList(int group_id, List<Packagegroup> list) {
		int min = 0;
		int len = _PackagegroupItems.Length;
		int max = len;
		int index = -1;
		while (min < max) {
			int i = (min + max) >> 1;
			Packagegroup item = _PackagegroupItems[i];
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
		while (l - 1 >= 0 && _PackagegroupItems[l - 1].group_id == group_id) { l--; }
		int r = index;
		while (r + 1 < len && _PackagegroupItems[r + 1].group_id == group_id) { r++; }
		for (int i = l; i <= r; i++) {
			list.Add(_PackagegroupItems[i].Init(mVersion, DataGetterObject));
		}
		return r - l + 1;
	}

	public void Reset() {
		mVersion++;
	}

	public interface IDataGetter {
		RewardSO GetRewardSO(int id);
		int GetPackagegroupList(int group_id, List<Packagegroup> list);
	}

	private class DataGetter : IDataGetter {
		private Func<int, RewardSO> _GetRewardSO;
		public RewardSO GetRewardSO(int id) {
			return _GetRewardSO(id);
		}
		private Func<int, List<Packagegroup>, int> _GetPackagegroupList;
		public int GetPackagegroupList(int group_id, List<Packagegroup> items) {
			return _GetPackagegroupList(group_id, items);
		}
		public DataGetter(Func<int, RewardSO> getRewardSO, Func<int, List<Packagegroup>, int> getPackagegroupList) {
			_GetRewardSO = getRewardSO;
			_GetPackagegroupList = getPackagegroupList;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetRewardSO, GetPackagegroupList);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class RewardSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Reward_category;
	public int reward_category { get { return _Reward_category; } }

	[SerializeField]
	private int _Reward_item;
	public int reward_item { get { return _Reward_item; } }

	[SerializeField]
	private int _Reward_package;
	private static List<Packagegroup> s_Reward_package = new List<Packagegroup>();
	private Packagegroup[] _Reward_package_;
	public Packagegroup[] reward_package {
		get {
			return _Reward_package_;
		}
	}

	[SerializeField]
	private float _Reward_value;
	public float reward_value { get { return _Reward_value; } }

	[SerializeField]
	private int _Reward_name;
	public int reward_name { get { return _Reward_name; } }

	[SerializeField]
	private string _Reward_prefab;
	public string reward_prefab { get { return _Reward_prefab; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Reward_table.IDataGetter mGetter;

	public RewardSO Init(int version, Reward_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		s_Reward_package.Clear();
		getter.GetPackagegroupList(_Reward_package, s_Reward_package);
		_Reward_package_ = s_Reward_package.ToArray();
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[RewardSO]{{id:{0}, reward_category:{1}, reward_item:{2}, reward_package:{3}, reward_value:{4}, reward_name:{5}, reward_prefab:{6}}}",
			id, reward_category, reward_item, array2string(reward_package), reward_value, reward_name, reward_prefab);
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
public class Packagegroup {

	[SerializeField]
	private int _Group_id;
	public int group_id { get { return _Group_id; } }

	[SerializeField]
	private int _Reward_id;
	public int reward_id { get { return _Reward_id; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Reward_table.IDataGetter mGetter;

	public Packagegroup Init(int version, Reward_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[Packagegroup]{{group_id:{0}, reward_id:{1}}}",
			group_id, reward_id);
	}

}

