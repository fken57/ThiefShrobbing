using UnityEngine;

public class ImpossibleEffect : MonoBehaviour
{
    [SerializeField] GameObject impossibleEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (TitleDifficulty.Instance.GetTitleDifficulty() == 4)
        {
            impossibleEffect.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
