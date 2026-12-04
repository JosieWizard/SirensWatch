using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    
    private Renderer lookedAtRenderer = null;
    private Material originalMaterial;
    public Material highlightMaterial;
    public float pickupRange = 2f;
    private EspressoMachine currentMachine;

    void Update()
    {
        DetectLookedItem();
        HandleInteraction();
    }

    private void DetectLookedItem()
    {
        if(lookedAtRenderer != null)
        {
            lookedAtRenderer.material = originalMaterial;
            lookedAtRenderer = null;
            originalMaterial = null;
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if(Physics.Raycast (ray, out RaycastHit hit, pickupRange))
        {
            EspressoMachine item = hit.collider.GetComponent<EspressoMachine>();
            currentMachine = item;
            if(item != null)
            {
                Renderer rend = item.GetComponent<Renderer>();
                if(rend != null)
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
        if(lookedAtRenderer != null && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F) 
        || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
        {
            currentMachine.PlaceCoffeeCup();
        }
    }
}
