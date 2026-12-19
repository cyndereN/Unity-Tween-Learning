using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class fromTweens : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //从目标位置移动到当前的位置
       // transform.DOMove(new Vector3(5, 1, 1), 2).From();

        transform.DOMove(new Vector3(5, 1, 1), 2).From(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
