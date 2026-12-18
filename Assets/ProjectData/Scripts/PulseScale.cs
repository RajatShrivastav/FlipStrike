using UnityEngine;
using DG.Tweening;

namespace FlipStrike
{
    public class PulseScale : MonoBehaviour
    {
        [SerializeField] float minScale = 0.95f;
        [SerializeField] float maxScale = 1.08f;
        [SerializeField] float duration = 0.8f;      
        [SerializeField] float startDelay = 1.8f;    

        Tween tween;

        void OnEnable()
        {
            transform.localScale = Vector3.one * minScale;
            tween = transform.DOScale(maxScale, duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetDelay(startDelay);
        }

        void OnDisable()
        {
            tween?.Kill();
            transform.localScale = Vector3.one;
        }
    }
}
