using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(DialogueUpdates))]
public class DialogueUpdatesDrawer: PropertyDrawer
{
    private float Spacing => EditorGUIUtility.standardVerticalSpacing;
    private float LineHeight => EditorGUIUtility.singleLineHeight;

    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
        // Collapsed element
        if (!property.isExpanded)
            return LineHeight;

        float height = LineHeight + Spacing;

        // General fields
        height += GetFieldHeight(property, "lineNumber");
        height += GetFieldHeight(property, "header");

        DialogueType type = GetDialogueType(property);

        // Type-specific section
        switch (type)
        {
            case DialogueType.Room:
                height += GetHeaderHeight();
                // Add Room fields here
                break;

            case DialogueType.Item:
                height += GetHeaderHeight();
                // Add Item fields here
                break;

            case DialogueType.Quiz:
                height += GetHeaderHeight();
                height += GetFieldHeight(property, "enterQuiz");
                height += GetFieldHeight(property, "quizCheckpoint");
                height += GetFieldHeight(property, "returnToQuiz");
                height += GetFieldHeight(property, "inQuiz");
                height += GetFieldHeight(property, "quizID");
                height += GetFieldHeight(property, "nextQuestionLine");
                height += GetFieldHeight(property, "quizCompleteLine");
                break;

            case DialogueType.Minigame:
                height += GetHeaderHeight();
                height += GetFieldHeight(property, "enterMinigame");
                height += GetFieldHeight(property, "minigameCheckpoint");
                height += GetFieldHeight(property, "returnToMinigame");
                height += GetFieldHeight(property, "inMinigame");
                height += GetFieldHeight(property, "minigameID");
                height += GetFieldHeight(property, "minigameCompleteLine");
                break;
        }

        // Images section
        height += GetHeaderHeight();
        height += GetFieldHeight(property, "sprites");
        height += GetFieldHeight(property, "spriteL");
        height += GetFieldHeight(property, "spriteR");
        height += GetFieldHeight(property, "spriteC");

        return height;
    }

    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float y = position.y;

        // Foldout
        Rect foldoutRect = new Rect(
            position.x,
            y,
            position.width,
            LineHeight
        );

        property.isExpanded = EditorGUI.Foldout(
            foldoutRect,
            property.isExpanded,
            label,
            true
        );

        y += LineHeight + Spacing;

        if (property.isExpanded)
        {
            // General fields
            DrawField(ref y, position, property, "lineNumber");
            DrawField(ref y, position, property, "header");

            DialogueType type = GetDialogueType(property);

            // Type-specific fields
            switch (type)
            {
                case DialogueType.Room:
                    DrawHeader(ref y, position, "Room");
                    // Add Room fields here
                    break;

                case DialogueType.Item:
                    DrawHeader(ref y, position, "Item");
                    // Add Item fields here
                    break;

                case DialogueType.Quiz:
                    DrawHeader(ref y, position, "Quiz");

                    DrawField(ref y, position, property, "enterQuiz");
                    DrawField(ref y, position, property, "quizCheckpoint");
                    DrawField(ref y, position, property, "returnToQuiz");
                    DrawField(ref y, position, property, "inQuiz");
                    DrawField(ref y, position, property, "quizID");
                    DrawField(ref y, position, property, "nextQuestionLine");
                    DrawField(ref y, position, property, "quizCompleteLine");
                    break;

                case DialogueType.Minigame:
                    DrawHeader(ref y, position, "Minigame");

                    DrawField(ref y, position, property, "enterMinigame");
                    DrawField(ref y, position, property, "minigameCheckpoint");
                    DrawField(ref y, position, property, "returnToMinigame");
                    DrawField(ref y, position, property, "inMinigame");
                    DrawField(ref y, position, property, "minigameID");
                    DrawField(ref y, position, property, "minigameCompleteLine");
                    break;
            }

            // Images
            DrawHeader(ref y, position, "Images");

            DrawField(ref y, position, property, "sprites");
            DrawField(ref y, position, property, "spriteL");
            DrawField(ref y, position, property, "spriteR");
            DrawField(ref y, position, property, "spriteC");
        }

        EditorGUI.EndProperty();
    }

    private DialogueType GetDialogueType(
        SerializedProperty property)
    {
        string path = property.propertyPath;

        int updatesIndex = path.LastIndexOf(".updates");

        if (updatesIndex < 0)
            return DialogueType.Room;

        string parentPath = path.Substring(0, updatesIndex);

        SerializedProperty parentProperty =
            property.serializedObject.FindProperty(parentPath);

        if (parentProperty == null)
            return DialogueType.Room;

        SerializedProperty typeProperty =
            parentProperty.FindPropertyRelative("dialogueType");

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

    private void DrawHeader(
        ref float y,
        Rect position,
        string header)
    {
        y += Spacing;

        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };

        float headerHeight = 20f;

        Rect rect = new Rect(
            position.x,
            y,
            position.width,
            headerHeight
        );

        EditorGUI.LabelField(
            rect,
            header,
            headerStyle
        );

        y += headerHeight + Spacing;
    }
}
