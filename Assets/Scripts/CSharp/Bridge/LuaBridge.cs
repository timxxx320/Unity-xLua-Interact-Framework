using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using StarterAssets;
using UnityEngine.U2D;

//负责lua与C#互相调用,存放调用lua函数的委托
public class LuaBridge : MonoBehaviour
{
    private static LuaBridge _instance;
    
    public static LuaBridge Instance => _instance;

    public RectTransform hudCanvasRect;

    public RectTransform interactPromptRect;

    public Text interactPromptText;

    public Transform uiNormalLayer;
    public Transform uiPopupLayer;
    public Transform uiTipsLayer;

    public GameObject bagRedDotObj;

    private StarterAssetsInputs _starterInputs;
    
    private Action<int, bool> _onInteractTrigger;
    
    private Action<string> _onCSharpInput;

    private static readonly List<InteractTriggerProxy> _interactProxies = new List<InteractTriggerProxy>();

    private static SpriteAtlas _itemAtlas;
    
    private static readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();

    private Camera _mainCamera;
    private void Awake()
    {
        _instance = this;
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (_onCSharpInput == null)
        {
            return;
        }

        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.fKey.wasPressedThisFrame)
        {
            _onCSharpInput.Invoke("F");
        }

        if (keyboard.bKey.wasPressedThisFrame)
        {
            _onCSharpInput.Invoke("B");
        }
        
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            _onCSharpInput.Invoke("Escape");
        }
        

    }


    private void OnDestroy()
    {
        ClearCallbacks();
        if (_instance == this) _instance = null;
        _spriteCache.Clear();
        _itemAtlas = null;
    }
    
    //注册和注销交互物
    public static void RegisterInteractProxy(InteractTriggerProxy proxy)
    {
        if (proxy != null && !_interactProxies.Contains(proxy))
        {
            _interactProxies.Add(proxy);
        }
    }

    public static void UnregisterInteractProxy(InteractTriggerProxy proxy)
    {
        _interactProxies.Remove(proxy);
    }
    
    public static int GetInteractProxyCount() => _interactProxies.Count;

    public static InteractTriggerProxy GetInteractProxyAt(int index)
    {
        if (index < 0 || index >= _interactProxies.Count) return null;
        return _interactProxies[index];
    }
    
    
    //绑定和清理回调

    public void BindTriggerCallback(Action<int, bool> onTrigger)
    {
        _onInteractTrigger = onTrigger;
    }

    public static void NotifyInteractTrigger(int entityId, bool isEnter)
    {
        _instance?._onInteractTrigger?.Invoke(entityId,isEnter);
    }

    public void BindInputCallback(Action<string> onInput)
    {
        _onCSharpInput = onInput;
    }

    public void ClearCallbacks()
    {
        _onCSharpInput = null;
        _onInteractTrigger = null;
    }
    
    
    //lua调用C#常用函数
    public static void SetPosition(Transform t, float x, float y, float z)
    {
        t.position = new Vector3(x, y, z);
    }

    public static void GetPosition(Transform t, out float x, out float y, out float z)
    {
        Vector3 position = t.position;
        x = position.x;
        y = position.y;
        z = position.z;
    }

    public static float GetDistanceSqr(Transform a, Transform b)
    {
        return (a.position - b.position).sqrMagnitude;
    }


    public bool UpdateWorldPromptPos(Transform target, float offsetY, RectTransform canvasRect, RectTransform promptRect)
    {
        if (_mainCamera == null || target == null || canvasRect == null || promptRect == null)
        {
            return false;
        }

        Vector3 worldPos = target.position + Vector3.up * offsetY;
        Vector3 screenPos = _mainCamera.WorldToScreenPoint(worldPos);

        if (screenPos.z <= 0f)
            return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, null, out Vector2 localPos))
            return false;

        promptRect.anchoredPosition = localPos;
        return true;

    }

    public void SetPromptText(Component textComp, string content)
    {
        Text label = textComp as Text;
        if (label != null && label.text != content)
            label.text = content;
    }
    
    public static void SetCursorMode(bool uiMode)
    {
        Cursor.lockState = uiMode ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = uiMode;

        if (_instance == null) return;
        if (_instance._starterInputs == null)
            _instance._starterInputs = FindObjectOfType<StarterAssetsInputs>();

        if (_instance._starterInputs != null)
        {
            _instance._starterInputs.cursorLocked = !uiMode;
            _instance._starterInputs.cursorInputForLook = !uiMode;
            if (uiMode) _instance._starterInputs.look = Vector2.zero;
        }
    }

    public static GameObject InstantiateUI(string resPath, Transform parent)
    {
        GameObject prefab = Resources.Load<GameObject>(resPath);

        if (prefab == null)
        {
            Debug.LogError("[LuaBridge] 找不到 UI Prefab: Resources/" + resPath);
            return null;
        }

        return Instantiate(prefab, parent, false);
        
    }

    public static void SetImageSprite(Image img, string iconName)
    {
        if (img == null || string.IsNullOrEmpty(iconName)) return;

        if (!_spriteCache.TryGetValue(iconName, out Sprite sprite) || sprite == null)
        {
            if (_itemAtlas == null)
                _itemAtlas = Resources.Load<SpriteAtlas>("Atlases/ItemAtlas");

            sprite = _itemAtlas != null
                ? _itemAtlas.GetSprite(iconName)
                : Resources.Load<Sprite>("Icons/" + iconName);

            if (sprite == null)
            {
                Debug.LogWarning("[LuaBridge] 找不到图标: " + iconName);
                return;
            }
            _spriteCache[iconName] = sprite;
        }

        img.sprite = sprite;

    }
    
    
    
    

}