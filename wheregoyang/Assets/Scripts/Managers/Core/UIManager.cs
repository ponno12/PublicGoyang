using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager
{

	int _order = 10;
    int _toastOrder = 500;


    UI_Scene _sceneUI;
    public UI_Scene SceneUI { get { return _sceneUI; } }
    Stack<UI_Popup> _popupStack = new Stack<UI_Popup>();
    Stack<UI_Base> _uiStack = new Stack<UI_Base>();

	public T GetSceneUI<T>() where T : UI_Base
	{
		return _sceneUI as T;
	}

	public T ShowSceneUI<T>() where T : UI_Scene
	{
		if (_sceneUI != null)
			return GetSceneUI<T>();
		Debug.Log($"UIName :  {typeof(T).Name}");
		string key = typeof(T).Name;
		T ui = Managers.Resource.Instantiate(key, pooling: true).GetOrAddComponent<T>();
		_sceneUI = ui;

		return ui;
	}

	public T ShowPopup<T>() where T : UI_Popup
	{
		string key = typeof(T).Name;
		T ui = Managers.Resource.Instantiate(key, pooling: true).GetOrAddComponent<T>();
        _popupStack.Push(ui);
		//RefreshTimeScale();

		return ui;
	}

	public void ClosePopup()
	{
		if (_popupStack.Count == 0)
			return;

		UI_Popup ui = _popupStack.Pop();
		Managers.Resource.Destroy(ui.gameObject);
		//RefreshTimeScale();
	}

    public void ClosePopupUI(UI_Popup popup)
    {
        if (_popupStack.Count == 0)
            return;

        if (_popupStack.Peek() != popup)
        {
            Debug.Log("Close Popup Failed!");
            return;
        }
        //Managers.Sound.PlayPopupClose();
        ClosePopupUI();
    }
    public void ClosePopupUI()
    {
        if (_popupStack.Count == 0)
            return;

        UI_Popup popup = _popupStack.Pop();
        Managers.Resource.Destroy(popup.gameObject);
        popup = null;
        _order--;
        //RefreshTimeScale();
    }
    public void RefreshTimeScale()
	{
		if (_uiStack.Count > 0)
			Time.timeScale = 0;
		else
			Time.timeScale = 1;
	}
	// Äµ¹ö½º order°ª ¼³Á¤ÇØÁÜ
    public void SetCanvas(GameObject go, bool sort = true, int sortOrder = 0, bool isToast = false)
    {
        Canvas canvas = Utils.GetOrAddComponent<Canvas>(go);
        if (canvas == null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
        }

        CanvasScaler cs = go.GetOrAddComponent<CanvasScaler>();
        if (cs != null)
        {
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1080, 1920);
        }

        go.GetOrAddComponent<GraphicRaycaster>();

        if (sort)
        {
            canvas.sortingOrder = _order;
            _order++;
        }
        else
        {
            canvas.sortingOrder = sortOrder;
        }

        if (isToast)
        {
            _toastOrder++;
            canvas.sortingOrder = _toastOrder;
        }

    }

    public void CloseAllPopupUI()
    {
        while (_popupStack.Count > 0)
            ClosePopupUI();
    }
    public void Clear()
    {
        CloseAllPopupUI();
    }
}
