using UnityEngine;

public class StartMinigame : MonoBehaviour
{
    public void MinigameStart()
    {
        PauseController.SetPause(false);
        //start timer
        GameObject.Destroy(gameObject);
    }

}
