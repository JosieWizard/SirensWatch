using NUnit.Framework;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    
    private Renderer lookedAtRenderer = null;
    private Material originalMaterial;
    public Material highlightMaterial;
    public float pickupRange = 2f;
    private IInteractable currentMachine;

    public MinigameManager minigameManager;

    void Update()
    {
        DetectLookedItem();
        HandleInteraction();
    }

    private void DetectLookedItem()
    {

        if (lookedAtRenderer != null)
        {
            lookedAtRenderer.material = originalMaterial;
            lookedAtRenderer = null;
            originalMaterial = null;
        }
        currentMachine = null;

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        {

            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                currentMachine = interactable;

                if (hit.collider.TryGetComponent(out Renderer rend))
                {
                    originalMaterial = rend.material;
                    rend.material = highlightMaterial;
                    lookedAtRenderer = rend;
                }
            }
        }
    }

    private void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (minigameManager.IsMinigameOpen)
            {
                minigameManager.CloseCurrentMinigame();
                return;
            }

            if (lookedAtRenderer != null)
            {
                currentMachine.Interact();
            }

            return;
        }

        if (lookedAtRenderer != null && Input.GetMouseButtonDown(0))
        {
            currentMachine.Interact();
        }
    }
}
