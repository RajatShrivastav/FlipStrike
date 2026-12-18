using DG.Tweening;
using UnityEngine;

namespace FlipStrike
{
    public class LogoIntro : MonoBehaviour
    {
        [SerializeField] RectTransform ring, target, bottle, ribbon;
        [SerializeField] float bottleDrop = 500f;     // how high the bottle starts

        RectTransform root;
        Vector2 rootRest, bottleRest;
        Sequence seq;

        void Awake()
        {
            root = (RectTransform)transform;
            rootRest = root.anchoredPosition;
            bottleRest = bottle.anchoredPosition;
        }

        void OnEnable() => Play();

        void Play()
        {
            KillAll();

            // start state
            root.anchoredPosition = rootRest;
            ring.localScale = Vector3.zero;
            target.localScale = Vector3.zero;
            ribbon.localScale = Vector3.zero;
            bottle.localScale = Vector3.one;
            bottle.anchoredPosition = bottleRest + Vector2.up * bottleDrop;

            seq = DOTween.Sequence();

            // 1) ring and target pop in
            seq.Append(ring.DOScale(1f, 0.6f).SetEase(Ease.OutBack, 1.8f));
            seq.Join(target.DOScale(1f, 0.5f).SetDelay(0.12f).SetEase(Ease.OutBack, 2f));

            // 2) bottle drops in with 2 full flips, lands on the target
            seq.Append(bottle.DOAnchorPos(bottleRest, 0.7f).SetEase(Ease.InQuad));
            seq.Join(bottle.DOLocalRotate(new Vector3(0, 0, -720f), 0.7f, RotateMode.LocalAxisAdd)
                           .SetEase(Ease.OutCubic));

            // 3) impact: squash + target and ring react
            seq.Append(bottle.DOPunchScale(new Vector3(0.25f, -0.25f, 0f), 0.35f, 8, 0.6f));
            seq.Join(target.DOPunchScale(Vector3.one * 0.15f, 0.35f, 8, 0.6f));
            seq.Join(ring.DOPunchScale(Vector3.one * 0.06f, 0.4f, 6, 0.6f));

            // 4) ribbon pops in
            seq.Append(ribbon.DOScale(1f, 0.45f).SetEase(Ease.OutBack, 2.5f));

            seq.OnComplete(IdleLoop);
        }

        // gentle floating while waiting for Space
        void IdleLoop()
        {
            root.DOAnchorPosY(rootRest.y + 10f, 1.6f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            target.DOScale(1.04f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }

        void KillAll()
        {
            seq?.Kill();
            root.DOKill(); ring.DOKill(); target.DOKill(); bottle.DOKill(); ribbon.DOKill();
        }

        void OnDisable() => KillAll();
    }
}
