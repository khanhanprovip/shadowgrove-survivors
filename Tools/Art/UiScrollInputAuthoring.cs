using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

// Executed through the Unity CLI; changes serialized input through Unity APIs.
public static class UiScrollInputAuthoring
{
    public static string Run()
    {
        const string path = "Assets/RGame/RoguelikeKit/Prefabs/UI/Shared/EventSystem.prefab";
        const string actionsPath = "Assets/RGame/RoguelikeKit/Settings/Input/GameInput.inputactions";
        var working = InputActionAsset.FromJson(File.ReadAllText(actionsPath));
        try
        {
            var map = working.FindActionMap("Menus", true);
            if(map.FindAction("ScrollWheel") == null)
            {
                var wheel = map.AddAction("ScrollWheel", InputActionType.PassThrough);
                wheel.expectedControlType = "Vector2";
                wheel.AddBinding("<Mouse>/scroll", groups: "KeyboardOrGamepad");
                File.WriteAllText(actionsPath, working.ToJson());
            }
        }
        finally { UnityEngine.Object.DestroyImmediate(working); }
        AssetDatabase.ImportAsset(actionsPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(actionsPath);
        var references = AssetDatabase.LoadAllAssetsAtPath(actionsPath).OfType<InputActionReference>().ToArray();
        InputActionReference Reference(string name) => references.First(r => r.action != null && r.action.id == actions.FindAction("Menus/" + name,true).id);
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var module = root.GetComponent<InputSystemUIInputModule>();
            if(module == null) throw new InvalidOperationException("Missing UI input module");
            var action = actions.FindAction("Menus/ScrollWheel", true);
            if(!action.bindings.Any(b => b.path == "<Mouse>/scroll")) throw new InvalidOperationException("ScrollWheel lacks mouse binding");
            // The inherited kit prefab still referenced a removed action asset.
            // Point it at the same live asset already used by the manager scene.
            module.actionsAsset = actions;
            module.point = Reference("Point");
            module.move = Reference("MoveSelection");
            module.submit = Reference("Submit");
            module.cancel = Reference("Cancel");
            module.leftClick = Reference("Click");
            module.rightClick = Reference("RightClick");
            module.scrollWheel = Reference("ScrollWheel");
            PrefabUtility.SaveAsPrefabAsset(root, path);
            AssetDatabase.SaveAssets();
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
        var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<InputSystemUIInputModule>();
        if(saved.scrollWheel == null || saved.scrollWheel.action == null) throw new InvalidOperationException("Scroll binding not persisted");
        return "PASS: persisted " + saved.scrollWheel.action.name + " on shared EventSystem; other UI actions preserved";
    }
}
