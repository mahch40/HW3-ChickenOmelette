using UnityEngine;

namespace ChickenOmelette.Core
{
    public class HitFlash : MonoBehaviour
    {
        private const string OverlayName = "HitFlashOverlay";

        [SerializeField, Min(0.01f)] private float flashSeconds = 0.07f;

        private SpriteRenderer overlay;
        private float remaining;

        public static void Play(GameObject target)
        {
            if (target == null || !target.TryGetComponent(out SpriteRenderer source))
            {
                return;
            }

            HitFlash flash = target.GetComponent<HitFlash>();
            if (flash == null)
            {
                flash = target.AddComponent<HitFlash>();
            }

            flash.Show(source);
        }

        private void Show(SpriteRenderer source)
        {
            if (overlay == null)
            {
                overlay = CreateOverlay();
            }

            if (overlay == null)
            {
                return;
            }

            overlay.sprite = source.sprite;
            overlay.sortingLayerID = source.sortingLayerID;
            overlay.sortingOrder = source.sortingOrder;
            overlay.flipX = source.flipX;
            overlay.flipY = source.flipY;
            overlay.enabled = true;
            remaining = flashSeconds;
        }

        private SpriteRenderer CreateOverlay()
        {
            Transform existing = transform.Find(OverlayName);
            if (existing != null)
            {
                return existing.GetComponent<SpriteRenderer>();
            }

            GameObject go = new GameObject(OverlayName);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, 0.01f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.color = Color.white;
            renderer.enabled = false;
            return renderer;
        }

        private void Update()
        {
            if (remaining <= 0f)
            {
                return;
            }

            remaining -= Time.deltaTime;
            if (remaining <= 0f && overlay != null)
            {
                overlay.enabled = false;
            }
        }

        private void OnDisable()
        {
            remaining = 0f;
            if (overlay != null)
            {
                overlay.enabled = false;
            }
        }
    }
}