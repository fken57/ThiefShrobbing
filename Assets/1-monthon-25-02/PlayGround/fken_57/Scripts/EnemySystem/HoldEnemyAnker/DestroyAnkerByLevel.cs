using UnityEngine;

public class DestroyAnkerByLevel : MonoBehaviour
{
    [SerializeField] int destroyLevel = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(TitleDifficulty.Instance.GetTitleDifficulty() <= destroyLevel)
        {
            Destroy(this.gameObject);
        }
    }

}
