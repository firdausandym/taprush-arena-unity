using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TapRush.Gameplay
{
    [RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
    public class TargetOrb : MonoBehaviour, IPointerDownHandler
    {
        private Action<TargetOrb, bool> onDespawnCallback;
        private float lifeTimer;
        private float maxLife;
        private bool isActive;
        private Vector3 initialScale;

        private void Awake()
        {
            initialScale = transform.localScale;
        }

        public void Initialize(Vector3 position, float lifetime, Color color, Action<TargetOrb, bool> onDespawn)
        {
            transform.position = position;
            transform.localScale = initialScale;
            GetComponent<SpriteRenderer>().color = color;

            maxLife = lifetime;
            lifeTimer = lifetime;
            onDespawnCallback = onDespawn;
            isActive = true;
        }

        private void Update()
        {
            if (!isActive) return;

            lifeTimer -= Time.deltaTime;
            float ratio = Mathf.Clamp01(lifeTimer / maxLife);
            transform.localScale = initialScale * Mathf.Lerp(0.35f, 1f, ratio);

            if (lifeTimer <= 0f)
            {
                Despawn(wasTapped: false);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!isActive) return;
            Despawn(wasTapped: true);
        }

        public void ForceRelease()
        {
            isActive = false;
        }

        private void Despawn(bool wasTapped)
        {
            if (!isActive) return;
            isActive = false;
            onDespawnCallback?.Invoke(this, wasTapped);
        }
    }
}