//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Stage_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private StageSO[] _StageSOItems;

	public StageSO GetStageSO(int id) {
		int min = 0;
		int max = _StageSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			StageSO item = _StageSOItems[index];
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
		StageSO GetStageSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, StageSO> _GetStageSO;
		public StageSO GetStageSO(int id) {
			return _GetStageSO(id);
		}
		public DataGetter(Func<int, StageSO> getStageSO) {
			_GetStageSO = getStageSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetStageSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class StageSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Huddle_id;
	public int huddle_id { get { return _Huddle_id; } }

	[SerializeField]
	private int _Cat_id;
	public int cat_id { get { return _Cat_id; } }

	[SerializeField]
	private int _Reward_cat_id;
	public int reward_cat_id { get { return _Reward_cat_id; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Stage_table.IDataGetter mGetter;

	public StageSO Init(int version, Stage_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[StageSO]{{id:{0}, huddle_id:{1}, cat_id:{2}, reward_cat_id:{3}}}",
			id, huddle_id, cat_id, reward_cat_id);
	}

}

