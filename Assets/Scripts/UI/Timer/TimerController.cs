using System.Xml.Serialization;
using TMPro;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    public float StartTime; // counter volume
    private float TimeLeft;

    public TMP_Text TimerText;
    public GameObject TimerBox;

    void Update()
    {
        if (TimeLeft > 0)
        {
            //time ticks
            TimeLeft -= Time.deltaTime;
            if (TimeLeft > 60)
            {
                FormatToMinSec();
            }
            else
            {
                TimerText.text = TimeLeft.ToString("0.00");
            }      
        }
        else
        {
            //time finished
            TimerText.gameObject.SetActive(false);
            TimerBox.SetActive(false);
        }
    }

    public void StartClicked()
    {
        TimeLeft = StartTime;
        TimerText.gameObject.SetActive(true);
        TimerBox.SetActive(true);
    }

    void FormatToMinSec()
    {
        float mins = Mathf.FloorToInt(TimeLeft / 60);
        float secs = Mathf.FloorToInt(TimeLeft % 60);

        TimerText.text = string.Format("{0:00}:{1:00}", mins, secs);
    }

    public void EndTimer()
    {
        Destroy(gameObject);
    }
}
