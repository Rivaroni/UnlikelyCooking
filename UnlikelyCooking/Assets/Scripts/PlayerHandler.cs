using UnityEngine;

public enum ToolType
{
    Hand,
    Knife,
    Scissors
}

public class PlayerHandler : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float screenPadding = 0.75f;
    private Vector2 screenBounds;

    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask containerLayer;

    private Ingredient heldIngredient;
    private Tool heldTool;
    private ToolType currentTool = ToolType.Hand;

    private InteractableHandler currentHoveredObject;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));

    }

    private void Update()
    {
        Vector3 mouseWorldPos = MousePosition();


        if (heldIngredient != null)
        {
            heldIngredient.transform.position = mouseWorldPos;
        }
        else if (heldTool != null)
        {
            heldTool.transform.position = mouseWorldPos;
        }


        CheckForHover(mouseWorldPos);

        if (Input.GetMouseButtonDown(0))
        {
            HandleInteraction(mouseWorldPos);
        }
    }

    private void HandleInteraction(Vector3 position)
    {
        // Ingrediant Drop Interaction
        if (heldIngredient != null)
        {
            RaycastHit2D hitInfo = Physics2D.Raycast(position, Vector2.zero, 0.1f, containerLayer);
            if (hitInfo.collider != null)
            {
                Container container = hitInfo.collider.GetComponent<Container>();
                if (container != null)
                {
                    container.AddIngredient(heldIngredient);
                    heldIngredient.OnInteractionEnd(currentTool);
                    heldIngredient = null;
                    return;
                }
            }
            if (heldIngredient.GetContainer() != null)
            {
                heldIngredient.transform.SetParent(null);
            }
            heldIngredient.OnInteractionEnd(currentTool);
            heldIngredient = null;
            return;
        }

        // Can check here if we hit an ingredient and then see if the ingredient cant be cut or whatever
        IInteractable interactable = DetectInteractable(position);
        if (heldTool != null && interactable != null)
        {
            if(interactable != null)
            {
                if(interactable.CanInteract(currentTool))
                {
                    interactable.OnInteract(currentTool);
                }else
                {
                    // Some type of player feedback
                }
            }else
            {
                heldTool.OnInteractionEnd(currentTool);
                heldTool = null;
                currentTool = ToolType.Hand;
                Debug.Log("Dropped tool current tool: " + currentTool);
            }
            return;
        }

        HandInteractCheck(position);
    }

    private void HandInteractCheck(Vector3 position)
    {
        IInteractable interactable = DetectInteractable(position);
        if (interactable != null && interactable.CanInteract(currentTool))
        {
            if (interactable.Type == InteractableType.Ingredient)
            {
                heldIngredient = interactable.GetObject().GetComponent<Ingredient>();
                interactable.OnInteract(currentTool);
            }

            if (interactable.Type == InteractableType.Tool)
            {
                heldTool = interactable.GetObject().GetComponent<Tool>();
                currentTool = heldTool.GetToolType();
                interactable.OnInteract(currentTool);
                Debug.Log("Current tool: " + currentTool);
            }
        }
    }

    private IInteractable DetectInteractable(Vector3 position)
    {
        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 0.1f, interactableLayer);
        if (hit.collider != null)
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            return interactable;
        }

        return null;
    }

    private void CheckForHover(Vector3 position)
    {
        if (heldIngredient != null || heldTool != null)
            return;

        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 0.1f, interactableLayer);
        if (hit.collider != null)
        {
            InteractableHandler hitInteractable = hit.collider.GetComponent<InteractableHandler>();
            if (hitInteractable != null)
            {
                Ingredient ingredient = hitInteractable as Ingredient;
                if (ingredient != null && ingredient.IsBeingDropped())
                {
                    return;
                }

                if (currentHoveredObject != hitInteractable)
                {
                    if (currentHoveredObject != null)
                    {
                        currentHoveredObject.OnHoverExit();
                    }
                    currentHoveredObject = hitInteractable;
                    currentHoveredObject.OnHoverEnter();
                }
            }
        }
        else if (currentHoveredObject != null)
        {
            Ingredient ingredient = currentHoveredObject as Ingredient;
            if (ingredient == null || !ingredient.IsBeingDropped())
            {
                currentHoveredObject.OnHoverExit();
                currentHoveredObject = null;
            }
        }
    }

    private Vector3 MousePosition()
    {
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        mouseWorldPos.x = Mathf.Clamp(mouseWorldPos.x, -screenBounds.x + screenPadding, screenBounds.x - screenPadding);
        mouseWorldPos.y = Mathf.Clamp(mouseWorldPos.y, -screenBounds.y + screenPadding, screenBounds.y - screenPadding);
        return mouseWorldPos;
    }
}