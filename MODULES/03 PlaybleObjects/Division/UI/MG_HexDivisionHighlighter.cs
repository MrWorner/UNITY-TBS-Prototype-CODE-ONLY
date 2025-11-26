/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexDivisionHighlighter.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Подсветка юнита с оригинальной анимацией Glow и выбором
//              из 5 анимаций клика для иконки и фона.
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.LineOfSight;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.LineOfSight;
using Sirenix.OdinInspector;
using UnityEngine;
using DG.Tweening;

namespace MG_HexGameTBS.PlaybleObjects
{
    // 1. Энумератор ТОЛЬКО для анимаций клика
    public enum ClickAnimationType
    {
        None,
        PunchScale, // Стандартное "нажатие кнопки"
        Shake,
        Flip,
        Flash
    }

    public class MG_HexDivisionHighlighter : MonoBehaviour, IVisibility
    {
        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Visibility _currentVisibility = Visibility.Visible;
        private Tween _activeGlowTween;
        #endregion

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required, SerializeField] private MG_HexDivisionHighlighterSettings _settings;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required, SerializeField] private SpriteRenderer _spriteRenderer;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), ReadOnly, SerializeField] private MG_Faction _side;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Tooltip("Трансформ иконки юнита"), SerializeField] private Transform _unitIconTransform;
        // 2. Добавляем ссылку на рендерер фона юнита
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Tooltip("Рендерер фона юнита (на MG_HexDivision)"), SerializeField] private SpriteRenderer _unitBackgroundRenderer;
        #endregion

        #region Поля: Настройки анимаций
        [Title("Анимация Клика (на фон и иконку)")]
        [SerializeField] private ClickAnimationType _clickAnimationType = ClickAnimationType.PunchScale;

        [ShowIf("_clickAnimationType", ClickAnimationType.PunchScale)]
        [SerializeField] private float _punchScale = 0.15f;
        [ShowIf("_clickAnimationType", ClickAnimationType.PunchScale)]
        [SerializeField] private int _punchVibrato = 5;

        [ShowIf("_clickAnimationType", ClickAnimationType.Shake)]
        [SerializeField] private float _shakeStrength = 5f;

        [SerializeField] private float _clickDuration = 0.25f;

        [Title("Анимация Подсветки (Highlighter)")]
        [SerializeField] private float _glowDuration = 1.0f;
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            _settings = _settings ?? MG_GameManager.UnitHighlighterSettings;
            if (_spriteRenderer == null) Debug.LogError("MG_HexDivisionHighlighter: 'spriteRenderer' не прикреплен!");

            // Автопоиск компонентов, если они не назначены вручную
            if (_unitIconTransform == null)
                _unitIconTransform = transform.parent.Find("Icon");

            // 3. Ищем SpriteRenderer на родительском объекте
            if (_unitBackgroundRenderer == null)
                _unitBackgroundRenderer = transform.parent.GetComponent<SpriteRenderer>();

            if (_unitIconTransform == null) Debug.LogWarning("Не найден 'Icon' для анимации клика.");
            if (_unitBackgroundRenderer == null) Debug.LogWarning("Не найден 'SpriteRenderer' на родителе для анимации фона.");
        }

        private void OnDestroy()
        {
            StopAllAnimations();
        }
        #endregion

        #region Публичные методы
        public void SetSide(MG_Faction side)
        {
            _side = side;
            SetColor(side.Color);
        }

        public void Deselect()
        {
            StopAllAnimations();
            if (_side != null)
            {
                SetColor(_side.Color);
            }
        }

        public void Stop() => Deselect();

        public void Select(bool isClicked)
        {
            StopAllAnimations();

            if (isClicked)
            {
                // 4. Проигрываем выбранную анимацию клика
                PlaySelectionClickAnimation();

                // Ваша оригинальная логика для highlighter осталась без изменений
                PlayGlowAnimation(_side.Color, Color.cyan, _glowDuration);
            }
            else
            {
                // Ваша оригинальная логика для highlighter осталась без изменений
                PlayGlowAnimation(_settings.Color_Enemy, Color.yellow, _glowDuration * 0.5f);
            }
        }

        public void Start_AllyForSelection()
        {
            StopAllAnimations();
            PlayGlowAnimation(Color.green, Color.yellow, _glowDuration * 0.7f);
        }

        public void Start_EnemyForAttack()
        {
            StopAllAnimations();
            PlayGlowAnimation(_settings.Color_Enemy, Color.yellow, _glowDuration * 0.5f);
        }
        #endregion

        #region Личные методы (Анимации DOTween)

        /// <summary>
        /// Воспроизводит выбранную в инспекторе анимацию КЛИКА на иконке и фоне.
        /// </summary>
        private void PlaySelectionClickAnimation()
        {
            // 5. Switch для выбора и запуска нужной анимации
            switch (_clickAnimationType)
            {
                case ClickAnimationType.PunchScale:
                    if (_unitIconTransform) _unitIconTransform.DOPunchScale(Vector3.one * _punchScale, _clickDuration, _punchVibrato, 1);
                    if (_unitBackgroundRenderer) _unitBackgroundRenderer.transform.DOPunchScale(Vector3.one * _punchScale, _clickDuration, _punchVibrato, 1);
                    break;
                case ClickAnimationType.Shake:
                    if (_unitIconTransform) _unitIconTransform.DOShakePosition(_clickDuration, _shakeStrength);
                    if (_unitBackgroundRenderer) _unitBackgroundRenderer.transform.DOShakePosition(_clickDuration, _shakeStrength);
                    break;
                case ClickAnimationType.Flip:
                    if (_unitIconTransform) _unitIconTransform.DOPunchRotation(new Vector3(0, 180, 0), _clickDuration, 0, 1);
                    if (_unitBackgroundRenderer) _unitBackgroundRenderer.transform.DOPunchRotation(new Vector3(0, 180, 0), _clickDuration, 0, 1);
                    break;
                case ClickAnimationType.Flash:
                    if (_unitIconTransform) _unitIconTransform.GetComponent<SpriteRenderer>()?.DOFade(0.5f, _clickDuration * 0.5f).SetLoops(2, LoopType.Yoyo);
                    if (_unitBackgroundRenderer) _unitBackgroundRenderer.DOFade(0.5f, _clickDuration * 0.5f).SetLoops(2, LoopType.Yoyo);
                    break;
            }
        }

        /// <summary>
        /// Запускает бесконечную анимацию свечения (переливание между двумя цветами).
        /// Эта функция осталась без изменений.
        /// </summary>
        private void PlayGlowAnimation(Color startColor, Color endColor, float duration)
        {
            _spriteRenderer.color = startColor;
            _activeGlowTween = _spriteRenderer.DOColor(endColor, duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void StopAllAnimations()
        {
            _activeGlowTween?.Kill();
            _activeGlowTween = null;

            // 6. Добавлено убийство анимаций для фона и иконки
            if (_unitIconTransform) _unitIconTransform.DOKill();
            if (_unitBackgroundRenderer) _unitBackgroundRenderer.transform.DOKill();

            _spriteRenderer.DOKill();
        }

        private void SetColor(Color color)
        {
            _spriteRenderer.DOKill();
            _spriteRenderer.color = color;
        }
        #endregion

        #region МЕТОДЫ ИНТЕРФЕЙСА "IVisibility" (Без изменений)
        public void SetVisibility(Visibility visibility) { /* ... ваш код без изменений ... */ }
        public bool IsVisible() => _currentVisibility.Equals(Visibility.Visible);
        public bool IsGreyFog() => _currentVisibility.Equals(Visibility.GreyFog);
        public bool IsBlackFog() => _currentVisibility.Equals(Visibility.BlackFog);
        #endregion
    }
}