using UnityEngine;
using DG.Tweening;
public class Target : MonoBehaviour
{
    [SerializeField] Transform visual;          // sprite child (bob/tilt iski)
    [SerializeField] Vector2 min, max;          // playable area (HUD aur radius ke andar)
    [SerializeField] float speed = 1.5f;        // LevelConfig se aayega
    [SerializeField] float turnRate = 35f;      // degrees/sec, curve kitna ho
    Vector2 dir; float seed; // ramdom starting point of perlin noise

    void OnEnable()
    {
        dir = Random.insideUnitCircle.normalized;
        seed = Random.value * 100f;
        visual.DOScale(1.06f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        visual.DOLocalRotate(new Vector3(0, 0, 4f), 1.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    void Update()
    {
        float turn = (Mathf.PerlinNoise(seed, Time.time * 0.4f) - 0.5f) * 2f * turnRate;
        dir = (Quaternion.Euler(0, 0, turn * Time.deltaTime) * dir).normalized;

        Vector2 p = (Vector2)transform.position + dir * speed * Time.deltaTime;

        if (p.x < min.x) { p.x = min.x; dir.x = Mathf.Abs(dir.x); Nudge(); }
        if (p.x > max.x) { p.x = max.x; dir.x = -Mathf.Abs(dir.x); Nudge(); }
        if (p.y < min.y) { p.y = min.y; dir.y = Mathf.Abs(dir.y); Nudge(); }
        if (p.y > max.y) { p.y = max.y; dir.y = -Mathf.Abs(dir.y); Nudge(); }

        transform.position = p;
    }

    // bit random angle pr bounce, so that pattern doesnot repeat...
    void Nudge() => dir = (Quaternion.Euler(0, 0, Random.Range(-15f, 15f)) * dir).normalized;
}