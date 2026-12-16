using UnityEngine;

//负责Trigger检测，具体逻辑交给lua
public class InteractTriggerProxy : MonoBehaviour
{
    //给策划填的参数
    public int entityId;
    public string interactType;
    public Transform visualRoot;
    public Transform linkedTarget;

    [SerializeField] private bool sinkOnOpen;
    [SerializeField] private Transform chestLid;

    private const float GateDuration = 0.72f;
    private const float LidDuration = 0.42f;

    private Renderer _visualRenderer;
    private Material _visualMaterial;
    private Vector3 _linkedInitialPos;
    private Vector3 _gateFrom, _gateTo;
    private float _gateProgress = 1f;
    private bool _hasGateState;

    private Quaternion _closedLid;
    private bool _wasApproached;
    private bool _lidOpened;
    private float _lidProgress = 1f;

    private void Awake()
    {
        Transform target = visualRoot != null ? visualRoot : transform;

        _visualRenderer = target.GetComponentInChildren<Renderer>();

        if (linkedTarget != null)
            _linkedInitialPos = linkedTarget.position;
        if (chestLid != null)
            _closedLid = chestLid.localRotation;

        LuaBridge.RegisterInteractProxy(this);
    }

    private void Update()
    {
        if (_gateProgress < 1f && linkedTarget != null)
        {
            _gateProgress = Mathf.Clamp01(_gateProgress + Time.deltaTime / GateDuration);
            linkedTarget.position = _gateProgress >= 1f
                ? _gateTo
                : Vector3.Lerp(_gateFrom, _gateTo, Mathf.SmoothStep(0f, 1f, _gateProgress));
        }

        if (_lidProgress < 1f && chestLid != null)
        {
            _lidProgress = Mathf.Clamp01(_lidProgress + Time.deltaTime / LidDuration);
            ApplyLidPose();
        }
    }

    private void ApplyLidPose()
    {
        float angle = Mathf.SmoothStep(0f, 65f, _lidProgress);
        chestLid.localRotation = _closedLid * Quaternion.AngleAxis(angle, Vector3.right);
    }

    private void OnDestroy()
    {
        LuaBridge.UnregisterInteractProxy(this);
        if (_visualMaterial != null) Destroy(_visualMaterial);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _wasApproached = true;
        LuaBridge.NotifyInteractTrigger(entityId,true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        LuaBridge.NotifyInteractTrigger(entityId,false);
    }

    //给lua调用的方法
    public void SetVisualActive(bool active)
    {
        if (visualRoot != null && visualRoot != transform)
        {
            visualRoot.gameObject.SetActive(active);
        }
        else if (_visualRenderer != null)
        {
            _visualRenderer.enabled = active;
        }
    }

    public void SetVisualColor(float r, float g, float b)
    {
        if (_visualRenderer != null)
        {
            if (_visualMaterial == null) _visualMaterial = _visualRenderer.material;
            var color = new Color(r, g, b);
            _visualMaterial.color = color;
            if (linkedTarget != null && _visualMaterial.HasProperty("_EmissionColor"))
            {
                _visualMaterial.EnableKeyword("_EMISSION");
                _visualMaterial.SetColor("_EmissionColor", color * 0.65f);
            }
        }

        // TreasureChest 只在服务端确认已开启时改色。首次靠近前收到的是恢复状态。
        if (chestLid != null && !_lidOpened)
        {
            _lidOpened = true;
            _lidProgress = _wasApproached ? 0f : 1f;
            ApplyLidPose();
        }
    }

    public void SetLinkedTargetOffsetY(float offsetY)
    {
        if (linkedTarget == null) return;

        Vector3 destination = _linkedInitialPos + Vector3.up * (sinkOnOpen ? -offsetY : offsetY);
        if (_hasGateState && destination == _gateTo) return;

        // 机关的首个偏移来自全量快照，重进 Play 时直接恢复，之后的切换才播放动画。
        bool restore = !_hasGateState && sinkOnOpen;
        _hasGateState = true;
        _gateFrom = linkedTarget.position;
        _gateTo = destination;
        _gateProgress = restore ? 1f : 0f;
        if (restore) linkedTarget.position = _gateTo;
    }
}
