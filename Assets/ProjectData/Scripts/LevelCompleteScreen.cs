using DG.Tweening;
using FlipStrike;
using System;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompleteScreen : MonoBehaviour
{
    [Serializable]
    public class PathNode
    {
        public Transform parent;
        public Transform locked, opened, cleared;
        public TMP_Text numLocked, numOpened;
    }

    [Header("Root")]
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text titleText;

    [Header("Score card (label left, value right)")]
    [SerializeField] TMP_Text resultText;                       // "2 / 2"
    [SerializeField] TMP_Text flipOutOfTotal,flipsLabelText, flipsValueText;   // "FLIPS 2 x 100"  |  "200"
    [SerializeField] TMP_Text bonusLabelText, bonusValueText;   // "TIME BONUS 18s x 10"  |  "+180"
    [SerializeField] TMP_Text totalValueText;                   // "TOTAL" label is static in the editor

    [Header("Next card")]
    [SerializeField] CanvasGroup nextCardGroup;                 // CanvasGroup on NextCard
    [SerializeField] TMP_Text nextLevelText;                    // "LEVEL 2"
    [SerializeField] TMP_Text nextFlipsText;                    // "3 FLIPS"
    [SerializeField] TMP_Text nextTimeText;                     // "30 SEC"
    [SerializeField] TMP_Text nextHintText;                     // "Target is faster and smaller"

    [Header("Bottom")]
    public Image lineBgFill,lineFill;
    [SerializeField] PathNode[] path;                           // 5 nodes
    [SerializeField] CanvasGroup pressSpaceGroup,getReadyGroup;
    [SerializeField] TMP_Text getReadyText;                     // "Target is faster and smaller"

    public bool CanSkip { get; private set; }
    float lineTarget;   

    public void Show(int flips, int needed, int flipsScore, int bonus, int secondsLeft,
                     int finishedLevelIndex, LevelConfig next)
    {
        Kill();
        CanSkip = false;
        group.alpha = 0f;
        group.blocksRaycasts = true;
        pressSpaceGroup.alpha = 0f;     
        getReadyGroup.alpha = 0f;

        // clear everything
        titleText.transform.localScale = Vector3.zero;
        resultText.text = "";
        flipOutOfTotal.text = "";
        flipsLabelText.text = flipsValueText.text = "";
        bonusLabelText.text = bonusValueText.text = "";
        totalValueText.text = "";
        getReadyText.text = "";
        nextCardGroup.alpha = 0f;
        FillNextCard(next);
        SetupPath(finishedLevelIndex);

        int total = flipsScore + bonus;
        var seq = DOTween.Sequence().SetId(this);

        seq.Append(group.DOFade(1f, 0.3f));
        seq.Join(titleText.transform.DOScale(1f, 0.6f).SetEase(Ease.OutBack, 2.5f));

        seq.AppendCallback(() =>
        {
            flipOutOfTotal.text = $"FLIPS  {flips} / {needed}";
            Pop(flipOutOfTotal.transform);
        });
        seq.AppendInterval(0.3f);

        seq.AppendCallback(() =>
        {
            flipsLabelText.text = $"FLIPS  {flips} × {GameManager.PointsPerFlip}";
            Pop(flipsLabelText.transform);
        });

        seq.AppendInterval(0.3f);
        seq.AppendCallback(() => { resultText.text = $"{flips} / {needed}"; Pop(resultText.transform); });

        seq.Append(Count(flipsValueText, flipsScore, "", 0.6f));

        seq.AppendCallback(() =>
        {
            bonusLabelText.text = $"TIME BONUS  {secondsLeft}s × {GameManager.BonusPerSecond}";
            Pop(bonusLabelText.transform);
        });
        seq.Append(Count(bonusValueText, bonus, "+", 0.7f));

        seq.Append(Count(totalValueText, total, "", 0.9f));
        seq.AppendCallback(() => Pop(totalValueText.transform));

        int segments = path.Length - 1;

        for (int i = 0; i < path.Length; i++)
        {
            Transform n = path[i].parent;
            n.localScale = Vector3.zero;

            float t = 3.2f + i * 0.12f;
            seq.Insert(t, n.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2.5f));
            if (i > 0)
            {
                float from = Mathf.Min((i - 1f) / segments, lineTarget);
                float to = Mathf.Min(i / (float)segments, lineTarget);

                if (to > from)
                    seq.Insert(t - 0.12f,
                        DOVirtual.Float(from, to, 0.12f, v => lineFill.fillAmount = v)
                                 .SetEase(Ease.Linear));
            }
           
        }
        seq.Insert(3.2f, DOVirtual.Float(0f, 1f, 1.5f, v => lineBgFill.fillAmount = v)
                          .SetEase(Ease.Linear));

        seq.Insert(3.4f, nextCardGroup.DOFade(1f, 0.4f));

        seq.AppendInterval(1.0f);
        seq.Insert(3.4f, pressSpaceGroup.DOFade(1f, 0.4f));
        seq.AppendCallback(() => { 
            CanSkip = true;
            getReadyGroup.DOFade(1f, 0.4f).SetId(this);
            Say("GET READY"); 
        });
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
        getReadyGroup.alpha = 0;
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
        int segments = path.Length - 1;                              // 5 nodes = 4 tukde
        lineTarget = Mathf.Clamp01((doneIndex + 1f) / segments);
        lineFill.fillAmount = 0f;
        lineBgFill.fillAmount = 0f;
        for (int i = 0; i < path.Length; i++)
        {
            bool done = i <= doneIndex;
            bool next = i == doneIndex + 1;
            bool isLocked = !done && !next;

            path[i].cleared.gameObject.SetActive(done);
            path[i].opened.gameObject.SetActive(next);
            path[i].locked.gameObject.SetActive(isLocked);
            path[i].numOpened.text = (i + 1).ToString();
            path[i].numLocked.text = (i + 1).ToString();
        }
    }

    Tween Count(TMP_Text label, int to, string prefix, float duration)
    {
        float v = 0f;
        return DOTween.To(() => v, x => { v = x; label.text = prefix + Mathf.RoundToInt(x); }, to, duration)
                      .SetEase(Ease.OutCubic);
    }

    void Say(string s)
    {
        getReadyText.text = s;
        getReadyText.transform.DOKill();
        getReadyText.transform.localScale = Vector3.one * 0.4f;
        getReadyText.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack, 3f);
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
        pressSpaceGroup.DOKill();      
        getReadyGroup.DOKill();        
        titleText.transform.DOKill();
        getReadyText.transform.DOKill();
    }

    void OnDisable() => Kill();
}