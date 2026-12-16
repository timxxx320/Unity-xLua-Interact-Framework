#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using XLua;
using System.Collections.Generic;


namespace XLua.CSObjectWrap
{
    using Utils = XLua.Utils;
    public class LuaBridgeWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(LuaBridge);
			Utils.BeginObjectRegister(type, L, translator, 0, 5, 7, 7);
			
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindTriggerCallback", _m_BindTriggerCallback);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindInputCallback", _m_BindInputCallback);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearCallbacks", _m_ClearCallbacks);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpdateWorldPromptPos", _m_UpdateWorldPromptPos);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPromptText", _m_SetPromptText);
			
			
			Utils.RegisterFunc(L, Utils.GETTER_IDX, "hudCanvasRect", _g_get_hudCanvasRect);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "interactPromptRect", _g_get_interactPromptRect);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "interactPromptText", _g_get_interactPromptText);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "uiNormalLayer", _g_get_uiNormalLayer);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "uiPopupLayer", _g_get_uiPopupLayer);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "uiTipsLayer", _g_get_uiTipsLayer);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "bagRedDotObj", _g_get_bagRedDotObj);
            
			Utils.RegisterFunc(L, Utils.SETTER_IDX, "hudCanvasRect", _s_set_hudCanvasRect);
            Utils.RegisterFunc(L, Utils.SETTER_IDX, "interactPromptRect", _s_set_interactPromptRect);
            Utils.RegisterFunc(L, Utils.SETTER_IDX, "interactPromptText", _s_set_interactPromptText);
            Utils.RegisterFunc(L, Utils.SETTER_IDX, "uiNormalLayer", _s_set_uiNormalLayer);
            Utils.RegisterFunc(L, Utils.SETTER_IDX, "uiPopupLayer", _s_set_uiPopupLayer);
            Utils.RegisterFunc(L, Utils.SETTER_IDX, "uiTipsLayer", _s_set_uiTipsLayer);
            Utils.RegisterFunc(L, Utils.SETTER_IDX, "bagRedDotObj", _s_set_bagRedDotObj);
            
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 12, 1, 0);
			Utils.RegisterFunc(L, Utils.CLS_IDX, "RegisterInteractProxy", _m_RegisterInteractProxy_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "UnregisterInteractProxy", _m_UnregisterInteractProxy_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetInteractProxyCount", _m_GetInteractProxyCount_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetInteractProxyAt", _m_GetInteractProxyAt_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "NotifyInteractTrigger", _m_NotifyInteractTrigger_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetPosition", _m_SetPosition_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetPosition", _m_GetPosition_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetDistanceSqr", _m_GetDistanceSqr_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetCursorMode", _m_SetCursorMode_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "InstantiateUI", _m_InstantiateUI_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetImageSprite", _m_SetImageSprite_xlua_st_);
            
			
            
			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Instance", _g_get_Instance);
            
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            
			try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
				if(LuaAPI.lua_gettop(L) == 1)
				{
					
					var gen_ret = new LuaBridge();
					translator.Push(L, gen_ret);
                    
					return 1;
				}
				
			}
			catch(System.Exception gen_e) {
				return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
			}
            return LuaAPI.luaL_error(L, "invalid arguments to LuaBridge constructor!");
            
        }
        
		
        
		
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RegisterInteractProxy_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    InteractTriggerProxy _proxy = (InteractTriggerProxy)translator.GetObject(L, 1, typeof(InteractTriggerProxy));
                    
                    LuaBridge.RegisterInteractProxy( _proxy );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UnregisterInteractProxy_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    InteractTriggerProxy _proxy = (InteractTriggerProxy)translator.GetObject(L, 1, typeof(InteractTriggerProxy));
                    
                    LuaBridge.UnregisterInteractProxy( _proxy );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetInteractProxyCount_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                        var gen_ret = LuaBridge.GetInteractProxyCount(  );
                        LuaAPI.xlua_pushinteger(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetInteractProxyAt_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    int _index = LuaAPI.xlua_tointeger(L, 1);
                    
                        var gen_ret = LuaBridge.GetInteractProxyAt( _index );
                        translator.Push(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindTriggerCallback(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    System.Action<int, bool> _onTrigger = translator.GetDelegate<System.Action<int, bool>>(L, 2);
                    
                    gen_to_be_invoked.BindTriggerCallback( _onTrigger );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_NotifyInteractTrigger_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    bool _isEnter = LuaAPI.lua_toboolean(L, 2);
                    
                    LuaBridge.NotifyInteractTrigger( _entityId, _isEnter );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindInputCallback(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    System.Action<string> _onInput = translator.GetDelegate<System.Action<string>>(L, 2);
                    
                    gen_to_be_invoked.BindInputCallback( _onInput );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearCallbacks(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    
                    gen_to_be_invoked.ClearCallbacks(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPosition_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    UnityEngine.Transform _t = (UnityEngine.Transform)translator.GetObject(L, 1, typeof(UnityEngine.Transform));
                    float _x = (float)LuaAPI.lua_tonumber(L, 2);
                    float _y = (float)LuaAPI.lua_tonumber(L, 3);
                    float _z = (float)LuaAPI.lua_tonumber(L, 4);
                    
                    LuaBridge.SetPosition( _t, _x, _y, _z );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetPosition_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    UnityEngine.Transform _t = (UnityEngine.Transform)translator.GetObject(L, 1, typeof(UnityEngine.Transform));
                    float _x;
                    float _y;
                    float _z;
                    
                    LuaBridge.GetPosition( _t, out _x, out _y, out _z );
                    LuaAPI.lua_pushnumber(L, _x);
                        
                    LuaAPI.lua_pushnumber(L, _y);
                        
                    LuaAPI.lua_pushnumber(L, _z);
                        
                    
                    
                    
                    return 3;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetDistanceSqr_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    UnityEngine.Transform _a = (UnityEngine.Transform)translator.GetObject(L, 1, typeof(UnityEngine.Transform));
                    UnityEngine.Transform _b = (UnityEngine.Transform)translator.GetObject(L, 2, typeof(UnityEngine.Transform));
                    
                        var gen_ret = LuaBridge.GetDistanceSqr( _a, _b );
                        LuaAPI.lua_pushnumber(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpdateWorldPromptPos(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    UnityEngine.Transform _target = (UnityEngine.Transform)translator.GetObject(L, 2, typeof(UnityEngine.Transform));
                    float _offsetY = (float)LuaAPI.lua_tonumber(L, 3);
                    UnityEngine.RectTransform _canvasRect = (UnityEngine.RectTransform)translator.GetObject(L, 4, typeof(UnityEngine.RectTransform));
                    UnityEngine.RectTransform _promptRect = (UnityEngine.RectTransform)translator.GetObject(L, 5, typeof(UnityEngine.RectTransform));
                    
                        var gen_ret = gen_to_be_invoked.UpdateWorldPromptPos( _target, _offsetY, _canvasRect, _promptRect );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPromptText(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    UnityEngine.Component _textComp = (UnityEngine.Component)translator.GetObject(L, 2, typeof(UnityEngine.Component));
                    string _content = LuaAPI.lua_tostring(L, 3);
                    
                    gen_to_be_invoked.SetPromptText( _textComp, _content );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetCursorMode_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    bool _uiMode = LuaAPI.lua_toboolean(L, 1);
                    
                    LuaBridge.SetCursorMode( _uiMode );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_InstantiateUI_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    string _resPath = LuaAPI.lua_tostring(L, 1);
                    UnityEngine.Transform _parent = (UnityEngine.Transform)translator.GetObject(L, 2, typeof(UnityEngine.Transform));
                    
                        var gen_ret = LuaBridge.InstantiateUI( _resPath, _parent );
                        translator.Push(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetImageSprite_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    UnityEngine.UI.Image _img = (UnityEngine.UI.Image)translator.GetObject(L, 1, typeof(UnityEngine.UI.Image));
                    string _iconName = LuaAPI.lua_tostring(L, 2);
                    
                    LuaBridge.SetImageSprite( _img, _iconName );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Instance(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, LuaBridge.Instance);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_hudCanvasRect(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.hudCanvasRect);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_interactPromptRect(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.interactPromptRect);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_interactPromptText(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.interactPromptText);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_uiNormalLayer(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.uiNormalLayer);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_uiPopupLayer(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.uiPopupLayer);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_uiTipsLayer(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.uiTipsLayer);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_bagRedDotObj(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.bagRedDotObj);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_hudCanvasRect(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.hudCanvasRect = (UnityEngine.RectTransform)translator.GetObject(L, 2, typeof(UnityEngine.RectTransform));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_interactPromptRect(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.interactPromptRect = (UnityEngine.RectTransform)translator.GetObject(L, 2, typeof(UnityEngine.RectTransform));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_interactPromptText(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.interactPromptText = (UnityEngine.UI.Text)translator.GetObject(L, 2, typeof(UnityEngine.UI.Text));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_uiNormalLayer(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.uiNormalLayer = (UnityEngine.Transform)translator.GetObject(L, 2, typeof(UnityEngine.Transform));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_uiPopupLayer(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.uiPopupLayer = (UnityEngine.Transform)translator.GetObject(L, 2, typeof(UnityEngine.Transform));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_uiTipsLayer(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.uiTipsLayer = (UnityEngine.Transform)translator.GetObject(L, 2, typeof(UnityEngine.Transform));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_bagRedDotObj(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                LuaBridge gen_to_be_invoked = (LuaBridge)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.bagRedDotObj = (UnityEngine.GameObject)translator.GetObject(L, 2, typeof(UnityEngine.GameObject));
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
		
		
		
		
    }
}
