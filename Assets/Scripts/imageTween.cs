using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class imageTween : MonoBehaviour
{
    private DOTweenAnimation dotAni;
    private bool isShow = false;
    // Start is called before the first frame update
    void Start()
    {
        dotAni = GetComponent<DOTweenAnimation>();
        //dotAni.DOPlay();
    }

    
    public void OnClick()
    {
        if(isShow == false)
        {
            dotAni.DOPlayForward();
            isShow = true;
        }
        else
        {
            dotAni.DOPlayBackwards();
            isShow = false;
        }
    }
}
