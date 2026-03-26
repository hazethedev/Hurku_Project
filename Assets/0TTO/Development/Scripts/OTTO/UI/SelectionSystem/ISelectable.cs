using System;
using UnityEngine.EventSystems;

namespace OTTO.UI.SelectionSystem
{
    public interface ISelectable
    {
        event Action<PointerEventData> OnSelectableClick;
        void Select();
        void Unselect();
    }
}