using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(DialogueItem))]
public class DialogueItemDrawer : PropertyDrawer
{
    private float Spacing => EditorGUIUtility.standardVerticalSpacing;

    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
        if (!property.isExpanded)
            return EditorGUIUtility.singleLineHeight;

        float height = EditorGUIUtility.singleLineHeight + Spacing;

        // Dialogue Type
        height += GetFieldHeight(property, "dialogueType");

        DialogueType type = GetDialogueType(property);

        // Conditional ID fields
        switch (type)
        {
            case DialogueType.Room:
                height += GetFieldHeight(property, "roomID");
                break;

            case DialogueType.Item:
                height += GetFieldHeight(property, "objectID");
                break;

            case DialogueType.Quiz:
                height += GetFieldHeight(property, "objectID");
                break;
            case DialogueType.Minigame:
                height += GetFieldHeight(property, "objectID");
                break;
        }

        // Lines and Updates
        height += GetFieldHeight(property, "lines");
        height += GetFieldHeight(property, "updates");

        return height;
    }

    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float y = position.y;
        float lineHeight = EditorGUIUtility.singleLineHeight;

        // Foldout
        Rect foldoutRect = new Rect(
            position.x,
            y,
            position.width,
            lineHeight
        );

        property.isExpanded = EditorGUI.Foldout(
            foldoutRect,
            property.isExpanded,
            label,
            true
        );

        y += lineHeight + Spacing;

        if (property.isExpanded)
        {
            // Dialogue Type
            DrawField(ref y, position, property, "dialogueType");

            DialogueType type = GetDialogueType(property);

            // Conditional ID fields
            switch (type)
            {
                case DialogueType.Room:
                    DrawField(ref y, position, property, "roomID");
                    break;

                case DialogueType.Item:
                    DrawField(ref y, position, property, "objectID");
                    break;

                case DialogueType.Quiz:
                    DrawField(ref y, position, property, "objectID");
                    break;

                case DialogueType.Minigame:
                    DrawField(ref y, position, property, "objectID");
                    break;
            }

            // Always visible
            DrawField(ref y, position, property, "lines");
            DrawField(ref y, position, property, "updates");
        }

        EditorGUI.EndProperty();
    }

    private DialogueType GetDialogueType(
        SerializedProperty property)
    {
        SerializedProperty typeProperty =
            property.FindPropertyRelative("dialogueType");

        if (typeProperty == null)
            return DialogueType.Room;

        return (DialogueType)typeProperty.enumValueIndex;
    }

    private float GetFieldHeight(
        SerializedProperty property,
        string fieldName)
    {
        SerializedProperty field =
            property.FindPropertyRelative(fieldName);

        if (field == null)
            return 0f;

        return EditorGUI.GetPropertyHeight(field, true) + Spacing;
    }

    private void DrawField(
        ref float y,
        Rect position,
        SerializedProperty property,
        string fieldName)
    {
        SerializedProperty field =
            property.FindPropertyRelative(fieldName);

        if (field == null)
            return;

        float height = EditorGUI.GetPropertyHeight(field, true);

        Rect rect = new Rect(
            position.x,
            y,
            position.width,
            height
        );

        EditorGUI.PropertyField(rect, field, true);

        y += height + Spacing;
    }
}
