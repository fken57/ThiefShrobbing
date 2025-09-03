using UnityEngine;
using UnityEngine.UI;

public class TreasureUIManager : MonoBehaviour
{
    [SerializeField] Image treasureImage;
    private PlayerXController pxc;
    void Start()
    {
        pxc = FindFirstObjectByType<PlayerXController>();
    }


    void Update()
    {
        treasureImage.fillAmount=pxc.StealTime/pxc.RequiredTime;
    }
}
