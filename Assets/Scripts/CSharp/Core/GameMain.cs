using System;
using UnityEngine;
using XLua;
using System.IO;
public class GameMain : MonoBehaviour
{
    private static GameMain _instance;

    private LuaEnv _luaEnv;

    private LuaBridge _luaBridge;

    // Keep Lua function references that can be released before closing the environment.
    private LuaFunction _onLuaUpdate;

    private LuaFunction _onLuaDestroy;

    private float _tickElapsed;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        
        DontDestroyOnLoad(gameObject);

        _luaEnv = new LuaEnv();
        _luaEnv.AddLoader(CustomLuaLoader);
        
    }

    private void Start()
    {
        _luaEnv.DoString("require('main')");  //执行main.lua，用自定义加载器找到.lua文件
        _onLuaUpdate = _luaEnv.Global.Get<LuaFunction>("OnLuaUpdate");
        _onLuaDestroy = _luaEnv.Global.Get<LuaFunction>("OnLuaDestroy");
        _luaBridge = GetComponent<LuaBridge>();
        if (_luaBridge == null)
        {
            Debug.LogError("GameMain 上缺少LuaBridge组件",this);
            return;
        }

        Action<string> onCSharpInput = _luaEnv.Global.Get<Action<string>>("OnCSharpInput");
        _luaBridge.BindInputCallback(onCSharpInput);

        Action<int, bool> onInteractTrigger = _luaEnv.Global.Get<Action<int, bool>>("OnInteractTrigger");
        _luaBridge.BindTriggerCallback(onInteractTrigger);

    }

    private void Update()
    {
        if (_luaEnv == null)
        {
            return;
        }
        
        _onLuaUpdate?.Action(Time.deltaTime);
        
        _tickElapsed += Time.unscaledDeltaTime;

        if (_tickElapsed >= 1f)
        {
            _luaEnv.Tick();  //每秒处理lua侧不再引用的C#对象将这些对象移出对象池
            _tickElapsed = 0f;
        }
    }
    private void OnApplicationQuit() => ShutdownLua();

    private void OnDestroy() => ShutdownLua();

    private void ShutdownLua()
    {
        if (_instance != this || _luaEnv == null)
        {
            return;
        }

        try
        {
            using (_onLuaUpdate)
            using (_onLuaDestroy)
            {
                _onLuaDestroy?.Call(Array.Empty<object>(), Type.EmptyTypes);
                //在lua侧释放，热更新函数改nil，移除回调
            }
        }
        finally
        {
            if (_luaBridge != null)
            {
                _luaBridge.ClearCallbacks();
            }

            _luaBridge = null;
            
            var luaEnv = _luaEnv;
            _luaEnv = null;
            _onLuaUpdate = null;
            _onLuaDestroy = null;
            _instance = null;

            luaEnv?.Dispose();
        }
    }
    
    //把lua文件转换成字节,自定义加载器。
    private byte[] CustomLuaLoader(ref string filepath)
    {
        string relativePath = filepath.Replace('.', '/') + ".lua";

        string patchPath = Path.Combine(Application.persistentDataPath, "LuaScripts", relativePath);

        if (File.Exists(patchPath))
        {
            return File.ReadAllBytes(patchPath);
        }
        
        string devPath = Path.Combine(Application.dataPath,"LuaScripts",relativePath);

        if (File.Exists(devPath))
        {
            return File.ReadAllBytes(devPath);
        }

        return null;
    }
    
    
}