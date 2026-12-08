using UnityEngine;

public class BookCollection : MonoBehaviour, IInteractable
{

    public GameObject Bookshelf;

    private bool isBookshelfActive;

    public bool CanInteract()
    {
        return !isBookshelfActive;
    }

    public void Interact()
    {
        if (PauseController.IsGamePaused && !isBookshelfActive)
        {
            return;
        }
        else
        {
            Bookshelf.SetActive(true);
            PauseController.SetPause(true);
            Destroy(gameObject);

        }

    }

}