using DG.Tweening;
using UnityEngine;

// Hierarchy:  Target (this script)
//               └ Visual   (spawn / despawn scale)
//                   └ Bob  (idle bob + tilt, holds the sprite)
public class Target : MonoBehaviour
{
    [Header("Hierarchy")]
    [SerializeField] Transform visual;
    [SerializeField] SpriteRenderer visualRenderer;
    [SerializeField] Transform bob;

    [Header("Play area (world units, keep clear of HUD)")]
    [SerializeField] Vector2 areaMin = new(-8.5f, -3.6f);
    [SerializeField] Vector2 areaMax = new(8.5f, 3.0f);

    [Header("Tuning")]
    [SerializeField] float baseRadius = 1.2f;       // hit radius at scale 1
    [SerializeField] float turnRate = 35f;          // deg/sec, bigger = curvier
    [SerializeField] float minRespawnDistance = 4f;

    float speed, seed;
    Vector2 dir;
    bool moving;
    Sequence respawnSeq;

    public bool IsHittable { get; private set; }
    public Vector2 Position => transform.position;
    float Radius => baseRadius * transform.localScale.x;

    public void Setup(LevelConfig cfg)
    {
        speed = cfg.targetSpeed;
        transform.localScale = Vector3.one * cfg.targetScale;
        transform.position = RandomPoint(0f);
        dir = Random.insideUnitCircle.normalized;
        seed = Random.value * 100f;
        visualRenderer.sprite = cfg.targetIcon;
        StartBob();
        SpawnIn();
    }

    public bool IsHit(Vector2 worldPoint) =>
        IsHittable && Vector2.Distance(worldPoint, Position) <= Radius;

    // After a correct flip: shrink, jump to a new spot, pop back in.
    public void Respawn()
    {
        Freeze();
        respawnSeq = DOTween.Sequence()
            .Append(visual.DOScale(0f, 0.25f).SetEase(Ease.InBack))
            .AppendCallback(() =>
            {
                transform.position = RandomPoint(minRespawnDistance);
                dir = Random.insideUnitCircle.normalized;
            })
            .AppendInterval(0.15f)
            .Append(visual.DOScale(1f, 0.45f).SetEase(Ease.OutBack, 2f))
            .OnComplete(() => { IsHittable = true; moving = true; });
    }

    public void Hide()
    {
        Freeze();
        visual.DOScale(0f, 0.3f).SetEase(Ease.InBack);
    }

    public void Freeze()
    {
        moving = false;
        IsHittable = false;
        respawnSeq?.Kill();
        visual.DOKill();
    }

    void SpawnIn()
    {
        Freeze();
        visual.localScale = Vector3.zero;
        visual.DOScale(1f, 0.5f).SetEase(Ease.OutBack, 2f)
            .OnComplete(() => { IsHittable = true; moving = true; });
    }

    void StartBob()
    {
        bob.DOKill();
        bob.localScale = Vector3.one;
        bob.localEulerAngles = new Vector3(0, 0, -4f);
        bob.DOScale(1.06f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        bob.DOLocalRotate(new Vector3(0, 0, 4f), 1.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    void Update()
    {
        if (!moving) return;

        // gentle curve using perlin noise
        float turn = (Mathf.PerlinNoise(seed, Time.time * 0.4f) - 0.5f) * 2f * turnRate;
        dir = (Quaternion.Euler(0, 0, turn * Time.deltaTime) * dir).normalized;

        Vector2 p = (Vector2)transform.position + dir * speed * Time.deltaTime;
        float r = Radius;

        if (p.x < areaMin.x + r) { p.x = areaMin.x + r; dir.x = Mathf.Abs(dir.x); Nudge(); }
        if (p.x > areaMax.x - r) { p.x = areaMax.x - r; dir.x = -Mathf.Abs(dir.x); Nudge(); }
        if (p.y < areaMin.y + r) { p.y = areaMin.y + r; dir.y = Mathf.Abs(dir.y); Nudge(); }
        if (p.y > areaMax.y - r) { p.y = areaMax.y - r; dir.y = -Mathf.Abs(dir.y); Nudge(); }

        transform.position = p;
    }

    // small random angle after every bounce so the path never repeats
    void Nudge() => dir = (Quaternion.Euler(0, 0, Random.Range(-15f, 15f)) * dir).normalized;

    Vector2 RandomPoint(float minDistFromCurrent)
    {
        float r = Radius;
        Vector2 p = Vector2.zero;
        for (int i = 0; i < 20; i++)
        {
            p = new Vector2(Random.Range(areaMin.x + r, areaMax.x - r),
                            Random.Range(areaMin.y + r, areaMax.y - r));
            if (Vector2.Distance(p, Position) >= minDistFromCurrent) break;
        }
        return p;
    }

    void OnDisable()
    {
        respawnSeq?.Kill();
        if (visual) visual.DOKill();
        if (bob) bob.DOKill();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector2 c = (areaMin + areaMax) * 0.5f, s = areaMax - areaMin;
        Gizmos.DrawWireCube(c, s);
    }
}