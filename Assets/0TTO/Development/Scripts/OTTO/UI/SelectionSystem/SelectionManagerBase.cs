using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace OTTO.UI.SelectionSystem
{
    public abstract class SelectionManagerBase<TSelectable> : MonoBehaviour
        where TSelectable : ISelectable
    {
        public event System.Action<TSelectable> OnSelectableSelect;
        public event System.Action<TSelectable> OnUnselect;

        [SerializeField]
        protected TSelectable[] m_Selectables;
        public TSelectable CurrentSelected { get; private set; }

        protected virtual void Awake()
        {
            RegisterListeners();
        }

        protected virtual void OnDestroy()
        {
            UnregisterListeners();
        }

        protected void SetSelectableCurrent(TSelectable selectable)
        {
            Unselect();

            CurrentSelected = selectable;
            CurrentSelected.Select();

            OnSelectableSelect?.Invoke(CurrentSelected);
        }

        protected void Unselect()
        {
            if (CurrentSelected == null) return;

            var unselected = CurrentSelected;
            CurrentSelected = default;
            unselected.Unselect();
            OnUnselect?.Invoke(unselected);
        }

        protected virtual void OnSelectableSelected(TSelectable selectable) { }
        protected virtual void OnUnselected(TSelectable selectable) { }

        protected void ForEach(System.Action<TSelectable> action)
        {
            foreach (var selectable in m_Selectables)
                action.Invoke(selectable);
        }

        protected void ForEach(System.Action<TSelectable, int> actionWithIndex)
        {
            for (int i = 0; i < m_Selectables.Length; i++)
            {
                actionWithIndex.Invoke(m_Selectables[i], i);
            }
        }

        private void OnSelectableClick(TSelectable selectable, PointerEventData _)
        {
            if (!selectable.Equals(CurrentSelected))
            {
                SetSelectableCurrent(selectable);
            }
        }

        private void RegisterListeners()
        {
            OnSelectableSelect  += OnSelectableSelected;
            OnUnselect          += OnUnselected;

            foreach (TSelectable selectable in m_Selectables)
            {
                selectable.OnSelectableClick += (eventData) => OnSelectableClick(selectable, eventData);
            }
        }

        private void UnregisterListeners()
        {
            OnSelectableSelect  -= OnSelectableSelected;
            OnUnselect          -= OnUnselected;

            foreach (TSelectable selectable in m_Selectables)
            {
                selectable.OnSelectableClick -= (eventData) => OnSelectableClick(selectable, eventData);
            }
        }
    }
}
