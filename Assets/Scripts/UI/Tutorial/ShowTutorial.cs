using Unity.VisualScripting;
using UnityEngine;

public class ShowTutorial : MonoBehaviour
{
    public GameObject CollectionTutorial;
    private void OnTriggerStay2D(Collider2D collision)
    {
        CollectionTutorial.SetActive(true);
        PauseController.SetPause(true);
    }
  
}
