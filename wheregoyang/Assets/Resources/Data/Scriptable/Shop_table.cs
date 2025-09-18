//----------------------------------------------
//    Auto Generated. DO NOT edit manually!
//----------------------------------------------

#pragma warning disable 649

using System;
using UnityEngine;

public partial class Shop_table : ScriptableObject {

	[NonSerialized]
	private int mVersion = 1;

	public ShopSO[] _ShopSOItems;

	public ShopSO GetShopSO(int id) {
		int min = 0;
		int max = _ShopSOItems.Length;
		while (min < max) {
			int index = (min + max) >> 1;
			ShopSO item = _ShopSOItems[index];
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
		ShopSO GetShopSO(int id);
	}

	private class DataGetter : IDataGetter {
		private Func<int, ShopSO> _GetShopSO;
		public ShopSO GetShopSO(int id) {
			return _GetShopSO(id);
		}
		public DataGetter(Func<int, ShopSO> getShopSO) {
			_GetShopSO = getShopSO;
		}
	}

	[NonSerialized]
	private DataGetter mDataGetterObject;
	private DataGetter DataGetterObject {
		get {
			if (mDataGetterObject == null) {
				mDataGetterObject = new DataGetter(GetShopSO);
			}
			return mDataGetterObject;
		}
	}
}

[Serializable]
public class ShopSO {

	[SerializeField]
	private int _Id;
	public int id { get { return _Id; } }

	[SerializeField]
	private int _Exclusive_text;
	public int exclusive_text { get { return _Exclusive_text; } }

	[SerializeField]
	private int _Exclusive_item;
	public int exclusive_item { get { return _Exclusive_item; } }

	[SerializeField]
	private int _Item_value;
	public int item_value { get { return _Item_value; } }

	[SerializeField]
	private int _Price_type;
	public int price_type { get { return _Price_type; } }

	[SerializeField]
	private int _Item_price;
	public int item_price { get { return _Item_price; } }

	[SerializeField]
	private string _Item_icon;
	public string item_icon { get { return _Item_icon; } }

	[NonSerialized]
	private int mVersion = 0;
	[NonSerialized]
	private Shop_table.IDataGetter mGetter;

	public ShopSO Init(int version, Shop_table.IDataGetter getter) {
		if (mVersion == version) { return this; }
		mGetter = getter;
		mVersion = version;
		return this;
	}

	public override string ToString() {
		return string.Format("[ShopSO]{{id:{0}, exclusive_text:{1}, exclusive_item:{2}, item_value:{3}, price_type:{4}, item_price:{5}, item_icon:{6}}}",
			id, exclusive_text, exclusive_item, item_value, price_type, item_price, item_icon);
	}

}

