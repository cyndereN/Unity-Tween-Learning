using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class colorTween : MonoBehaviour
{
    private Material col;
    // Start is called before the first frame update
    void Start()
    {
        col = GetComponent<MeshRenderer>().material;
        col.DOColor(Color.red, 2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
