using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrainingTrack
{
    public sealed class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject obstaclePrefab;
        [SerializeField] private Transform generatedRoot;
        [SerializeField, Range(1, TrackLayout.MaxCount)] private int count = 8;
        [SerializeField] private float sideOffset = 2f;
        [SerializeField] private float firstZ = -14f;
        [SerializeField] private float spacing = 4f;
        private readonly List<GameObject> spawned = new List<GameObject>();

        public int SpawnedCount { get { return spawned.Count; } }
        public string Status { get; private set; } = "Готово к созданию препятствий";
        public Transform GeneratedRoot { get { return generatedRoot; } }
        public GameObject ObstaclePrefab { get { return obstaclePrefab; } }

        private void Start() { Generate(); }

        public void Generate()
        {
            if (!Application.isPlaying) return;
            try
            {
                if (obstaclePrefab == null || generatedRoot == null)
                    throw new InvalidOperationException("Назначьте префаб и GeneratedRoot в Inspector.");
                TrackLayout.Validate(count, sideOffset, firstZ, spacing);
                // Проверки выполнены до удаления предыдущей группы.
                // Повторная генерация не накапливает старые экземпляры.
                Clear();

                for (int i = 0; i < count; i++)
                {
                    // Родитель задаётся сразу, исходное преобразование берётся относительно него.
                    GameObject instance = Instantiate(obstaclePrefab, generatedRoot, false);
                    instance.transform.localPosition = TrackLayout.Position(i, sideOffset, firstZ, spacing);
                    spawned.Add(instance);
                }
                Status = "Создано препятствий: " + spawned.Count + ".";
            }
            catch (ArgumentException error) { Status = error.Message; }
            catch (InvalidOperationException error) { Status = error.Message; }
        }

        public void Clear()
        {
            if (!Application.isPlaying) return;
            // Удаляются только экземпляры, созданные этим генератором.
            // Сначала отключение, затем Destroy и очистка списка.
            for (int i = 0; i < spawned.Count; i++)
            {
                GameObject instance = spawned[i];
                if (instance == null) continue;
                instance.SetActive(false);
                Destroy(instance);
            }
            spawned.Clear();
            Status = "Препятствия удалены.";
        }
    }
}
