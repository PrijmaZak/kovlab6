using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TrainingTrack;

// Автоматический прогон проверок сцены ЛР 6 без диалоговых окон.
// Результаты пишутся в JSON; снимки выполняются отдельно командами Pipeline.
public static class SceneChecksRunner
{
    private static int passed;
    private static int failed;
    private static readonly List<string> rows = new List<string>();

    private static void Test(string name, Action action)
    {
        try { action(); passed++; rows.Add(name + "|OK|"); }
        catch (Exception error) { failed++; rows.Add(name + "|FAIL|" + error.Message); }
    }

    private static void Require(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Условие проверки не выполнено");
    }

    // Вызывается из Play Mode.
    public static void Run()
    {
        passed = 0; failed = 0; rows.Clear();
        var spawner = UnityEngine.Object.FindFirstObjectByType<ObstacleSpawner>();
        var orbit = UnityEngine.Object.FindFirstObjectByType<OrbitCamera>();
        Test("Генератор назначен", () => Require(spawner != null));
        Test("Камера назначена", () => Require(orbit != null));
        if (spawner != null && orbit != null)
        {
            Test("Ссылка на префаб", () => Require(spawner.ObstaclePrefab != null));
            Test("Контейнер созданных объектов", () => Require(spawner.GeneratedRoot != null));
            Test("Цель камеры", () => Require(orbit.Target != null));
            Test("Очистка", () => { spawner.Clear(); Require(spawner.SpawnedCount == 0); });
            Test("Создание", () => { spawner.Generate(); Require(spawner.SpawnedCount == 8); });
            Test("Повторное создание", () => { spawner.Generate(); Require(spawner.SpawnedCount == 8); });
            Test("Число активных потомков", () =>
            {
                int count = 0;
                foreach (Transform t in spawner.GeneratedRoot)
                    if (t.gameObject.activeSelf) count++;
                Require(count == 8);
            });
            Test("Сброс камеры", () =>
            {
                orbit.Step(1f, 1f);
                orbit.ResetView();
                Require(Mathf.Abs(orbit.Yaw) < 0.001f);
            });
            Test("Разные интервалы кадра", () =>
            {
                orbit.ResetView();
                for (int i = 0; i < 60; i++) orbit.Step(1f, 1f / 60f);
                float a = orbit.Yaw;
                orbit.ResetView();
                for (int i = 0; i < 30; i++) orbit.Step(1f, 1f / 30f);
                Require(Mathf.Abs(a - orbit.Yaw) < 0.001f);
                orbit.ResetView();
            });
            // Финальное состояние: полный набор и исходный вид.
            spawner.Generate();
            orbit.ResetView();
        }
        string json = JsonUtility.ToJson(new Wrapper { passed = passed, failed = failed });
        string target = Environment.GetEnvironmentVariable("LABCHECKS_OUT");
        if (string.IsNullOrEmpty(target)) target = "../DocsShots/scene6_checks.json";
        File.WriteAllText(target, json + "\n" + string.Join("\n", rows));
        Debug.Log("SCENECHECKS: passed=" + passed + " failed=" + failed);
    }

    [Serializable]
    private class Wrapper
    {
        public int passed;
        public int failed;
    }
}
