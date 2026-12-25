using System;
using UnityEngine;
using UnityEngine.XR;
using QuestApp.UI;

namespace QuestApp.XR
{
    public sealed class WorldUiRaycaster : MonoBehaviour
    {
        private sealed class RayState
        {
            public XRNode Node;
            public int PointerId;
            public LineRenderer Line;
            public WorldButton Hovered;
            public bool TriggerWasPressed;
            public bool BackWasPressed;
        }

        [SerializeField] private Transform trackingOrigin;
        [SerializeField] private float rayLength = 6f;

        private Action _onBack;
        private bool _hapticsEnabled = true;
        private RayState _left;
        private RayState _right;

        public void Initialize(Transform origin, Material rayMaterial, Action onBack, bool hapticsEnabled)
        {
            trackingOrigin = origin;
            _onBack = onBack;
            _hapticsEnabled = hapticsEnabled;
            _left = CreateState(XRNode.LeftHand, "Left Controller Ray", rayMaterial);
            _right = CreateState(XRNode.RightHand, "Right Controller Ray", rayMaterial);
        }

        public void SetHapticsEnabled(bool enabled)
        {
            _hapticsEnabled = enabled;
        }

        public void SetRayMaterial(Material material)
        {
            if (_left != null && _left.Line != null)
                _left.Line.sharedMaterial = material;

            if (_right != null && _right.Line != null)
                _right.Line.sharedMaterial = material;
        }

        private RayState CreateState(XRNode node, string objectName, Material material)
        {
            GameObject rayObject = new GameObject(objectName);
            rayObject.transform.SetParent(transform, false);

            LineRenderer line = rayObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = 0.004f;
            line.endWidth = 0.0015f;
            line.numCapVertices = 2;
            line.sharedMaterial = material;
            line.enabled = false;

            return new RayState { Node = node, PointerId = (int)node, Line = line };
        }

        private void Update()
        {
            if (trackingOrigin == null)
                return;

            UpdateRay(_left);
            UpdateRay(_right);
        }

        private void UpdateRay(RayState state)
        {
            InputDevice device = InputDevices.GetDeviceAtXRNode(state.Node);
            if (!device.isValid ||
                !device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) ||
                !device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
            {
                SetHovered(state, null);
                state.Line.enabled = false;
                state.TriggerWasPressed = false;
                state.BackWasPressed = false;
                return;
            }

            Vector3 origin = trackingOrigin.TransformPoint(localPosition);
            Quaternion rotation = trackingOrigin.rotation * localRotation;
            Vector3 direction = rotation * Vector3.forward;

            state.Line.enabled = true;
            state.Line.SetPosition(0, origin);

            Vector3 rayEnd = origin + direction * rayLength;
            WorldButton target = null;
            if (Physics.Raycast(new Ray(origin, direction), out RaycastHit hit, rayLength, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                rayEnd = hit.point;
                target = hit.collider.GetComponent<WorldButton>();
                if (target == null)
                    target = hit.collider.GetComponentInParent<WorldButton>();
            }

            state.Line.SetPosition(1, rayEnd);
            SetHovered(state, target);

            bool triggerPressed = false;
            device.TryGetFeatureValue(CommonUsages.triggerButton, out triggerPressed);

            if (triggerPressed && !state.TriggerWasPressed && target != null)
            {
                target.Press();
                SendClickHaptic(device);
            }

            state.TriggerWasPressed = triggerPressed;

            bool backPressed = false;
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out backPressed);
            if (backPressed && !state.BackWasPressed)
                _onBack?.Invoke();

            state.BackWasPressed = backPressed;
        }

        private void SendClickHaptic(InputDevice device)
        {
            if (!_hapticsEnabled || !device.isValid ||
                !device.TryGetHapticCapabilities(out HapticCapabilities capabilities))
                return;

            if (capabilities.supportsImpulse)
                device.SendHapticImpulse(0u, 0.22f, 0.045f);
        }

        private static void SetHovered(RayState state, WorldButton target)
        {
            if (state.Hovered == target)
                return;

            if (state.Hovered != null)
                state.Hovered.SetPointerHover(state.PointerId, false);

            state.Hovered = target;

            if (state.Hovered != null)
                state.Hovered.SetPointerHover(state.PointerId, true);
        }

        private void OnDestroy()
        {
            if (_left != null && _left.Hovered != null)
                _left.Hovered.SetPointerHover(_left.PointerId, false);

            if (_right != null && _right.Hovered != null)
                _right.Hovered.SetPointerHover(_right.PointerId, false);
        }
    }
}
