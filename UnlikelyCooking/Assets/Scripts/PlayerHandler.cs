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

    private Ingredient heldIngredient;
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

        CheckForHover(mouseWorldPos);

        if (Input.GetMouseButtonDown(0))
        {
            HandleInteraction(mouseWorldPos);
        }
    }

    private void HandleInteraction(Vector3 position)
    {
        if (heldIngredient != null)
        {
            heldIngredient.OnInteractionEnd();
            heldIngredient = null;
            return;
        }

        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 0.1f, interactableLayer);
        if (hit.collider != null)
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null && interactable.CanInteract(currentTool))
            {
                if (interactable.Type == InteractableType.Ingredient)
                {
                    heldIngredient = hit.collider.GetComponent<Ingredient>();
                    interactable.OnInteract();
                }
            }
        }
    }

    private void CheckForHover(Vector3 position)
    {
        if (heldIngredient != null) return;

        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 0.1f, interactableLayer);
        if (hit.collider != null)
        {
            InteractableHandler hitInteractable = hit.collider.GetComponent<InteractableHandler>();
            if (hitInteractable != null)
            {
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
            currentHoveredObject.OnHoverExit();
            currentHoveredObject = null;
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