using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuddleText : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            
            gameObject.GetComponent<RectTransform>().DOScale(1.0f, 0.2f).SetLoops(2, LoopType.Yoyo);

        }
    }
}
