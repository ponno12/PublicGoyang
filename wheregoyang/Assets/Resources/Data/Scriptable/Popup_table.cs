//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Popup_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private PopupSO[] _PopupSOItems;

	public PopupSO GetPopupSO(int popup_id) {
		int min = 0;
		int max = _PopupSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			PopupSO item = _PopupSOItems[index];
			if (item.popup_id == popup_id) { return item.Init(mVersion, DataGetterObject); }
			if (popup_id < item.popup_id) {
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
		PopupSO GetPopupSO(int popup_id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, PopupSO> _GetPopupSO;
		public PopupSO GetPopupSO(int popup_id) {
			return _GetPopupSO(popup_id);
		}
		public DataGetter(Func<int, PopupSO> getPopupSO) {
			_GetPopupSO = getPopupSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetPopupSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class PopupSO {

	[SerializeField]
	private int _Popup_id;
	public int popup_id { get { return _Popup_id; } }

	[SerializeField]
	private int _Popup_type;
	public int popup_type { get { return _Popup_type; } }

	[SerializeField]
	private string _Reward_prefab;
	public string reward_prefab { get { return _Reward_prefab; } }

	[SerializeField]
	private int _Reward_id;
	public int reward_id { get { return _Reward_id; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Popup_table.IDataGetter mGetter;

	public PopupSO Init(int version, Popup_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[PopupSO]{{popup_id:{0}, popup_type:{1}, reward_prefab:{2}, reward_id:{3}}}",
			popup_id, popup_type, reward_prefab, reward_id);
	}

}

