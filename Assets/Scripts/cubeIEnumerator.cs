using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class cubeIEnumerator : MonoBehaviour
{

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SomeCoroutine());
    }
    IEnumerator SomeCoroutine()
    {
        /* //WaitForCompletion（）等待一个tween动画的完成
         * Tween myTween = transform.DOMoveX(45, 1);
         yield return myTween.WaitForCompletion();
         Debug.Log("Tween completed!");*/

        /*//等待tween动画被杀死或者经过给定数量的循环
        Tween myTween = transform.DOMoveX(45, 1).SetLoops(4);
        yield return myTween.WaitForElapsedLoops(2);
        // This log will happen after the 2nd loop has finished
        Debug.Log("Tween has looped twice!");*/

        //等待tween动画到达指定的时间或者位置
        Tween myTween = transform.DOMoveX(45, 1);
        yield return myTween.WaitForPosition(0.3f);
        // This log will happen after the tween has played for 0.3 seconds
        Debug.Log("Tween has played for 0.3 seconds!");

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
