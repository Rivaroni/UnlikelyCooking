using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(SpriteData))]
public class SpriteDataDrawer : PropertyDrawer
{
    private bool showAll = true;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        Rect foldoutRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        showAll = EditorGUI.Foldout(foldoutRect, showAll, "Sprite Data", true);

        if (showAll)
        {
            EditorGUI.indentLevel++;

            SerializedProperty interactableType = property.FindPropertyRelative("interactableType");
            SerializedProperty defaultSprite = property.FindPropertyRelative("defaultSprite");
            SerializedProperty defaultSpriteOutline = property.FindPropertyRelative("defaultSpriteOutline");
            SerializedProperty canCook = property.FindPropertyRelative("canCook");
            SerializedProperty cookedSprite = property.FindPropertyRelative("cookedSprite");
            SerializedProperty cookedSpriteOutline = property.FindPropertyRelative("cookedSpriteOutline");
            SerializedProperty burnedSprite = property.FindPropertyRelative("burnedSprite");
            SerializedProperty burnedSpriteOutline = property.FindPropertyRelative("burnedSpriteOutline");
            SerializedProperty canFlip = property.FindPropertyRelative("canFlip");
            SerializedProperty flippedRawSprite = property.FindPropertyRelative("flippedRawSprite");
            SerializedProperty flippedRawSpriteOutline = property.FindPropertyRelative("flippedRawSpriteOutline");
            SerializedProperty flippedCookedSprite = property.FindPropertyRelative("flippedCookedSprite");
            SerializedProperty flippedCookedSpriteOutline = property.FindPropertyRelative("flippedCookedSpriteOutline");
            SerializedProperty flippedBurnedSprite = property.FindPropertyRelative("flippedBurnedSprite");
            SerializedProperty flippedBurnedSpriteOutline = property.FindPropertyRelative("flippedBurnedSpriteOutline");
            SerializedProperty canOpen = property.FindPropertyRelative("canOpen");
            SerializedProperty cutSprite = property.FindPropertyRelative("cutSprite");
            SerializedProperty cutSpriteOutline = property.FindPropertyRelative("cutSpriteOutline");
            SerializedProperty emptySprite = property.FindPropertyRelative("emptySprite");
            SerializedProperty usingToolSprite = property.FindPropertyRelative("usingToolSprite");
            SerializedProperty isContainer = property.FindPropertyRelative("isContainer");
            SerializedProperty stages = property.FindPropertyRelative("stages");

            EditorGUILayout.PropertyField(interactableType);


            InteractableType interactType = (InteractableType)interactableType.enumValueIndex;

            EditorGUILayout.PropertyField(defaultSprite);
            EditorGUILayout.PropertyField(defaultSpriteOutline);

            if(interactType == InteractableType.Ingredient || interactType == InteractableType.Packet)
            {
                EditorGUILayout.PropertyField(canCook);
                if (canCook.boolValue)
                {
                    EditorGUILayout.PropertyField(cookedSprite);
                    EditorGUILayout.PropertyField(cookedSpriteOutline);
                    EditorGUILayout.PropertyField(burnedSprite);
                    EditorGUILayout.PropertyField(burnedSpriteOutline);
                }

                EditorGUILayout.PropertyField(canFlip);
                if (canFlip.boolValue)
                {
                    EditorGUILayout.PropertyField(flippedRawSprite);
                    EditorGUILayout.PropertyField(flippedRawSpriteOutline);

                    if(canCook.boolValue)
                    {
                        EditorGUILayout.PropertyField(flippedCookedSprite);
                        EditorGUILayout.PropertyField(flippedCookedSpriteOutline);
                        EditorGUILayout.PropertyField(flippedBurnedSprite);
                        EditorGUILayout.PropertyField(flippedBurnedSpriteOutline);
                    }
                }
            }

            if(interactType == InteractableType.Packet)
            {
                EditorGUILayout.PropertyField(canOpen);
                if (canOpen.boolValue)
                {
                    EditorGUILayout.PropertyField(cutSprite);
                    EditorGUILayout.PropertyField(cutSpriteOutline);
                    EditorGUILayout.PropertyField(emptySprite);
                }
            }

            if(interactType == InteractableType.Tool)
            {
                EditorGUILayout.PropertyField(usingToolSprite);
            }

            if (interactType == InteractableType.Container)
            {
                EditorGUILayout.PropertyField(stages, true);
            }

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }
}
