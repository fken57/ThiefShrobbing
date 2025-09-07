using TMPro;
using UnityEngine;

public class AtlasExplanaingText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] int count = 0;
    [SerializeField] string[] explanationTexts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = explanationTexts[count];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangeTextLeft();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangeTextRight();
        }
    }
    void ChangeTextLeft()
    {
        if (count >= 1)
        {
            count--;
            text.text = explanationTexts[count];
        }
    }
    void ChangeTextRight()
    {
        if (count <= 3)
        {
            count++;
            text.text = explanationTexts[count];
        }
    }
}
