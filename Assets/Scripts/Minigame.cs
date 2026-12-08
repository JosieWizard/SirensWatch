using UnityEngine;

public abstract class Minigame : MonoBehaviour
{
    public abstract void SetTarget(IInteractable target);

    public virtual void OnMinigameClosed() { }
}