using DG.Tweening;
using FlipStrike;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompleteScreen : MonoBehaviour
{
    [Serializable]
    public class PathNode
    {
        public Image bg;
        public GameObject check, lockIcon;
        public TMP_Text number;
    }

    [Header("Root")]
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text titleText;

    [Header("Score card (label left, value right)")]
    [SerializeField] TMP_Text resultText;                       // "2 / 2"
    [SerializeField] TMP_Text flipsLabelText, flipsValueText;   // "FLIPS 2 x 100"  |  "200"
    [SerializeField] TMP_Text bonusLabelText, bonusValueText;   // "TIME BONUS 18s x 10"  |  "+180"
    [SerializeField] TMP_Text totalValueText;                   // "TOTAL" label is static in the editor

    [Header("Next card")]
    [SerializeField] CanvasGroup nextCardGroup;                 // CanvasGroup on NextCard
    [SerializeField] TMP_Text nextLevelText;                    // "LEVEL 2"
    [SerializeField] TMP_Text nextFlipsText;                    // "3 FLIPS"
    [SerializeField] TMP_Text nextTimeText;                     // "30 SEC"
    [SerializeField] TMP_Text nextHintText;                     // "Target is faster and smaller"

    [Header("Bottom")]
    //[SerializeField] PathNode[] path;                           // 5 nodes
    [SerializeField] CanvasGroup /*getReadyText,*/ pressSpaceGroup;

    [Header("Path colors")]
    [SerializeField] Color doneColor = new(0.18f, 0.9f, 0.62f);
    [SerializeField] Color nextColor = new(1f, 0.42f, 0.1f);
    [SerializeField] Color lockedColor = new(0.04f, 0.17f, 0.32f);

    public bool CanSkip { get; private set; }

    public void Show(int flips, int needed, int flipsScore, int bonus, int secondsLeft,
                     int finishedLevelIndex, LevelConfig next)
    {
        Kill();
        CanSkip = false;
        group.alpha = 0f;
        group.blocksRaycasts = true;

        // clear everything
        titleText.transform.localScale = Vector3.zero;
        resultText.text = "";
        flipsLabelText.text = flipsValueText.text = "";
        bonusLabelText.text = bonusValueText.text = "";
        totalValueText.text = "";
        //getReadyText.text = "";
        nextCardGroup.alpha = 0f;
        FillNextCard(next);
        //SetupPath(finishedLevelIndex);

        int total = flipsScore + bonus;
        var seq = DOTween.Sequence().SetId(this);

        seq.Append(group.DOFade(1f, 0.3f));
        seq.Join(titleText.transform.DOScale(1f, 0.6f).SetEase(Ease.OutBack, 2.5f));

        seq.AppendCallback(() => { resultText.text = $"{flips} / {needed}"; Pop(resultText.transform); });
        seq.AppendInterval(0.3f);

        seq.AppendCallback(() =>
        {
            flipsLabelText.text = $"FLIPS  {flips} × {GameManager.PointsPerFlip}";
            Pop(flipsLabelText.transform);
        });
        seq.Append(Count(flipsValueText, flipsScore, "", 0.6f));

        seq.AppendCallback(() =>
        {
            bonusLabelText.text = $"TIME BONUS  {secondsLeft}s × {GameManager.BonusPerSecond}";
            Pop(bonusLabelText.transform);
        });
        seq.Append(Count(bonusValueText, bonus, "+", 0.7f));

        seq.Append(Count(totalValueText, total, "", 0.9f));
        seq.AppendCallback(() => Pop(totalValueText.transform));

        // path nodes pop one by one, next card fades in
        //for (int i = 0; i < path.Length; i++)
        //{
        //    Transform n = path[i].bg.transform;
        //    n.localScale = Vector3.zero;
        //    seq.Insert(3.2f + i * 0.12f, n.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2.5f));
        //}
        seq.Insert(3.4f, nextCardGroup.DOFade(1f, 0.4f));

        // GET READY countdown (does not start Level 2)
        seq.AppendInterval(1.0f);
        seq.Insert(3.4f, pressSpaceGroup.DOFade(1f, 0.4f));
        seq.AppendCallback(() => { CanSkip = true; /*pressSpaceText.alpha = 1f; Say("GET READY");*/ });
        seq.AppendInterval(0.9f);
        for (int n = 3; n >= 1; n--)
        {
            int c = n;
            seq.AppendCallback(() => Say(c.ToString()));
            seq.AppendInterval(0.8f);
        }
        seq.AppendCallback(() => Say("GO!"));
    }
    public void Hide()
    {
        Kill();
        CanSkip = false;
        group.alpha = 0f;
        group.blocksRaycasts = false;
        pressSpaceGroup.alpha = 0;
    }

    void FillNextCard(LevelConfig next)
    {
        if (next == null) { nextCardGroup.gameObject.SetActive(false); return; }
        nextCardGroup.gameObject.SetActive(true);
        nextLevelText.text = $"LEVEL {next.levelNumber}";
        nextFlipsText.text = $"{next.flipsNeeded} FLIPS";
        nextTimeText.text = $"{next.timeLimit:0} SEC";
        nextHintText.text = next.hint;
    }

    void SetupPath(int doneIndex)
    {
        //for (int i = 0; i < path.Length; i++)
        //{
        //    bool done = i <= doneIndex, next = i == doneIndex + 1;
        //    path[i].bg.color = done ? doneColor : next ? nextColor : lockedColor;
        //    path[i].check.SetActive(done);
        //    path[i].lockIcon.SetActive(!done && !next);
        //    path[i].number.gameObject.SetActive(next);
        //    path[i].number.text = (i + 1).ToString();
        //}
    }

    Tween Count(TMP_Text label, int to, string prefix, float duration)
    {
        float v = 0f;
        return DOTween.To(() => v, x => { v = x; label.text = prefix + Mathf.RoundToInt(x); }, to, duration)
                      .SetEase(Ease.OutCubic);
    }

    void Say(string s)
    {
        //getReadyText.text = s;
        //getReadyText.transform.DOKill();
        //getReadyText.transform.localScale = Vector3.one * 0.4f;
        //getReadyText.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack, 3f);
    }

    void Pop(Transform t)
    {
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * 0.25f, 0.4f, 8, 0.6f);
    }

    void Kill()
    {
        DOTween.Kill(this);
        group.DOKill();
        nextCardGroup.DOKill();
        titleText.transform.DOKill();
        //getReadyText.transform.DOKill();
    }

    void OnDisable() => Kill();
}