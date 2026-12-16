using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using XLua;
using UnityEngine.UI;

namespace CSharp.Editor
{
    public static class XLuaConfig
    {

        [LuaCallCSharp] public static List<Type> LuaCallCSharp = new List<Type>()
        {
            typeof(GameObject),
            typeof(Transform),
            typeof(Vector3),
            typeof(Debug),
            typeof(PrimitiveType),
            typeof(LuaBridge),
            typeof(InteractTriggerProxy),
            typeof(UIReferenceCollector),
            typeof(Button),               // 新增
            typeof(Image),                // 新增
            typeof(Text),                 // 新增
            typeof(RectTransform),        // 新增
            typeof(LoopGridScrollRect),
            typeof(NetBridge),
        };


        [CSharpCallLua] public static List<Type> CSharpCallLua = new List<Type>()
        {
            typeof(Action),
            typeof(Action<float>),
            typeof(Action<int>),
            typeof(Action<string>),
            typeof(Action<int,bool>),
            typeof(UnityAction),
            typeof(Action<int, UIReferenceCollector>),
            typeof(Action<int,int>),
            typeof(Action<int, int, int>),
            typeof(Action<int, int, float>),
            typeof(Action<int, int, int, float>),
        };

    }
}