using UnityEngine;
using UnityEngine.UI;

public class atlasSpritechanger : MonoBehaviour
{
    [SerializeField] int count = 0;
    [SerializeField] Sprite[] Sprites;
    Image imageComponent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        imageComponent = GetComponent<Image>();
        imageComponent.sprite = Sprites[count];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangeSpriteLeft();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangeSpriteRight();
        }
    }
    void ChangeSpriteLeft()
    {
        if (count >= 1)
        {
            count--;
            imageComponent.sprite = Sprites[count];
        }
    }
    void ChangeSpriteRight()
    {
        if (count <= 3)
        {
            count++;
            imageComponent.sprite = Sprites[count];
        }
    }
}