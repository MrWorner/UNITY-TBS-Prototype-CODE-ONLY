using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using DG.Tweening;
using System.Linq;
using MG_Base.Pathfinding;

namespace MG_HexGameTBS.Pathfinding
{
    public class MG_PathAreaVisualizator : MonoBehaviour
    {
        public enum PathAnimationType { PopInAndPulse, Pulse, Float, PopIn, RotateAndFade, HorizontalShake, Flash }
        public enum ColorMode { Single, Faction, GradientByDistance, ColorWave, TieredStatic, TieredAnimated }

        private static MG_PathAreaVisualizator _instance;
        private readonly List<GameObject> _activeVisuals = new List<GameObject>();
        private readonly Queue<GameObject> _visualPool = new Queue<GameObject>();

        // Управляющие корутины и твины
        private Coroutine _visualsMasterCoroutine;
        private Tween _waveControllerTween; // Единый "дирижёр" для анимации волны
        private readonly Dictionary<SpriteRenderer, float> _visualDistances = new Dictionary<SpriteRenderer, float>();

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _pathVisualPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Tilemap _gridReference;
        #endregion

        #region Поля: General Settings
        [BoxGroup("General Settings"), SerializeField] private int _initialPoolSize = 50;
        [BoxGroup("General Settings"), Tooltip("Количество объектов, обрабатываемых за один кадр в корутине."), SerializeField] private int _batchSize = 25;
        #endregion

        #region Поля: Анимация
        [BoxGroup("Animation Settings"), SerializeField] private PathAnimationType _animationType = PathAnimationType.PopInAndPulse;
        [BoxGroup("Animation Settings"), SerializeField] private float _animationDuration = 1.2f;

        private bool ShowPulseSettings => _animationType == PathAnimationType.Pulse || _animationType == PathAnimationType.PopInAndPulse;
        [BoxGroup("Animation Settings"), ShowIf("ShowPulseSettings"), SerializeField] private float _pulseScaleTo = 0.85f;
        [BoxGroup("Animation Settings"), ShowIf("ShowPulseSettings"), Range(0f, 1f), SerializeField] private float _pulseStartFade = 0.7f;
        [BoxGroup("Animation Settings"), ShowIf("_animationType", PathAnimationType.Float), SerializeField] private float _floatHeight = 0.15f;
        [BoxGroup("Animation Settings"), ShowIf("_animationType", PathAnimationType.HorizontalShake), SerializeField] private float _shakeStrength = 0.1f;
        #endregion

        #region Поля: Цвет
        [BoxGroup("Color Settings"), SerializeField] private ColorMode _colorMode = ColorMode.ColorWave;

        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.Single), SerializeField] private Color _visualColor = Color.cyan;
        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.GradientByDistance), SerializeField] private Gradient _movementCostGradient;
        [BoxGroup("Color Settings"), ShowIf("_animationType", PathAnimationType.Flash), SerializeField] private Color _flashColor = Color.white;

        // Настройки для ColorWave (НОВЫЙ АЛГОРИТМ)
        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.ColorWave), SerializeField] private Color _waveBaseColor = new Color(0.1f, 0.1f, 0.4f, 0.6f);
        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.ColorWave), SerializeField] private Color _waveHighlightColor = Color.cyan;
        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.ColorWave), Tooltip("Ширина гребня волны в клетках"), SerializeField] private float _waveThickness = 2.5f;
        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.ColorWave), Tooltip("Время, за которое волна проходит от центра до края"), SerializeField] private float _waveTravelTime = 1.5f;
        [BoxGroup("Color Settings"), ShowIf("_colorMode", ColorMode.ColorWave), Tooltip("Задержка перед повторением волны"), SerializeField] private float _waveRepeatDelay = 1f;

        // Настройки для Tiered режимов
        private bool ShowTieredSettings => _colorMode == ColorMode.TieredStatic || _colorMode == ColorMode.TieredAnimated;
        [BoxGroup("Color Settings"), ShowIf("ShowTieredSettings"), SerializeField] private Color _tier1Color = Color.green;
        [BoxGroup("Color Settings"), ShowIf("ShowTieredSettings"), SerializeField] private Color _tier2Color = Color.yellow;
        [BoxGroup("Color Settings"), ShowIf("ShowTieredSettings"), SerializeField] private Color _tier3Color = Color.red;
        [BoxGroup("Color Settings"), ShowIf("ShowTieredSettings"), Range(0f, 1f), SerializeField] private float _tier1Threshold = 0.33f;
        [BoxGroup("Color Settings"), ShowIf("ShowTieredSettings"), Range(0f, 1f), SerializeField] private float _tier2Threshold = 0.66f;
        #endregion

        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;

        #region Свойства
        public static MG_PathAreaVisualizator Instance { get { if (_instance == null) { _instance = FindFirstObjectByType<MG_PathAreaVisualizator>(); } return _instance; } }
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            if (_instance != null) { DebugUtils.LogInstanceAlreadyExists(this, _instance); } else { _instance = this; }
            if (_pathVisualPrefab == null) DebugUtils.LogMissingReference(this, nameof(_pathVisualPrefab));
            if (_gridReference == null) DebugUtils.LogMissingReference(this, nameof(_gridReference));

            InitializePool();
            MG_GameManager.UnitObjectFactory.OnNewUnitCreated += SubscribeToNewUnit;
        }

        private void OnDestroy()
        {
            _waveControllerTween?.Kill();
        }
        #endregion

        #region Публичные методы
        public void Show(IReadOnlyCollection<Vector2Int> pathInRange, Vector2Int startPos, Color factionColor)
        {
            if (_visualsMasterCoroutine != null)
            {
                StopCoroutine(_visualsMasterCoroutine);
            }

            // ✅ ДОБАВИТЬ: Немедленно очищаем словарь при остановке корутины
            _visualDistances.Clear();

            _visualsMasterCoroutine = StartCoroutine(HandleShow(pathInRange, startPos, factionColor));
        }

        public void Clear()
        {
            if (_visualsMasterCoroutine != null)
            {
                StopCoroutine(_visualsMasterCoroutine);
            }

            // ✅ ДОБАВИТЬ: Немедленно очищаем словарь при остановке корутины
            _visualDistances.Clear();

            _visualsMasterCoroutine = StartCoroutine(HandleClear());
        }
        #endregion

        #region Корутины
        private IEnumerator HandleShow(IReadOnlyCollection<Vector2Int> pathInRange, Vector2Int startPos, Color factionColor)
        {
            yield return StartCoroutine(ClearCoroutine());
            yield return StartCoroutine(ShowCoroutine(pathInRange, startPos, factionColor));
        }

        private IEnumerator HandleClear()
        {
            yield return StartCoroutine(ClearCoroutine());
        }

        private IEnumerator ShowCoroutine(IReadOnlyCollection<Vector2Int> pathInRange, Vector2Int startPos, Color factionColor)
        {
            _visualDistances.Clear(); // Оставляем для дополнительной безопасности
            if (pathInRange == null || pathInRange.Count == 0) yield break;

            float maxDistance = 1;
            if (pathInRange.Count > 0)
            {
                maxDistance = pathInRange.Max(pos => Vector2Int.Distance(startPos, pos));
                if (maxDistance == 0) maxDistance = 1;
            }

            int processedCount = 0;
            foreach (var position in pathInRange.ToArray())
            {
                Vector3 worldPos = _gridReference.GetCellCenterWorld((Vector3Int)position);
                GameObject visualInstance = GetVisualFromPool(worldPos);
                _activeVisuals.Add(visualInstance);

                var sr = visualInstance.GetComponentInChildren<SpriteRenderer>();
                float distance = Vector2Int.Distance(startPos, position);

                // ✅ ИСПРАВЛЕНИЕ: Безопасное добавление в словарь
                if (sr != null)
                {
                    if (_visualDistances.ContainsKey(sr))
                    {
                        _visualDistances[sr] = distance; // Обновляем существующий ключ
                    }
                    else
                    {
                        _visualDistances.Add(sr, distance); // Добавляем новый ключ
                    }
                }

                ApplyColor(sr, position, startPos, maxDistance, factionColor);
                ApplyAnimation(visualInstance);

                processedCount++;
                if (processedCount >= _batchSize)
                {
                    processedCount = 0;
                    yield return null;
                }
            }

            if (_colorMode == ColorMode.ColorWave)
            {
                StartWaveController(maxDistance);
            }
        }

        private IEnumerator ClearCoroutine()
        {
            _waveControllerTween?.Kill();

            // ✅ ДОБАВИТЬ: Очищаем словарь в начале очистки
            _visualDistances.Clear();

            if (_activeVisuals.Count == 0) yield break;

            int processedCount = 0;
            List<GameObject> visualsToClear = new List<GameObject>(_activeVisuals);
            _activeVisuals.Clear();

            foreach (var visual in visualsToClear)
            {
                visual.transform.DOKill();
                visual.GetComponentInChildren<SpriteRenderer>()?.DOKill();
                visual.SetActive(false);
                _visualPool.Enqueue(visual);

                processedCount++;
                if (processedCount >= _batchSize)
                {
                    processedCount = 0;
                    yield return null;
                }
            }
        }

        #endregion

        #region Личные методы
        private void ApplyColor(SpriteRenderer sr, Vector2Int currentPos, Vector2Int startPos, float maxDistance, Color factionColor)
        {
            if (sr == null) return;

            float distance = Vector2Int.Distance(startPos, currentPos);
            float distanceNormal = maxDistance > 0 ? distance / maxDistance : 0;

            switch (_colorMode)
            {
                case ColorMode.Single: sr.color = _visualColor; break;
                case ColorMode.Faction: sr.color = factionColor; break;
                case ColorMode.GradientByDistance: sr.color = _movementCostGradient.Evaluate(distanceNormal); break;
                case ColorMode.ColorWave: sr.color = _waveBaseColor; break;
                case ColorMode.TieredStatic:
                case ColorMode.TieredAnimated:
                    if (distanceNormal <= _tier1Threshold) sr.color = _tier1Color;
                    else if (distanceNormal <= _tier2Threshold) sr.color = _tier2Color;
                    else sr.color = _tier3Color;
                    break;
            }
        }

        private void ApplyAnimation(GameObject visualInstance)
        {
            SpriteRenderer sr = visualInstance.GetComponentInChildren<SpriteRenderer>();
            Transform tr = visualInstance.transform;

            tr.localScale = Vector3.one;
            tr.localEulerAngles = Vector3.zero;
            Color startColor = sr != null ? sr.color : Color.white;

            if (_colorMode == ColorMode.TieredAnimated)
            {
                sr.DOColor(startColor * 1.5f, _animationDuration).SetLoops(-1, LoopType.Yoyo);
            }

            switch (_animationType)
            {
                case PathAnimationType.PopInAndPulse:
                    tr.localScale = Vector3.zero;
                    if (sr != null) sr.color = new Color(startColor.r, startColor.g, startColor.b, 1f);

                    tr.DOScale(1f, _animationDuration / 2).SetEase(Ease.OutBack)
                        .OnComplete(() =>
                        {
                            tr.DOScale(_pulseScaleTo, _animationDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
                            if (sr != null)
                            {
                                sr.DOFade(_pulseStartFade, _animationDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
                            }
                        });
                    break;
                case PathAnimationType.Pulse:
                    tr.DOScale(_pulseScaleTo, _animationDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
                    if (sr != null)
                    {
                        sr.color = new Color(startColor.r, startColor.g, startColor.b, _pulseStartFade);
                        sr.DOFade(1f, _animationDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
                    }
                    break;
                case PathAnimationType.Float:
                    tr.DOMoveY(tr.position.y + _floatHeight, _animationDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                    break;
                case PathAnimationType.PopIn:
                    tr.localScale = Vector3.zero;
                    tr.DOScale(1f, _animationDuration / 2).SetEase(Ease.OutBack);
                    break;
                case PathAnimationType.RotateAndFade:
                    tr.DORotate(new Vector3(0, 0, 360), _animationDuration * 2, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear);
                    sr?.DOFade(0.5f, _animationDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
                    break;
                case PathAnimationType.HorizontalShake:
                    tr.DOShakePosition(_animationDuration, new Vector3(_shakeStrength, 0, 0), 10, 90, false, true).SetLoops(-1, LoopType.Restart);
                    break;
                case PathAnimationType.Flash:
                    sr?.DOColor(_flashColor, _animationDuration / 2).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
                    break;
            }
        }

        private void StartWaveController(float maxDistance)
        {
            _waveControllerTween?.Kill();

            float waveHeadPosition = 0f;

            var waveSequence = DOTween.Sequence();
            waveSequence
                .Append(DOTween.To(() => waveHeadPosition, x => waveHeadPosition = x, maxDistance + _waveThickness, _waveTravelTime).SetEase(Ease.OutSine))
                .AppendInterval(_waveRepeatDelay);

            waveSequence.OnUpdate(() => UpdateAllVisualsColorForWave(waveHeadPosition));
            waveSequence.SetLoops(-1);

            _waveControllerTween = waveSequence;
        }

        private void UpdateAllVisualsColorForWave(float waveHeadPosition)
        {
            foreach (var visual in _visualDistances)
            {
                SpriteRenderer sr = visual.Key;
                if (sr == null || !sr.gameObject.activeInHierarchy) continue;

                float distance = visual.Value;
                float intensity = Mathf.Clamp01(1 - Mathf.Abs(distance - waveHeadPosition) / _waveThickness);
                sr.color = Color.Lerp(_waveBaseColor, _waveHighlightColor, intensity);
            }
        }

        private void InitializePool()
        {
            for (int i = 0; i < _initialPoolSize; i++)
            {
                GameObject visualInstance = Instantiate(_pathVisualPrefab, transform);
                visualInstance.SetActive(false);
                _visualPool.Enqueue(visualInstance);
            }
        }

        private GameObject GetVisualFromPool(Vector3 position)
        {
            GameObject visualInstance;

            if (_visualPool.Count > 0)
            {
                visualInstance = _visualPool.Dequeue();
                visualInstance.transform.position = position;
                visualInstance.SetActive(true);

                // ✅ ДОБАВИТЬ: Убедимся, что SpriteRenderer чист от предыдущих анимаций
                var sr = visualInstance.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    sr.DOKill(); // Останавливаем все анимации DOTween
                    sr.color = Color.white; // Сбрасываем цвет на базовый
                    sr.transform.localScale = Vector3.one; // Сбрасываем масштаб
                }
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=yellow>MG_PathAreaVisualizator:</color> <color=orange>Пул пуст! Создан новый объект.</color>", _ColoredDebug);
                visualInstance = Instantiate(_pathVisualPrefab, position, Quaternion.identity, transform);
            }

            return visualInstance;
        }


        private void SubscribeToNewUnit(MG_HexDivision unit)
        {
            unit.OnSelected += ShowAvailableCellsForUnit;
            unit.OnDeselected += HideAvailableCellsForUnit;
        }

        private void ShowAvailableCellsForUnit(MG_HexDivision unit)
        {
            Show(unit.Movement.GetPathContainer().PathInRange, unit.Pos, unit.Side.Color);
        }

        private void HideAvailableCellsForUnit(MG_HexDivision unit)
        {
            Clear();
        }
        #endregion
    }
}