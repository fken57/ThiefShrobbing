using UnityEngine;

public class TreasureBase : MonoBehaviour
{
    [SerializeField] float openingTime;
    [SerializeField] int value;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //値の確認用
        Debug.Log("openingTimeは" + GetOpeningTime());
        Debug.Log("valueは" + GetValue());
    }

    // Update is called once per frame
    void Update()
    {

    }
    public float GetOpeningTime()
    {
        return openingTime;
    }
    public int GetValue()
    {
        return value;
    }
}
