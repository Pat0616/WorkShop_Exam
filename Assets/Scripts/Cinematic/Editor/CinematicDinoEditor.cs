using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CinematicDino))]
[CanEditMultipleObjects]
public class CinematicDinoEditor : Editor
{
    private static readonly System.Type[] Order =
    {
        typeof(CinemaIdleState),
        typeof(CinemaRunTowardState),
        typeof(CinemaRunAwayState),
        typeof(CinemaWanderState),
        typeof(CinemaAttackState),
        typeof(CinemaWalkTowardState)
    };

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // ============ RADIO BUTTONS ============
        // Only show for single selection — no way to represent
        // "current state" across multiple dinos.
        if (targets.Length == 1)
        {
            var dino = (CinematicDino)target;

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Behavior (Radio)", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            for (int i = 0; i < Order.Length; i++)
            {
                string label = GetStateName(Order[i]);
                bool isCurrent = dino.CurrentStateName == label;
                bool clicked = EditorGUILayout.ToggleLeft(label, isCurrent);

                if (clicked && !isCurrent)
                {
                    Undo.RecordObject(dino, "Change Dino Behavior");
                    dino.SetBehaviorByIndex(i);
                    EditorUtility.SetDirty(dino);
                }
            }

            EditorGUILayout.EndVertical();
        }
        else
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.HelpBox(
                $"Editing {targets.Length} dinos. " +
                "Radio buttons are hidden — use the shortcuts below to apply behavior to ALL selected.",
                MessageType.Info);
        }

        // ============ DEFAULT FIELDS ============
        EditorGUILayout.Space(8);
        DrawDefaultInspector();

        // ============ SHORTCUTS (apply to ALL selected) ============
        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField(
            targets.Length > 1
                ? $"Shortcuts (apply to all {targets.Length})"
                : "Shortcuts",
            EditorStyles.boldLabel);

        // Row 1 — Cycle + Force Idle
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Cycle ▸"))
        {
            Undo.RecordObjects(targets, "Cycle Dino Behavior");
            foreach (var t in targets)
            {
                var d = (CinematicDino)t;
                d.CycleBehavior();
                EditorUtility.SetDirty(d);
            }
        }

        if (GUILayout.Button("Force Idle"))
        {
            Undo.RecordObjects(targets, "Force Idle");
            foreach (var t in targets)
            {
                var d = (CinematicDino)t;
                d.SetBehaviorByIndex(0);
                EditorUtility.SetDirty(d);
            }
        }

        EditorGUILayout.EndHorizontal();

        // Row 2 — Direct pick buttons (idempotent, great for multi-select)
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < Order.Length; i++)
        {
            string label = GetStateName(Order[i]);
            if (GUILayout.Button(label))
            {
                Undo.RecordObjects(targets, $"Set Behavior: {label}");
                foreach (var t in targets)
                {
                    var d = (CinematicDino)t;
                    d.SetBehaviorByIndex(i);
                    EditorUtility.SetDirty(d);
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        if (!Application.isPlaying)
            EditorGUILayout.HelpBox(
                "Radio buttons and shortcuts take effect during Play mode.\n" +
                "In Edit mode they only set the starting behavior.",
                MessageType.Info);

        serializedObject.ApplyModifiedProperties();
    }

    private static string GetStateName(System.Type t) =>
        t.Name.Replace("Cinema", "").Replace("State", "");
}