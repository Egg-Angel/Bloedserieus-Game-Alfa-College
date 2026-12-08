using UnityEngine;
using TMPro;

public class BookCount : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI CrossOne;
    [SerializeField] TextMeshProUGUI CrossTwo;

    private int BookOne;
    private int BookTwo;

    public void PlusBookOne()
    {
        BookOne++;
    }

    public void PlusBookTwo()
    {
        BookTwo++;
    }

    private void Update()
    {
        if (BookOne > 0)
        {
            CrossOne.fontStyle = FontStyles.Strikethrough;
        }
        if (BookTwo > 0)
        {
            CrossTwo.fontStyle = FontStyles.Strikethrough;
        }
    }
}