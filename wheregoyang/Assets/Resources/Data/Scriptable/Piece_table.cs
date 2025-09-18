//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Piece_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	[SerializeField]
	private PieceSO[] _PieceSOItems;

	public PieceSO GetPieceSO(int id) {
		int min = 0;
		int max = _PieceSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			PieceSO item = _PieceSOItems[index];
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
		PieceSO GetPieceSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, PieceSO> _GetPieceSO;
		public PieceSO GetPieceSO(int id) {
			return _GetPieceSO(id);
		}
		public DataGetter(Func<int, PieceSO> getPieceSO) {
			_GetPieceSO = getPieceSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetPieceSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class PieceSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Piece_level;
	public int piece_level { get { return _Piece_level; } }

	[SerializeField]
	private int _Piece_next_merge;
	public int piece_next_merge { get { return _Piece_next_merge; } }

	[SerializeField]
	private string _Piece_prefab;
	public string piece_prefab { get { return _Piece_prefab; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Piece_table.IDataGetter mGetter;

	public PieceSO Init(int version, Piece_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[PieceSO]{{id:{0}, piece_level:{1}, piece_next_merge:{2}, piece_prefab:{3}}}",
			id, piece_level, piece_next_merge, piece_prefab);
	}

}

