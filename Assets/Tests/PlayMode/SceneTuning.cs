using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A list of changes to the numbers of a level, for one experiment. For example: the hope lost per minute is 5.
/// The changes are made on the objects of the loaded scene, in the same fields the Inspector shows,
/// right after the scene is loaded and before the first frame. The scene file and the level assets are not changed,
/// and the game code does not know about it.
/// </summary>
public class SceneTuning
{
    /// <summary>The label of a run that changes no number.</summary>
    public const string DefaultLabel = "default";

    // The names of the fields in the game's scripts that hold the guard's waiting times and the number of his waiting stop.
    private const string SecondsAtPointsField = "secondsAtPoints";
    private const string WaitingPointField = "waitingPoint";

    // The names of the two changes that are not one field, as the results table shows them.
    private const string CellCheckWaitLabel = "cellCheckWait";
    private const string CameraConeLabel = "cameraCone";

    private readonly List<Action> changes = new List<Action>();

    /// <summary>A short name of the changes, for the results table. For example "hopeLostPerMinute=5".</summary>
    public string Label { get; private set; } = DefaultLabel;

    /// <summary>Sets a number field of every component of this kind in the scene. The field name is the one in the script.</summary>
    public SceneTuning Set<T>(string field, float value) where T : Component
    {
        changes.Add(() =>
        {
            foreach (T component in UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                SetNumber(component, field, value);
            }
        });
        AddToLabel(field, value);
        return this;
    }

    /// <summary>Sets how long the guard who checks the cell waits in the guards' room between two checks, in seconds.</summary>
    public SceneTuning SetCellCheckWait(float seconds)
    {
        changes.Add(() =>
        {
            foreach (CellCheck check in UnityEngine.Object.FindObjectsByType<CellCheck>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                SetArrayNumber(check.GetComponent<GuardWalk>(), SecondsAtPointsField, ReadWholeNumber(check, WaitingPointField), seconds);
            }
        });
        AddToLabel(CellCheckWaitLabel, seconds);
        return this;
    }

    /// <summary>Sets the width of the cone of every security camera, in degrees. The cone is the camera's light.</summary>
    public SceneTuning SetCameraCone(float degrees)
    {
        changes.Add(() =>
        {
            foreach (CameraSweep camera in UnityEngine.Object.FindObjectsByType<CameraSweep>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                camera.GetComponentInChildren<Light>(true).spotAngle = degrees;
            }
        });
        AddToLabel(CameraConeLabel, degrees);
        return this;
    }

    /// <summary>Makes all the changes on the scene that is loaded now.</summary>
    public void Apply()
    {
        foreach (Action change in changes)
        {
            change();
        }
    }

    private void AddToLabel(string field, float value)
    {
        string part = field + "=" + value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Label = changes.Count == 1 ? part : Label + " " + part;
    }

    private static void SetNumber(Component component, string field, float value)
    {
#if UNITY_EDITOR
        var fields = new UnityEditor.SerializedObject(component);
        SetProperty(Find(fields, field), value);
        fields.ApplyModifiedPropertiesWithoutUndo();
#endif
    }

    private static void SetArrayNumber(Component component, string field, int index, float value)
    {
#if UNITY_EDITOR
        var fields = new UnityEditor.SerializedObject(component);
        SetProperty(Find(fields, field).GetArrayElementAtIndex(index), value);
        fields.ApplyModifiedPropertiesWithoutUndo();
#endif
    }

    private static int ReadWholeNumber(Component component, string field)
    {
#if UNITY_EDITOR
        return Find(new UnityEditor.SerializedObject(component), field).intValue;
#else
        return 0;
#endif
    }

#if UNITY_EDITOR
    private static UnityEditor.SerializedProperty Find(UnityEditor.SerializedObject fields, string field)
    {
        UnityEditor.SerializedProperty property = fields.FindProperty(field);
        if (property == null)
        {
            throw new ArgumentException(fields.targetObject.GetType().Name + " has no field named " + field);
        }
        return property;
    }

    private static void SetProperty(UnityEditor.SerializedProperty property, float value)
    {
        if (property.propertyType == UnityEditor.SerializedPropertyType.Integer)
        {
            property.intValue = Mathf.RoundToInt(value);
        }
        else
        {
            property.floatValue = value;
        }
    }
#endif
}
