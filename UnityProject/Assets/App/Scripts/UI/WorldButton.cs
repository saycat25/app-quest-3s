using System.Collections.Generic;
using UnityEngine;

namespace QuestApp.UI
{
    [DisallowMultipleComponent]
    public sealed class WorldButton : MonoBehaviour
    {
        [SerializeField] private Renderer targetRenderer;

        private readonly HashSet<int> _hoveringPointers = new HashSet<int>();
        private Material _normal;
        private Material _hover;
        private System.Action _onPressed;

        public bool IsHovered => _hoveringPointers.Count > 0;

        public void Initialize(Material normal, Material hover, System.Action onPressed)
        {
            _normal = normal;
            _hover = hover;
            _onPressed = onPressed;

            if (targetRenderer == null)
                targetRenderer = GetComponent<Renderer>();

            ApplyVisual();
        }

        public void SetPointerHover(int pointerId, bool hovered)
        {
            if (hovered)
                _hoveringPointers.Add(pointerId);
            else
                _hoveringPointers.Remove(pointerId);

            ApplyVisual();
        }

        public void Press()
        {
            _onPressed?.Invoke();
        }

        private void ApplyVisual()
        {
            if (targetRenderer == null)
                return;

            Material selected = _hoveringPointers.Count > 0 && _hover != null ? _hover : _normal;
            if (selected != null)
                targetRenderer.sharedMaterial = selected;
        }

        private void OnDisable()
        {
            _hoveringPointers.Clear();
            ApplyVisual();
        }
    }
}
