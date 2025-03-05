using UnityEngine;

[RequireComponent(typeof(UIChecker))]
public class PlayerHandler : MonoBehaviour
{
    public bool canInteractWithStuff;
    [SerializeField] private MotionRecognition motionDetector;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float screenPadding = 0.75f;
    private Vector2 screenBounds;

    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask containerLayer;

    private UIChecker uiChecker;
    private InteractableHandler heldInteractable;
    private Ingredient heldIngredient;
    private Tool heldTool;
    private ToolType currentTool = ToolType.Hand;

    private InteractableHandler currentHoveredObject;
    private float dropTimer;

    private MixingBowl currentMixingBowl;
    private bool isPerformingMixing = false;
    private bool samePickup;

    // Added for SwipeHandler
    private SwipeHandler currentSwipeHandler;
    private bool isPerformingFolding = false;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        uiChecker = GetComponent<UIChecker>();
    }

    private void Update()
    {
        if (!canInteractWithStuff)
            return;

        Vector3 mouseWorldPos = MousePosition();

        if (heldIngredient != null)
        {
            heldIngredient.transform.position = mouseWorldPos;
        }
        else if (heldTool != null)
        {
            heldTool.transform.position = mouseWorldPos;
        }

        if (uiChecker.IsPointerOverUIElement())
            return;

        CheckForHover(mouseWorldPos);

        if (currentTool == ToolType.Hand) // fast implementation for proof of concept
        {
            if(heldInteractable != null)
            {
                if(Input.GetMouseButtonUp(0))
                {
                    heldInteractable.OnInteractionEnd(currentTool);
                    heldInteractable = null;
                }
                return;
            }

            if (isPerformingMixing && currentMixingBowl != null)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    EndMixing();
                }
                return;
            }

            // Added for SwipeHandler
            if (isPerformingFolding && currentSwipeHandler != null)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    EndFolding();
                }
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                HandleInteraction(mouseWorldPos);
            }

            //if(Input.GetMouseButton(0) && heldIngredient == null && heldTool == null)
            //{
            //    HandleApplianceInteractions(mouseWorldPos);
            //}

        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                dropTimer = 0.2f;
                motionDetector.BeginDetection();
                heldTool.OnUseStart();
            }

            if (Input.GetMouseButtonUp(0))
            {
                heldTool.OnUseEnd();
                motionDetector.EndDetection();
            }

            HandleToolMotionInteraction(mouseWorldPos); // part of the fast implementation

            if (Input.GetMouseButtonUp(0)) // probably more intuitive to change it so left click still drops the tool when placed on an empty area, so keeping motion with left click
            {
                if(!samePickup && dropTimer > 0)
                {
                    HandleInteraction(mouseWorldPos);
                }else
                {
                    samePickup = false;
                }
            }
        }

        dropTimer -= Time.deltaTime;
    }

    public void StopInteractions()
    {
        canInteractWithStuff = false;
        if (heldIngredient != null)
        {
            if (heldIngredient.GetContainer() != null)
            {
                heldIngredient.transform.SetParent(null);
            }
            heldIngredient.OnInteractionEnd(currentTool);
            heldIngredient = null;

            return;
        }

        // Can check here if we hit an ingredient and then see if the ingredient cant be cut or whatever
        if (heldTool != null)
        {
            Debug.Log("Dropped tool current tool: " + currentTool);
            heldTool.OnInteractionEnd(currentTool);
            heldTool = null;
            motionDetector.EndDetection();
            currentTool = ToolType.Hand;

            return;
        }

        if (currentHoveredObject != null)
        {
            currentHoveredObject.OnHoverExit();
        }
    }

private void HandleToolMotionInteraction(Vector3 position)
{
    RaycastHit2D containerHit = Physics2D.Raycast(position, Vector2.zero, 0.1f, containerLayer);
    if (containerHit.collider != null)
    {
        Container container = containerHit.collider.GetComponent<Container>();
        
        if (container != null && heldTool != null && heldTool is SpreadedIngredient spreadTool && motionDetector.IsMotionDetected())
        {
            spreadTool.OnSpread(container.gameObject);
            return;
        }
        
        // Added check for SwipeHandler
        SwipeHandler swipeHandler = containerHit.collider.GetComponent<SwipeHandler>();
        if (swipeHandler != null && !swipeHandler.IsComplete() && motionDetector.IsMotionDetected())
        {
            // Let the motion detection happen in SwipeHandler's update loop
            if (!swipeHandler.IsActive())
            {
                swipeHandler.StartFolding(currentTool);
            }
            return;
        }
    }
    
    RaycastHit2D interactableHit = Physics2D.Raycast(position, Vector2.zero, 0.1f, interactableLayer);
    if (interactableHit.collider != null)
    {

        IngrediantSpreader spreader = interactableHit.collider.GetComponent<IngrediantSpreader>();
        if (spreader != null && heldTool != null && heldTool is SpreadedIngredient spreadTool && motionDetector.IsMotionDetected())
        {
            spreadTool.OnSpread(spreader.gameObject);
            return; 
        }
        
        IInteractable interactable = interactableHit.collider.GetComponent<IInteractable>();
        if (interactable != null)
        {
            if (interactable.CanInteract(currentTool) && motionDetector.IsMotionDetected())
            {
                interactable.OnInteract(currentTool);
                dropTimer = 0; // So the player can do really quick and far flicks with the motion and not drop the tool
            }
        }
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
                        // Check if we are allowed to put this ingredient in the container for the current quest
                        bool checkSuccess = container.AddIngredient(heldIngredient);
                        
                        if (checkSuccess)
                        {
                            heldIngredient.OnInteractionEnd(currentTool);
                            heldIngredient = null;
                            return;
                        }
                        else
                        {
                            heldIngredient.OnInteractionEnd(currentTool);
                            heldIngredient = null;
                            return;
                        }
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
        if (heldTool != null)
        {
            IInteractable interactable = DetectInteractable(position);
            if(interactable == null)
            {
                Debug.Log("Dropped tool current tool: " + currentTool);
                heldTool.OnInteractionEnd(currentTool);
                heldTool = null;
                motionDetector.EndDetection();
                currentTool = ToolType.Hand;
            }

            return;
        }

        if (currentTool == ToolType.Hand)
        {
            CheckForMixingBowl(position);
            CheckForSwipeHandler(position);
        }

        HandInteractCheck(position);
    }

    private void CheckForMixingBowl(Vector3 position)
    {
        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 0.1f, containerLayer);
        if (hit.collider != null)
        {
            MixingBowl mixingBowl = hit.collider.GetComponent<MixingBowl>();
            if (mixingBowl != null && mixingBowl.CanMixNow())
            {
                currentMixingBowl = mixingBowl;
                isPerformingMixing = true;
                
                mixingBowl.StartMixing();

                motionDetector.motionShape = mixingBowl.GetMixingMotion();
                motionDetector.BeginDetection();
                
                Debug.Log("Started hand mixing");
            }
        }
    }

    private void CheckForSwipeHandler(Vector3 position)
    {
        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 0.1f, containerLayer);
        if (hit.collider != null)
        {
            SwipeHandler swipeHandler = hit.collider.GetComponent<SwipeHandler>();
            if (swipeHandler != null && !swipeHandler.IsComplete())
            {
                currentSwipeHandler = swipeHandler;
                isPerformingFolding = true;
                
                swipeHandler.StartFolding(currentTool);
                
                motionDetector.motionShape = swipeHandler.GetCurrentMotionShape();
                motionDetector.BeginDetection();
                
                Debug.Log("Started folding detection");
            }
        }
    }

    private void EndMixing()
    {
        if (currentMixingBowl != null)
        {
            currentMixingBowl.EndMixing();
            motionDetector.EndDetection();
            Debug.Log("Ended hand mixing");
        }
        
        currentMixingBowl = null;
        isPerformingMixing = false;
    }

    private void EndFolding()
    {
        if (currentSwipeHandler != null)
        {
            currentSwipeHandler.EndFolding();
            motionDetector.EndDetection();
            Debug.Log("Ended folding");
        }
        
        currentSwipeHandler = null;
        isPerformingFolding = false;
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
                samePickup = true;
                currentTool = heldTool.GetToolType();

                motionDetector.motionShape = heldTool.GetMotionShape();
                //motionDetector.BeginDetection();

                interactable.OnInteract(currentTool);
                Debug.Log("Current tool: " + currentTool);
            }

            if(interactable.Type == InteractableType.ApplianceGadget)
            {
                heldInteractable = interactable.GetObject().GetComponent<InteractableHandler>();
                if(interactable.CanInteract(currentTool))
                    interactable.OnInteract(currentTool);
            }

            if(interactable.Type == InteractableType.Packet)
            {
                if (interactable.CanInteract(currentTool))
                    interactable.OnInteract(currentTool);
            }
        }
    }

    private IInteractable DetectInteractable(Vector3 position)
    {
        RaycastHit2D[] hit = Physics2D.RaycastAll(position, Vector2.zero, 0.1f, interactableLayer);
        if (hit.Length > 0)
        {
            Transform highestPointTransform = hit[0].transform;

            IInteractable interactable = highestPointTransform.GetComponent<IInteractable>();
            return interactable;
        }

        return null;
    }

    private void CheckForHover(Vector3 position)
    {
        //if (heldIngredient != null || heldTool != null)
        if (heldIngredient != null || heldInteractable != null)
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

                if(!hitInteractable.CanInteract(currentTool))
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