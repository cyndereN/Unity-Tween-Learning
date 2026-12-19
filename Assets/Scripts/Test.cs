using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Test : MonoBehaviour
{
    private Transform tran;
    // Start is called before the first frame update
    void Start()
    {
        tran = GetComponent<Transform>();
        //DOMove表示世界坐标的移动
         Tweener tweener =  tran.DOMove(new Vector3(2, 2, 3), 0.5f);
        tweener.SetAutoKill(false);
        //DOLocalMove表示局部坐标移动
        //transform.DOLocalMove(new Vector3(2, 2, 3), 2);
        //DORotate表示世界坐标的旋转
        //transform.DORotate(new Vector3(0, 5, 4), 3);
        //DOLocalRotate表示局部坐标旋转
        //transform.DOLocalRotate(new Vector3(0, 5, 4), 3);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

             tran.DOPlayBackwards();
        }
        if (Input.GetMouseButtonDown(1))
        {
            //tran.DOPlayForward();
        }
    }
}
