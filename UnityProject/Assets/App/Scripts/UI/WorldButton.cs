using System;
using UnityEngine;

namespace QuestApp.UI
{
    [DisallowMultipleComponent]
    public sealed class WorldButton : MonoBehaviour
    {
        [SerializeField] private Renderer targetRenderer;

        private Material _normal;
        private Material _hover;
        private Action _onPressed;
        private bool _isHovered;

        public void Initialize(Material normal, Material hover, Action onPressed)
        {
            _normal = normal;
            _hover = hover;
            _onPressed = onPressed;

            if (targetRenderer == null)
                targetRenderer = GetComponent<Renderer>();

            ApplyVisual();
        }

        public void SetHovered(bool hovered)
        {
            if (_isHovered == hovered)
                return;

            _isHovered = hovered;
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

            Material selected = _isHovered && _hover != null ? _hover : _normal;
            if (selected != null)
                targetRenderer.sharedMaterial = selected;
        }

        private void OnDisable()
        {
            _isHovered = false;
            ApplyVisual();
        }
    }
}
