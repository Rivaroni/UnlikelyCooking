using System;
using System.Collections.Generic;
using UnityEngine;

// This class just gets the interactive objects for the quest and sets them to an enum value because i was using hardcoded strings before and this is the best shit i came up with :/
public class InteractiveObjectHandler : MonoBehaviour
{
    public static InteractiveObjectHandler Instance { get; private set; }

    [System.Serializable]
    public class ObjectTypeMapping
    {
        public InteractiveObjectType objectType;
        public GameObject gameObject;
    }

    [SerializeField] 
    private List<ObjectTypeMapping> objectMappings = new List<ObjectTypeMapping>();

    private Dictionary<InteractiveObjectType, GameObject> objectTypeLookup = new Dictionary<InteractiveObjectType, GameObject>();
    private Dictionary<GameObject, InteractiveObjectType> objectToTypeLookup = new Dictionary<GameObject, InteractiveObjectType>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // creates a lookup for gameobject to enum value so its easier to set in quests creation
        foreach (var mapping in objectMappings)
        {
            if (mapping.gameObject != null)
            {
                objectTypeLookup[mapping.objectType] = mapping.gameObject;
                objectToTypeLookup[mapping.gameObject] = mapping.objectType;
            }
        }
    }

    public GameObject GetObjectByType(InteractiveObjectType type)
    {
        if (objectTypeLookup.TryGetValue(type, out GameObject obj))
        {
            return obj;
        }
        
        return null;
    }

    public InteractiveObjectType GetObjectByName(string name)
    {
        foreach (var mapping in objectMappings)
        {
            if (mapping.gameObject.name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return mapping.objectType;
            }
        }
        
        return InteractiveObjectType.None;
    }

    public InteractiveObjectType GetObjectType(GameObject obj)
    {
        if (objectToTypeLookup.TryGetValue(obj, out InteractiveObjectType type))
        {
            return type;
        }
        
        return InteractiveObjectType.None;
    }

    public void SetObjectToEnableInteraction(InteractiveObjectType type, bool enable)
    {
        Ingredient ingredient = GetObjectByType(type)?.GetComponent<Ingredient>();
        if (ingredient != null)
        {
            ingredient.EnableInteractions(enable);
        }
    }
}