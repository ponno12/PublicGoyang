//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Sound_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public SoundSO[] _SoundSOItems;

	public SoundSO GetSoundSO(int id) {
		int min = 0;
		int max = _SoundSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			SoundSO item = _SoundSOItems[index];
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
		SoundSO GetSoundSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, SoundSO> _GetSoundSO;
		public SoundSO GetSoundSO(int id) {
			return _GetSoundSO(id);
		}
		public DataGetter(Func<int, SoundSO> getSoundSO) {
			_GetSoundSO = getSoundSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetSoundSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class SoundSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private string _Sound_name;
	public string sound_name { get { return _Sound_name; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Sound_table.IDataGetter mGetter;

	public SoundSO Init(int version, Sound_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[SoundSO]{{id:{0}, sound_name:{1}}}",
			id, sound_name);
	}

}

