using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// All hit / miss juice lives here so GameManager stays clean.
public class FeedbackFX : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] ParticleSystem hitSplashPrefab, missSplashPrefab;
    [SerializeField] SpriteRenderer ripplePrefab;   // a ring sprite
    [SerializeField] ParticleSystem rippleParticlePrefab;
    [SerializeField] TextMeshPro popupPrefab;        // 3D TextMeshPro (not UI)
    [SerializeField] Image screenFlash;              // full screen white image, alpha 0, Raycast Target OFF


    [Header("Colors")]
    [SerializeField] Color hitColor = new(1f, 0.82f, 0.12f);
    [SerializeField] Color missColor = new(1f, 1f, 1f, 0.9f);

    public void Hit(Vector2 pos, int points)
    {
        Splash(hitSplashPrefab, pos);
        //Splash(rippleParticlePrefab, pos);
        //Splash(rippleParticlePrefab, pos);
        Ripple(pos, 2.6f, 1f, Color.white);
        Ripple(pos, 1.75f, 0.7f, hitColor);
        Popup($"+{points}", pos, hitColor, 1f);
        Shake(0.25f, 0.3f);

        if (screenFlash)
        {
            screenFlash.DOKill();
            screenFlash.color = new Color(1, 1, 1, 0.3f);
            screenFlash.DOFade(0f, 0.35f);
        }
    }

    public void Miss(Vector2 pos)
    {
        Splash(missSplashPrefab, pos);
        //Splash(rippleParticlePrefab, pos);
        Ripple(pos, 1.35f, 0.85f, new Color(1, 1, 1, 0.8f));
        Popup("MISS", pos, missColor, 0.5f);
        Shake(0.08f, 0.18f);
    }

    void Splash(ParticleSystem prefab, Vector2 pos)
    {
        if (!prefab) return;
        var ps = Instantiate(prefab, pos, Quaternion.identity);
        ps.Play();
        Destroy(ps.gameObject, 2f);
    }

    void Ripple(Vector2 pos, float endScale, float duration, Color color)
    {
        if (!ripplePrefab) return;
        var r = Instantiate(ripplePrefab, pos, Quaternion.identity);
        r.color = color;
        r.transform.localScale = Vector3.one * 0.3f;
        DOTween.Sequence()
            .Append(r.transform.DOScale(endScale, duration).SetEase(Ease.OutCubic))
            .Join(r.DOFade(0f, duration).SetEase(Ease.InQuad))
            .OnComplete(() => Destroy(r.gameObject));
    }

    void Popup(string text, Vector2 pos, Color color, float size)
    {
        if (!popupPrefab) return;
        var t = Instantiate(popupPrefab, pos + Vector2.up * 0.6f, Quaternion.identity);
        t.text = text;
        t.color = color;
        t.transform.localScale = Vector3.zero;

        DOTween.Sequence()
            .Append(t.transform.DOScale(size, 0.3f).SetEase(Ease.OutBack, 3f))
            .Join(t.transform.DOMoveY(t.transform.position.y + 1.4f, 0.9f).SetEase(Ease.OutCubic))
            .Insert(0.55f, DOTween.ToAlpha(() => t.color, c => t.color = c, 0f, 0.35f))
            .OnComplete(() => Destroy(t.gameObject));
    }

    void Shake(float strength, float duration)
    {
        if (!cam) return;
        cam.transform.DOComplete();
        cam.transform.DOShakePosition(duration, strength, 25, 90f, false, true);
    }
}
