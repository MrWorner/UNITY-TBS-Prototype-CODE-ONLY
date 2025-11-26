using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class MG_HexDivisionBrightnessPulsator : MonoBehaviour
{
    #region Поля: Required
    [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private SpriteRenderer _spriteRenderer;
    #endregion Поля: Required

    #region Поля
    [BoxGroup("SETTINGS"), SerializeField] private float _pulseDuration = 1.0f;
    [BoxGroup("SETTINGS"), SerializeField] private float _minBrightness = 0.75f;
    [BoxGroup("SETTINGS"), SerializeField] private float _maxBrightness = 1.5f;
    [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Tween _pulsationTween;
    [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
    #endregion Поля

    #region Свойства
    public Tween PulsationTween { get => _pulsationTween; }
    #endregion Свойства

    private Material _materialInstance;

    #region Методы UNITY
    private void Awake()
    {
        if (_spriteRenderer == null) DebugUtils.LogMissingReference(this, nameof(_spriteRenderer));

        _materialInstance = _spriteRenderer.material;
        ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MG_HexDivisionBrightnessPulsator:</color> Инициализация. Материал <color=yellow>{0}</color> получен.", _ColoredDebug, _materialInstance.name);
    }

    private void OnDestroy()
    {
        _pulsationTween?.Kill();
    }
    #endregion Методы UNITY

    #region Публичные методы
    [Button]
    public void StartPulsation()
    {
        StopPulsation();
        ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MG_HexDivisionBrightnessPulsator:</color> Запуск пульсации. Длительность: <color=yellow>{0}s</color>, Яркость: <color=yellow>{1} -> {2}</color>.", _ColoredDebug, _pulseDuration, _minBrightness, _maxBrightness);

        _materialInstance.SetFloat("_HsvBright", _minBrightness);

        _pulsationTween = _materialInstance.DOFloat(_maxBrightness, "_HsvBright", _pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    [Button]
    public void StopPulsation()
    {
        if (_pulsationTween == null) return;

        ColoredDebug.CLog(gameObject, "<color=#7FFFD4>MG_HexDivisionBrightnessPulsator:</color> Остановка пульсации. Возврат яркости к <color=yellow>1.0</color>.", _ColoredDebug);
        _pulsationTween?.Kill();
        _pulsationTween = null;
        _materialInstance.SetFloat("_HsvBright", 1.0f);
    }
    #endregion Публичные методы
}