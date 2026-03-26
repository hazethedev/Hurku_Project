using UnityEngine;
using UnityEngine.EventSystems;

public class UnselectionHandler : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private AirDivisionUIManager m_SelectionManager;

    public void OnPointerClick(PointerEventData _)
    {
        m_SelectionManager.MakeUnselect();
    }
}
