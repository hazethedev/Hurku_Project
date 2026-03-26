using DG.Tweening;
using OTTO.UI.SelectionSystem;
using UnityEngine;

public class AirDivisionPartUIManager : SelectionManagerBase<AirDivisionPartUI>
{
    [SerializeField] private AirDivisionUIManager m_AirDivisionUIManager;

    protected override void Awake()
    {
        base.Awake();

        m_AirDivisionUIManager.OnSelectableSelect += OnAirDivisionUISelect;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        m_AirDivisionUIManager.OnSelectableSelect -= OnAirDivisionUISelect;
    }

    private void OnAirDivisionUISelect(AirDivisionUI airDivisionUI)
    {
        float duration = .5f;
        float timePosition = 0f;
        Sequence sequence = DOTween.Sequence();

        ForEach(Load);

        void Load(AirDivisionPartUI airDivisionPartUI, int index)
        {
            var part = airDivisionUI.AirDivisionSettings.GetAirDivisionPart(index + 1);
            airDivisionPartUI.Initialize(part);

            Tween scaleUpTween = airDivisionPartUI.transform.DOScale(Vector3.one * 1.015f, duration * .5f);
            Tween scaleDownTween = airDivisionPartUI.transform.DOScale(Vector3.one, duration * .5f);

            sequence.Insert(timePosition, scaleUpTween);
            sequence.Insert(timePosition + (duration * .5f), scaleDownTween);

            timePosition += .1f;
        }

        SetSelectableCurrent(m_Selectables[airDivisionUI.GetCurrentLevel() - 1]);
    }
}
