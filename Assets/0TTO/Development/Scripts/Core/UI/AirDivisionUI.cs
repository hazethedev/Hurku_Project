using DG.Tweening;
using OTTO.UI.SelectionSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AirDivisionUI : MonoBehaviour, ISelectable,
    IPointerClickHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    public event System.Action<PointerEventData> OnSelectableClick;

    [field: SerializeField]
    public AirDivisionSettings AirDivisionSettings { get; private set; }

    [SerializeField]
    private Image m_TitleImage;

    [SerializeField]
    private TextMeshProUGUI m_TitleText;

    private bool m_IsDragging = false;

    private void Start()
    {
        m_TitleText.SetText(AirDivisionSettings.DivisionName.ToUpper());
    }

    public void Select()
    {
        ScaleUpTitleImage();
        m_TitleText.color = Color.red;
    }

    public void Unselect()
    {
        ScaleDownTitleImage();
        m_TitleText.color = Color.white;
    }

    public int GetCurrentLevel()
    {
        var data = JSONDataManager.Instance.Data.AirDivisions.Find(data => data.AirDivisionName.Equals(AirDivisionSettings.DivisionName));

        if (data == null)
        {
            data = new AirDivisionData(AirDivisionSettings.DivisionName);
            JSONDataManager.Instance.Data.AirDivisions.Add(data);
            JSONDataManager.Instance.SaveData();
        }

        return data.Level;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!m_IsDragging)
            OnSelectableClick?.Invoke(eventData);
    }

    private void ScaleUpTitleImage() => ScaleTitleImage(Vector3.one * 1.15f, .1f);
    private void ScaleDownTitleImage() => ScaleTitleImage(Vector3.one, .1f);
    private void ScaleTitleImage(Vector3 scale, float duration)
    {
        DOTween.Kill(m_TitleImage.GetInstanceID());
        m_TitleImage.transform.DOScale(scale, duration)
            .SetId(m_TitleImage.GetInstanceID());
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        m_IsDragging = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        m_IsDragging = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        m_IsDragging = true;
    }
}
