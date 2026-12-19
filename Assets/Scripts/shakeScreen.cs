using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class shakeScreen : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        transform.DOShakePosition(1, 0.5f, 20, 90);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
