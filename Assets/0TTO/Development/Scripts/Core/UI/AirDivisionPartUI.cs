using DG.Tweening;
using OTTO.UI.SelectionSystem;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AirDivisionPartUI : MonoBehaviour, ISelectable,
    IPointerClickHandler
{
    public event Action<PointerEventData> OnSelectableClick;

    private static Color COLOR_SELECTED = new(0.3372549f, 0.3921569f, 0.7490196f, 1f);

    [SerializeField]
    private Image m_BackgroundImage;

    [SerializeField]
    private TextMeshProUGUI m_LevelText;

    [SerializeField]
    private TextMeshProUGUI m_DescriptionText;

    private Color m_InitColor;
    private bool m_IsDragging = false;

    private void Start()
    {
        m_InitColor = m_BackgroundImage.color;
    }

    public void Select()
    {
        ChangeColor(m_BackgroundImage, COLOR_SELECTED);
    }

    public void Unselect()
    {
        ChangeColor(m_BackgroundImage, m_InitColor);
    }

    public void Initialize(AirDivisionPart part)
    {
        m_LevelText.SetText("Level " + part.Level);
        m_DescriptionText.SetText(part.Name);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!m_IsDragging)
            OnSelectableClick?.Invoke(eventData);
    }

    private void ChangeColor(Image image, Color colorToChange)
    {
        DOTween.Kill(image.GetInstanceID());
        image.DOColor(colorToChange, .2f)
            .SetId(image.GetInstanceID());
    }
}
