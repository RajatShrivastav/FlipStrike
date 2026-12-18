using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Serializable]
    public class FlipSlot
    {
        public GameObject root;   // whole slot (empty ring)
        public Transform fill;    // filled icon inside, starts at scale 0
    }

    [Header("Refs")]
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text levelText, flipsText, scoreText, timerText;
    [SerializeField] Transform timerRoot;      // gets the tick punch
    [SerializeField] Image timerRing;          // Image Type = Filled, Radial 360
    //[SerializeField] FlipSlot[] slots;

    [Header("Timer colors")]
    [SerializeField] Color timerNormal = new(0.24f, 0.9f, 1f);
    [SerializeField] Color timerWarning = new(1f, 0.25f, 0.2f);
    [SerializeField] int warningSeconds = 10;

    float shownScore;
    int lastSec;
    bool warning;
    Tween scoreTween;

    public void Setup(int level, int totalLevels, int flipsNeeded, float timeLimit)
    {
        levelText.text = $"LEVEL <color=#FFD21F>{level}</color> / {totalLevels}";
        flipsText.text = $"0<color=#FFD21F>/{flipsNeeded}</color>";

        //for (int i = 0; i < slots.Length; i++)
        //{
        //    slots[i].root.SetActive(i < flipsNeeded);
        //    slots[i].fill.DOKill();
        //    slots[i].fill.localScale = Vector3.zero;
        //}

        scoreTween?.Kill();
        shownScore = 0;
        scoreText.text = "0";

        warning = false;
        lastSec = -1;
        timerRing.fillAmount = 1f;
        timerRing.color = timerNormal;
        timerText.color = Color.white;
        timerText.text = Mathf.CeilToInt(timeLimit).ToString();
    }

    public void Show() { group.DOKill(); group.DOFade(1f, 0.3f); }
    public void Hide() { group.DOKill(); group.DOFade(0f, 0.2f); }

    public void SetFlips(int done, int needed)
    {
        flipsText.text = $"{done}<color=#FFD21F>/{needed}</color>";
        flipsText.transform.DOKill(true);
        flipsText.transform.DOPunchScale(Vector3.one * 0.35f, 0.4f, 8, 0.6f);

        //if (done - 1 >= 0 && done - 1 < slots.Length)
        //{
        //    Transform f = slots[done - 1].fill;
        //    f.DOKill();
        //    f.localScale = Vector3.zero;
        //    f.DOScale(1f, 0.55f).SetEase(Ease.OutBack, 3f);
        //    slots[done - 1].root.transform.DOPunchScale(Vector3.one * 0.25f, 0.4f, 8, 0.6f);
        //}
    }

    // score rolls up instead of jumping
    public void SetScore(int newScore)
    {
        scoreTween?.Kill();
        scoreTween = DOTween.To(() => shownScore, v =>
        {
            shownScore = v;
            scoreText.text = Mathf.RoundToInt(v).ToString();
        }, newScore, 0.6f).SetEase(Ease.OutCubic);

        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 8, 0.6f);
    }

    public void SetTimer(float timeLeft, float timeLimit)
    {
        timerRing.fillAmount = Mathf.Clamp01(timeLeft / timeLimit);

        int sec = Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
        if (sec == lastSec) return;
        lastSec = sec;
        timerText.text = sec.ToString();

        if (sec <= warningSeconds && sec > 0)
        {
            if (!warning)
            {
                warning = true;
                timerRing.DOColor(timerWarning, 0.25f);
                timerText.DOColor(timerWarning, 0.25f);
            }
            // tick every second in the warning zone
            timerRoot.DOKill(true);
            timerRoot.DOPunchScale(Vector3.one * 0.25f, 0.35f, 6, 0.6f);
        }
    }
}
