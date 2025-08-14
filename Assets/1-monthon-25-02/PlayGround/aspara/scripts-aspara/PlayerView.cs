using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField] float openingTime;
    [SerializeField] float value;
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
    public float GetValue()
    {
        return value;
    }
}
