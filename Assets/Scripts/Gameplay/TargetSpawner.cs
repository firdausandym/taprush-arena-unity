using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using TapRush.Core;

namespace TapRush.Gameplay
{
    public class TargetSpawner : MonoBehaviour
    {
        [SerializeField] private GameConfigSO config;
        [SerializeField] private TargetOrb orbPrefab;
        [SerializeField] private Camera mainCamera;

        public event Action<int> OnTargetScored;

        private IObjectPool<TargetOrb> orbPool;
        private readonly List<TargetOrb> activeOrbs = new List<TargetOrb>();
        private readonly Color[] palette =
        {
            new Color(0.22f, 0.74f, 0.97f),
            new Color(0.20f, 0.83f, 0.60f),
            new Color(0.98f, 0.75f, 0.14f),
            new Color(0.96f, 0.45f, 0.71f)
        };

        private float spawnTimer;
        private bool isSpawning;

        private void Awake()
        {
            if (mainCamera == null) mainCamera = Camera.main;

            orbPool = new ObjectPool<TargetOrb>(
                createFunc: () => Instantiate(orbPrefab, transform),
                actionOnGet: orb => orb.gameObject.SetActive(true),
                actionOnRelease: orb => orb.gameObject.SetActive(false),
                actionOnDestroy: orb => Destroy(orb.gameObject),
                collectionCheck: false,
                defaultCapacity: config.defaultPoolCapacity,
                maxSize: config.maxPoolSize
            );
        }

        public void StartSpawning()
        {
            ClearAllActive();
            spawnTimer = 0.1f;
            isSpawning = true;
        }

        public void StopSpawning()
        {
            isSpawning = false;
            ClearAllActive();
        }

        private void Update()
        {
            if (!isSpawning) return;

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnOrb();
                spawnTimer = config.spawnIntervalSeconds;
            }
        }

        private void SpawnOrb()
        {
            TargetOrb orb = orbPool.Get();
            activeOrbs.Add(orb);

            Vector3 worldPos = GetRandomViewportPosition();
            Color color = palette[UnityEngine.Random.Range(0, palette.Length)];
            orb.Initialize(worldPos, config.orbLifetimeSeconds, color, HandleOrbDespawn);
        }

        private void HandleOrbDespawn(TargetOrb orb, bool wasTapped)
        {
            if (activeOrbs.Remove(orb))
            {
                orbPool.Release(orb);
            }

            if (wasTapped)
            {
                OnTargetScored?.Invoke(config.pointsPerHit);
            }
        }

        private void ClearAllActive()
        {
            for (int i = activeOrbs.Count - 1; i >= 0; i--)
            {
                activeOrbs[i].ForceRelease();
                orbPool.Release(activeOrbs[i]);
            }
            activeOrbs.Clear();
        }

        private Vector3 GetRandomViewportPosition()
        {
            float vx = UnityEngine.Random.Range(0.15f, 0.85f);
            float vy = UnityEngine.Random.Range(0.20f, 0.78f);
            Vector3 world = mainCamera.ViewportToWorldPoint(new Vector3(vx, vy, 10f));
            world.z = 0f;
            return world;
        }
    }
}