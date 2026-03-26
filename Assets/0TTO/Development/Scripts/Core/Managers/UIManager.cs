using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

[DefaultExecutionOrder(-1)]
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Canvas m_Canvas;

    [Space(5)]
    [Header("Start Screen")]
    [SerializeField] private RectTransform m_StartScreen;

    [Space(5)]
    [Header("In-Game Screen")]
    [SerializeField] private RectTransform m_InGameScreen;
    [SerializeField] private RectTransform m_InGameScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI m_InGameScreen_MoneyText;
    [SerializeField] private TextMeshProUGUI m_InGameScreen_LevelText;
    [SerializeField] private RectTransform m_InGameScreen_MoneyImageRef;

    [Space(5)]
    [SerializeField] private TextMeshProUGUI m_WinScreen_LevelEndMoneyText;

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    private Tween m_MoneyNumaretorTween;

    protected override void Awake()
    {
        base.Awake();

        m_InGameEventChannel.GameStartedEvent += OnGameStarted;
        m_InGameEventChannel.LevelStartedEvent += OnLevelStarted;
        m_InGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        m_InGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;
    }

    private void OnDestroy()
    {
        m_InGameEventChannel.GameStartedEvent -= OnGameStarted;
        m_InGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        m_InGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        m_InGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;
    }

    private void Start()
    {
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();
    }

    private void Update()
    {
        //UpdateTargetIndicators();
    }

    private void OnGameStarted()
    {
        m_InGameScreen_MoneyText.text = GameManager.Instance.CurrentMoney.ToString();
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();
    }

    private void OnLevelStarted()
    {
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();
    }

    private void OnLevelAccomplished()
    {
        JSONDataManager.Instance.Data.TotalMoney = GameManager.Instance.CurrentMoney + GameManager.Instance.MoneyEarnedInLevel;
        JSONDataManager.Instance.SaveData();

        DOVirtual.Int(0, 100, 1f, intValue =>
        {
            m_WinScreen_LevelEndMoneyText.text = intValue.ToString();
        }).SetDelay(.5f);
        //winScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        //winScreen_LevelEndMoneyText.text = Mathf.RoundToInt(GameManager.Instance.moneyEarnedInLevel * .5f) + " x " + GameManager.Instance.multiplier;
        //winScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
        //    .SetLoops(-1)
        //    .SetEase(Ease.Linear);

        //inGameScreen.gameObject.SetActive(false);
        //winScreen.gameObject.SetActive(true);

        //float firstPartDuration = .5f;
        //float secondPartDuration = .75f;
        //int index = 0;
        //float timePosition = 0f;
        //Sequence sequence = DOTween.Sequence();

        //foreach (RectTransform moneyRefPoint in winScreen_moneyAnimImageRefPoints)
        //{
        //    GameObject moneyImageGO = ObjectPooler.Instance.SpawnFromPool("moneyUI", winScreen_LevelEndMoneyImage.rectTransform.position, Quaternion.identity, false);
        //    RectTransform moneyImageTransform = moneyImageGO.GetComponent<RectTransform>();

        //    moneyImageTransform.localScale = Vector3.one * .512f;

        //    Tween moneyFirstMoveTween = moneyImageTransform.DOMove(moneyRefPoint.position, firstPartDuration);
        //    Tween moneyFirstScaleTween = moneyImageTransform.DOScale(Vector3.one, firstPartDuration).OnStart(() => moneyImageGO.SetActive(true));
        //    Tween moneySecondMoveTween = moneyImageTransform.DOMove(moneyAnimDestinationRefPoint.position, secondPartDuration).SetEase(Ease.InExpo);
        //    Tween moneySecondScaleTween = moneyImageTransform.DOScale(Vector3.one * .9f, secondPartDuration)
        //        .OnComplete(() =>
        //        {
        //            // Taptic.Light();
        //            ObjectPooler.Instance.PushToQueue("moneyUI", moneyImageGO);
        //            winScreen_MoneyBG.DORewind();
        //            winScreen_MoneyBG.DOPunchScale(Vector3.one * .25f, .25f, 1, .1f);
        //        });

        //    timePosition = firstPartDuration * ((float)index++ / winScreen_moneyAnimImageRefPoints.Length);

        //    sequence.Insert(timePosition, moneyFirstMoveTween).Insert(timePosition, moneyFirstScaleTween)
        //        .Insert(timePosition + 1f, moneySecondMoveTween).Insert(timePosition + 1f, moneySecondScaleTween);
        //}
    }

    private void OnMoneyUpdated(int updatedAmount)
    {
        Utils.KillTweenIfActive(ref m_MoneyNumaretorTween);

        m_MoneyNumaretorTween = DOVirtual.Int(int.Parse(m_InGameScreen_MoneyText.text), GameManager.Instance.CurrentMoney, .5f, intValue =>
        {
            m_InGameScreen_MoneyText.text = intValue.ToString();
        }).OnComplete(() => m_MoneyNumaretorTween = null);
    }

    private IEnumerator PushToQueue(string tag, GameObject go)
    {
        yield return Utils.GetWaitForSeconds(.5f);
        ObjectPooler.Instance.PushToQueue(tag, go, false);
    }

    #region TargetIndicators

    //public TargetIndicator AddTargetIndicator(GameObject target, Color color, Sprite inScreenImage, Sprite offScreenImage)
    //{
    //    Canvas canvas = GetComponent<Canvas>();
    //    //TargetIndicator indicator = Instantiate(targetIndicatorPrefab, canvas.transform);
    //    TargetIndicator indicator = ObjectPooler.Instance.SpawnFromPool("targetIndicator", transform.position, Quaternion.identity, false).GetComponent<TargetIndicator>();
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, canvas);
    //    indicator.SetImageAndColors(color, inScreenImage, offScreenImage);
    //    indicator.transform.SetParent(targetIndicatorsParent, false);
    //    indicator.rectTransform.localScale = Vector3.one * .45f;
    //    targetIndicators.Add(indicator);

    //    indicator.gameObject.SetActive(true);

    //    return indicator;
    //}

    //void UpdateTargetIndicators()
    //{
    //    if (targetIndicators.Count > 0)
    //    {
    //        targetIndicators.ForEach(targetIndicator => targetIndicator.UpdateTargetIndicator());
    //    }
    //}

    //public void ChangeIndicatorTarget(TargetIndicator indicator, GameObject target)
    //{
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, GetComponent<Canvas>());
    //}

    //public void RemoveTargetIndicator(TargetIndicator indicator)
    //{
    //    indicator.gameObject.SetActive(false);
    //    targetIndicators.Remove(indicator);

    //    ObjectPooler.Instance.PushToQueue("targetIndicator", indicator.gameObject, false);
    //}

    #endregion
}