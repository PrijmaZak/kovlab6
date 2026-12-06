# TrainingTrack — лабораторная работа № 6

Учебная трасса в Unity: интерактивная площадка с восемью препятствиями, камерой
обзора и панелью команд. Проект на Unity 6.3 LTS (редактор 6000.3.28f1) с пакетом
Input System 1.20.1; логика написана на C# как компоненты MonoBehaviour.

## Возможности

- восемь препятствий создаются из префаба при старте: позиции вычисляются по индексу
  (`TrackLayout.Position`) — чётные слева, нечётные справа, шаг вдоль дороги;
- `ObstacleSpawner.Generate` заменяет прежнюю группу новой (без накопления),
  `Clear` удаляет только созданную группу, не трогая сцену;
- камера `OrbitCamera` вращается вокруг `CameraTarget` при удержании A/D или стрелок,
  скорость не зависит от FPS (умножение на `Time.deltaTime`), R возвращает исходный вид;
- разовые команды дублируются панелью `TrackPanel`: G создать, C очистить, R камера;
- неверные настройки (количество, шаг, границы площадки, неназначенные ссылки)
  дают понятное сообщение в статусе панели, а не исключение в консоль.

## Запуск

1. Unity Hub → Projects → Add project from disk → папка `TrainingTrack`.
2. Редактор **6000.3.28f1** (Unity 6.3 LTS), Input System восстанавливается из манифеста.
3. Откройте `Assets/Scenes/TrainingTrack` и нажмите Play.
4. Клавиши: A/D — поворот камеры, R — сброс вида, G — создать препятствия,
   C — очистить, клик внутри Game для фокуса ввода.
5. Учебный пример: сцена `SpinDemo` (вращающийся куб, `SpinExample`).

## Проверки

Меню **Практикум**:
- «Проверить расчёт позиций» — 15 сценариев `TrackLayout` (в редакторе, без Play);
- «Проверить сцену в Play Mode» — генератор, очистка, повторное создание,
  число активных потомков, сброс камеры и независимость от частоты кадров
  (запускать на сцене TrainingTrack в Play).

## Состав

```
Assets/Scenes/TrainingTrack.unity   основная сцена (Ground, CameraTarget, GeneratedRoot, Spawner, Main Camera, Panel)
Assets/Scenes/SpinDemo.unity        сцена примера
Assets/Prefabs/Obstacle.prefab     образец препятствия
Assets/Scripts/TrackLayout.cs       геометрия: позиции и Validate
Assets/Scripts/ObstacleSpawner.cs   генерация и очистка группы
Assets/Scripts/OrbitCamera.cs       поворот и размещение камеры
Assets/Scripts/TrackPanel.cs        готовая панель команд (IMGUI)
Assets/Scripts/SpinExample.cs       пример вращения из теории
Assets/Editor/LabChecks.cs          открытые проверки (меню Практикум)
Assets/Materials/                  материалы площадки, препятствий и меток
docs/ЛР6_Отчет.docx                 отчёт по работе
```

Git-хвосты (`Library`, `Temp`, `Logs`, `obj`) в репозиторий не входят — сохраняются
`Assets`, `Packages` и `ProjectSettings` целиком.
