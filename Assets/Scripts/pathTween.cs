using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class pathTween : MonoBehaviour
{
    private DOTweenPath path;
    // Start is called before the first frame update
    void Start()
    {
        path = GetComponent<DOTweenPath>();
    }

    public void OnClick()
    {
        //开始播放
        //path.DOPlay();
        //运动开关：点击一次，开始播放；再点击一次，在当前位置暂停
       // path.DOTogglePause();
       //重新播放动画
       //path.DORestart();
       //杀死动画
       path.DOKill();
    }
}
