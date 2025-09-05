using UnityEngine;
using System.Collections;

public class PlayerDebuffManager : MonoBehaviour
{
    [SerializeField] PlayerMoveController playerMoveController;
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

    // Update is called once per frame


    public IEnumerator MovingDebuff()
    {
        playerMoveController.walkSpeed = 3f - (TitleDifficulty.Instance.GetTitleDifficulty() - 1) * 1.5f;
        playerMoveController.dashSpeed = 5f - (TitleDifficulty.Instance.GetTitleDifficulty() - 1) * 2.5f;
        playerMoveController.exhaustedSpeed = 2f - (TitleDifficulty.Instance.GetTitleDifficulty() - 1) * 1f;
        yield return new WaitForSeconds(5f);
        playerMoveController.walkSpeed = 3f;
        playerMoveController.dashSpeed = 5f;
        playerMoveController.exhaustedSpeed = 2f;
    }
}
