using UnityEngine;

public class NewCameraController : MonoBehaviour
{
    private Transform player;
    private Vector3 playerPosition;
    private Vector3 cameraPosition;
    [SerializeField] Vector2 minBorder;
    [SerializeField] Vector2 maxBorder;

    void Start()
    {
        cameraPosition = transform.position;
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (player != null)
        {
            Debug.Log("取得成功");
        }
    }

    void Update()
    {
        playerPosition = player.position;
        if (playerPosition.x > 900)//隠れている時を雑に検知
        {
            return;
        }
        cameraPosition.x = Mathf.Clamp(playerPosition.x, minBorder.x, maxBorder.x);
        cameraPosition.y = Mathf.Clamp(playerPosition.y, minBorder.y, maxBorder.y);
        transform.position = cameraPosition;
    }
}
