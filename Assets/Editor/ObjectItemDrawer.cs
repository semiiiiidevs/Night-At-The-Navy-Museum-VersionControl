using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(ObjectItem))]
public class ObjectItemDrawer: PropertyDrawer
{
    private float Spacing => EditorGUIUtility.standardVerticalSpacing;
    private float LineHeight => EditorGUIUtility.singleLineHeight;

    public override float GetPropertyHeight(
    SerializedProperty property,
    GUIContent label)
    {
        if (!property.isExpanded)
            return EditorGUIUtility.singleLineHeight;

        float height = EditorGUIUtility.singleLineHeight + Spacing;

        // Dialogue Type
        height += GetFieldHeight(property, "objectType");
        height += GetFieldHeight(property, "objectPrefab");

        OverworldObjectType type = GetOverworldObjectType(property);

        // Conditional ID fields
        switch (type)
        {
            case OverworldObjectType.Item:
                height += GetFieldHeight(property, "overworldSprite");
                height += GetFieldHeight(property, "iconSprite");
                height += GetFieldHeight(property, "objectDescription");
                break;

            case OverworldObjectType.NPC:
                height += GetHeaderHeight();
                break;
            case OverworldObjectType.Minigame:
                height += GetHeaderHeight();
                break;
        }

        // Lines and Updates
        height += GetFieldHeight(property, "objectID");
        height += GetFieldHeight(property, "objectName");
        height += GetFieldHeight(property, "objectLocation");
        height += GetFieldHeight(property, "objectCoordinates");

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
            DrawField(ref y, position, property, "objectType");
            DrawField(ref y, position, property, "objectPrefab");

            OverworldObjectType type = GetOverworldObjectType(property);

            // Conditional ID fields
            switch (type)
            {
                case OverworldObjectType.Item:
                    DrawField(ref y, position, property, "overworldSprite");
                    DrawField(ref y, position, property, "iconSprite");
                    DrawField(ref y, position, property, "objectDescription");
                    break;

                case OverworldObjectType.NPC:
                    break;

                case OverworldObjectType.Minigame:
                    break;
            }

            // Always visible
            DrawField(ref y, position, property, "objectID");
            DrawField(ref y, position, property, "objectName");
            DrawField(ref y, position, property, "objectLocation");
            DrawField(ref y, position, property, "objectCoordinates");
        }

        EditorGUI.EndProperty();
    }

    private OverworldObjectType GetOverworldObjectType(
        SerializedProperty property)
    {
        SerializedProperty typeProperty = property.FindPropertyRelative("objectType");

        if (typeProperty == null)
            return OverworldObjectType.Item;

        return (OverworldObjectType)typeProperty.enumValueIndex;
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

    private float GetHeaderHeight()
    {
        return LineHeight + Spacing * 2;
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
