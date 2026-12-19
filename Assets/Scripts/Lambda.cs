using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class Lambda : MonoBehaviour
{
    public Vector3 position = new Vector3(0, 0, 0);
    // Start is called before the first frame update
    void Start()
    {
        DOTween.To(() => position, x => position = x, new Vector3(10, 10, 10), 3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
