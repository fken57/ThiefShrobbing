using UnityEngine;

public class BombShockWave : MonoBehaviour
{
    [SerializeField] GunEnemyBase bombEnemyBase;
    private CircleCollider2D circleCollider2D;
    [SerializeField] float startRadius = 0.1f;
    [SerializeField] float maxRadius = 2f;
    [SerializeField] float expansionSpeed = 5f;
    [SerializeField] GameObject ParentObject;
    private float currentRadius;
    [SerializeField] GameObject bomb_BulletHit;
    private bool isPlayerDamaged = false;
    void Awake()
    {
        circleCollider2D = GetComponent<CircleCollider2D>();
        currentRadius = startRadius;
        circleCollider2D.radius = currentRadius;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if (currentRadius < maxRadius)
        {
            currentRadius += expansionSpeed * Time.deltaTime;
            circleCollider2D.radius = currentRadius;
            bomb_BulletHit.transform.localScale = new Vector3(currentRadius * 2, currentRadius * 2, 1);
        }
        else
        {
            Destroy(ParentObject);
            Destroy(this.gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isPlayerDamaged)
        {
            isPlayerDamaged = true;

            bombEnemyBase.AddDamage(bombEnemyBase.shootDamage);
        }
        return;
    }
}
