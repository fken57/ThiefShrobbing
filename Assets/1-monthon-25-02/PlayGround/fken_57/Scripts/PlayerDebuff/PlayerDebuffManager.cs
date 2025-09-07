using UnityEngine;
using System.Collections;

public class PlayerDebuffManager : MonoBehaviour
{
    [SerializeField] PlayerMoveController playerMoveController;
    private int deBuffIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static PlayerDebuffManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        deBuffIndex = TitleDifficulty.Instance.GetTitleDifficulty();
        if (deBuffIndex >= 4)
        {
            deBuffIndex = 3;
        }
    }

    // Update is called once per frame


    public IEnumerator MovingDebuff()
    {
        playerMoveController.walkSpeed = 3f - (deBuffIndex - 1) * 1.5f;
        playerMoveController.dashSpeed = 5f - (deBuffIndex - 1) * 2.5f;
        playerMoveController.exhaustedSpeed = 2f - (deBuffIndex - 1) * 1f;
        yield return new WaitForSeconds(5f);
        playerMoveController.walkSpeed = 3f;
        playerMoveController.dashSpeed = 5f;
        playerMoveController.exhaustedSpeed = 2f;
    }
}
