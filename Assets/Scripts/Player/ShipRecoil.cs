using UnityEngine;

namespace ChickenOmelette.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class ShipRecoil : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float dipDistance = 0.08f;
        [SerializeField, Min(0.01f)] private float returnSeconds = 0.14f;

        private Rigidbody2D body;
        private Vector2 appliedOffset;
        private float kick;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        public void Kick()
        {
            kick = 1f;
        }

        private void LateUpdate()
        {
            if (body == null)
            {
                return;
            }

            Vector2 basePosition = body.position - appliedOffset;

            float eased = kick * kick;
            appliedOffset = Vector2.down * (dipDistance * eased);
            body.position = basePosition + appliedOffset;

            if (kick > 0f)
            {
                kick = Mathf.Max(0f, kick - Time.deltaTime / returnSeconds);
            }
        }

        private void OnDisable()
        {
            if (body != null && appliedOffset != Vector2.zero)
            {
                body.position -= appliedOffset;
            }

            appliedOffset = Vector2.zero;
            kick = 0f;
        }
    }
}
