using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
public class Fade : MonoBehaviour
{
    private TextMeshProUGUI text;
    private string targetText = "hello";
    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.alpha = 0f;
        DOTween.Sequence().Append(text.DOFade(1f, 2))
            .OnComplete(StartAnimaton);
    }
    private void StartAnimaton()
    {
        text.text = targetText;
    }


}
