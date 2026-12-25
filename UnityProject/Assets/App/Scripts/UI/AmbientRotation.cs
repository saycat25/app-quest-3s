using UnityEngine;

namespace QuestApp.UI
{
    public sealed class AmbientRotation : MonoBehaviour
    {
        [SerializeField] private Vector3 localAxis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 4f;

        public void Initialize(Vector3 axis, float speed)
        {
            localAxis = axis.sqrMagnitude > 0.0001f ? axis.normalized : Vector3.up;
            degreesPerSecond = speed;
        }

        private void Update()
        {
            transform.Rotate(localAxis, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
