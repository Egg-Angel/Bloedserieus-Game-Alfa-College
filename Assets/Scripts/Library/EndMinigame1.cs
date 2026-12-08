using UnityEngine;

public class EndMinigame1 : MonoBehaviour, IInteractable
{
    public GameObject EndUI;

    private bool isEndUIActive;
    public bool CanInteract()
    {
        return isEndUIActive;
    }

    public void Interact()
    {
        if (PauseController.IsGamePaused && !isEndUIActive)
        {
            return;
        }
        else
        {
            EndBookshelfMinigame();
            PauseController.SetPause(true);
        }
    }

    void EndBookshelfMinigame()
    {
        EndUI.SetActive(true);
    }


}
