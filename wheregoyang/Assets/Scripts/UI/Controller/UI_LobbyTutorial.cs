using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class UI_LobbyTutorial : MonoBehaviour
{
    
    // lobbyScene에서 오브젝트들을 할당시켜주는게 훨씬 나을듯
    enum HilightObject {
        PieceButton,
        PieceInside,
        Slot,
        GameStart,
    }
    
    [SerializeField]
    GameObject[] _hilightPosition;

    [SerializeField]
    GameObject _maskObject;
    [SerializeField]
    GameObject Pointer;
    private int _sequence = 0;




    private void Start()
    {
        UI_LobbyScene lobby = Managers.UI.SceneUI as UI_LobbyScene;
        lobby.sequeceNext += OnSequeceCall;
        if (Managers.Game.IsTutorial)
        {
            (Managers.UI.SceneUI as UI_LobbyScene).sequeceNext.Invoke(_sequence);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
    private void OnDisable()
    {
        UI_LobbyScene lobby = Managers.UI.SceneUI as UI_LobbyScene;
        lobby.sequeceNext -= OnSequeceCall;
    }
    public void OnSequeceCall(int sequence)
    {
        _sequence = sequence;
        if(_sequence > _hilightPosition.Length)
        {
            gameObject.SetActive(false);

            return;
        }
        Pointer.transform.DOKill();
        _maskObject.transform.DOKill();
        _maskObject.transform.localScale = Vector3.one;
        switch (_sequence)
        {
            case (int)HilightObject.PieceButton:

                _maskObject.transform.position = _hilightPosition[(int)HilightObject.PieceButton].transform.position;
                _maskObject.transform.DOScale(1.5f, 1).From().SetLoops(-1);
                Pointer.transform.position = _hilightPosition[(int)HilightObject.PieceButton].transform.position + new Vector3(200,200);
                Pointer.transform.DOMove(_hilightPosition[(int)HilightObject.PieceButton].transform.position - new Vector3(0,80),1).SetLoops(-1);
                break;
            case (int)HilightObject.PieceInside:
                _maskObject.transform.position = _hilightPosition[(int)HilightObject.PieceInside].transform.position;
                _maskObject.transform.DOScale(1.5f, 1).From().SetLoops(-1);
                Pointer.transform.position = _hilightPosition[(int)HilightObject.PieceInside].transform.position - new Vector3(100, 100);
                Pointer.transform.DOMove(Pointer.transform.position + new Vector3(200,0), 1).SetLoops(-1);

                break;
            case (int)HilightObject.Slot:
                _maskObject.transform.position = _hilightPosition[(int)HilightObject.Slot].transform.position;
                _maskObject.transform.DOScale(2, 1).From().SetLoops(-1);
                Pointer.transform.position = _hilightPosition[(int)HilightObject.Slot].transform.position - new Vector3(0, 250);
                Pointer.transform.DOMove(Pointer.transform.position + new Vector3(0, 250), 1).SetLoops(-1);

                break;
            case (int)HilightObject.GameStart:

                _maskObject.transform.position = _hilightPosition[(int)HilightObject.GameStart].transform.position;
                _maskObject.transform.DOScale(1.5f, 1).From().SetLoops(-1);
                Pointer.transform.position = _hilightPosition[(int)HilightObject.GameStart].transform.position + new Vector3(200, 200);
                Pointer.transform.DOMove(_hilightPosition[(int)HilightObject.GameStart].transform.position - new Vector3(0, 80), 1).SetLoops(-1);

                break;
            default:
                break;
        }

    }


}
