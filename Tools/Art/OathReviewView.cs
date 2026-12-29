using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Agent-owned Editor preview only; never added to Assets or shipped.
public static class OathReviewView
{
    public static string Run()
    {
        var assembly=typeof(Editor).Assembly;
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
        var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        var sizes=singleton.GetProperty("instance").GetValue(null);
        var group=sizesType.GetMethod("GetGroup").Invoke(sizes,new object[]{0});
        var groupType=group.GetType();
        var sizeType=assembly.GetType("UnityEditor.GameViewSize");
        var kindType=assembly.GetType("UnityEditor.GameViewSizeType");
        var size=Activator.CreateInstance(sizeType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object[]{Enum.ToObject(kindType,1),1280,720,"Oath QA 1280x720"},null);
        groupType.GetMethod("AddCustomSize").Invoke(group,new[]{size});
        int index=(int)groupType.GetMethod("GetTotalCount").Invoke(group,null)-1;
        var type=assembly.GetType("UnityEditor.GameView");
        var window=EditorWindow.GetWindow(type);
        window.position=new Rect(100,100,1300,800);
        type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(window,index);
        window.Repaint();
        return "PASS: selected fixed 1280x720 Game View";
    }
}
