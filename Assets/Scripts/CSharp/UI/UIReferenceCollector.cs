using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using Object = UnityEngine.Object;
public class UIReferenceCollector : MonoBehaviour
{
    [Serializable]
    public struct RefItem
    {
        public string key;
        public Object target;
    }

    public List<RefItem> items = new List<RefItem>();

    private Dictionary<string, Object> _cache;


    private void EnsureCache()
    {
        if (_cache != null) return;
        
        _cache = new Dictionary<string, Object>(items.Count);

        foreach (var item in items)
        {
            if (!string.IsNullOrEmpty(item.key))
                _cache[item.key] = item.target;
        }
    }


    public GameObject GetGameObject(string key)
    {
        EnsureCache();
        if (!_cache.TryGetValue(key, out var obj) || obj == null) return null;
        if (obj is GameObject go) return go;
        if (obj is Component c) return c.gameObject;
        return null;

    }
    
    private T Get<T>(string key) where T : Component
    {
        EnsureCache();
        if (!_cache.TryGetValue(key, out var obj) || obj == null) return null;
        if (obj is T comp) return comp;
        if (obj is GameObject go) return go.GetComponent<T>();
        if (obj is Component c) return c.GetComponent<T>();
        return null;
    }

    public Button GetButton(string key) => Get<Button>(key);
    public Text GetText(string key) => Get<Text>(key);
    public Image GetImage(string key) => Get<Image>(key);
    public RectTransform GetRectTransform(string key) => Get<RectTransform>(key);
    
    public LoopGridScrollRect GetLoopGridScrollRect(string key) => Get<LoopGridScrollRect>(key);


}