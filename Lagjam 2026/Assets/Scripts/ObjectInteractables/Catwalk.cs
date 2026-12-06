using UnityEngine;
using DG.Tweening;

public class Catwalk : MonoBehaviour
{
    void Start()
    {
        //InteractableCatwalk.OnClickShake += KeySaysFoundMe;
        
    }

    void OnDisable()
    {
        //InteractableCatwalk.OnClickShake -= KeySaysFoundMe;
    }

    private void KeySaysFoundMe()
    {
        //transform.DORotate(new Vector3(0,0,-37), 0.2f, RotateMode.FastBeyond360)
        //    .SetLoops(0, LoopType.Yoyo);
    }

}
