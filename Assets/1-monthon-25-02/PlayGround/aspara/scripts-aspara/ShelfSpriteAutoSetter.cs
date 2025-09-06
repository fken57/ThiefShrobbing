using UnityEngine;
using System.Collections.Generic;

public class ShelfSpriteAutoSetter : MonoBehaviour

{

    [SerializeField] private Sprite[] vegetableDown;
    [SerializeField] private Sprite vegetableLeftFirst;
    [SerializeField] private Sprite[] vegetableLeftMiddle;
    [SerializeField] private Sprite vegetableRightDown;
    [SerializeField] private Sprite vegetableRightFirst;
    [SerializeField] private Sprite[] vegetableRightMiddle;

    [SerializeField] private Sprite normalLeftFirst;
    [SerializeField] private Sprite[] normalLeftMiddle;
    [SerializeField] private Sprite normalRightFirst;
    [SerializeField] private Sprite[] normalRightMiddle;

    [SerializeField] private Sprite iceLeftFirst;
    [SerializeField] private Sprite[] iceLeftMiddle;
    [SerializeField] private Sprite iceRightUp;
    [SerializeField] private Sprite iceRightFirst;
    [SerializeField] private Sprite[] iceRightMiddle;
    [SerializeField] private Sprite iceUp;
    private List<SpriteRenderer> renderers = new List<SpriteRenderer>();

    void Start()
    {
        AutoAssignSprites();
    }
    private void AutoAssignSprites()

    {
        // 孫オブジェクトのSpriteRendererを全部取得
        foreach (Transform child in transform)
        {
            foreach (Transform grandchild in child)
            {
                var r = grandchild.GetComponent<SpriteRenderer>();
                if (r == null) continue;
                renderers.Add(r);
            }
        }

        foreach (var r in renderers)

        {
            Vector3 pos = r.transform.parent.position;
            TreasureSpawnPoint tsp = r.transform.parent.gameObject.GetComponent<TreasureSpawnPoint>();
            if (tsp == null) continue;



            // 上下左右にブロックがあるかを確認

            bool hasUp = HasBrockAt(pos + Vector3.up);
            bool hasDown = HasBrockAt(pos + Vector3.down);
            bool hasLeft = HasBrockAt(pos + Vector3.left);
            bool hasRight = HasBrockAt(pos + Vector3.right);
            bool hasRightDown = HasBrockAt(pos + Vector3.right + Vector3.down);
            bool hasRightUp = HasBrockAt(pos + Vector3.right + Vector3.up);


            // 条件に応じてスプライトを割り当て

            if (tsp.type == TreasureType.Vegetable)
            {
                if (!hasLeft && !hasRight)
                {
                    if (!hasDown)
                    {
                        r.sprite = vegetableRightFirst;
                    }
                    else
                    {
                        int ri = Random.Range(0, vegetableRightMiddle.Length);
                        r.sprite = vegetableRightMiddle[ri];
                    }
                }
                else if (!hasLeft)
                {
                    if (hasDown && hasRightDown)
                    {
                        int ri = Random.Range(0, vegetableLeftMiddle.Length);
                        r.sprite = vegetableLeftMiddle[ri];
                    }
                    else if (hasUp)
                    {
                        r.sprite = vegetableLeftFirst;
                    }

                    else
                    {
                        r.sprite = vegetableRightDown;
                    }
                }
                else if (!hasRight)
                {
                    if (hasDown)
                    {
                        int ri = Random.Range(0, vegetableRightMiddle.Length);
                        r.sprite = vegetableRightMiddle[ri];
                    }
                    else if (hasUp)
                    {
                        r.sprite = vegetableRightFirst;
                    }
                    else if (!hasUp && !hasDown)
                    {
                        int ri = Random.Range(0, vegetableDown.Length);
                        r.sprite = vegetableDown[ri];
                    }
                }
                else if (!hasUp && !hasDown)
                {
                    int ri = Random.Range(0, vegetableDown.Length);
                    r.sprite = vegetableDown[ri];
                }
            }
            else if (tsp.type == TreasureType.Other)
            {
                if (!hasLeft)
                {
                    if (hasDown && hasRightDown)
                    {
                        int ri = Random.Range(0, normalLeftMiddle.Length);
                        r.sprite = normalLeftMiddle[ri];
                    }
                    else if (hasUp)
                    {
                        r.sprite = normalLeftFirst;
                    }
                }
                else if (!hasRight)
                {
                    if (hasDown)
                    {
                        int ri = Random.Range(0, normalRightMiddle.Length);
                        r.sprite = normalRightMiddle[ri];
                    }
                    else if (hasUp)
                    {
                        r.sprite = normalRightFirst;
                    }
                }
            }
            else if (tsp.type == TreasureType.Flesh)
            {
                if (!hasLeft)
                {
                    if (hasDown && hasRightDown)
                    {
                        int ri = Random.Range(0, iceLeftMiddle.Length);
                        r.sprite = iceLeftMiddle[ri];
                    }
                    else if (hasUp)
                    {
                        r.sprite = iceLeftFirst;
                    }
                }
                else if (!hasRight)
                {
                    if (hasDown)
                    {
                        int ri = Random.Range(0, iceRightMiddle.Length);
                        r.sprite = iceRightMiddle[ri];
                    }
                    else if (hasUp)
                    {
                        r.sprite = iceRightFirst;
                    }
                    else if (!hasUp && !hasDown)
                    {
                        r.sprite = iceUp;
                    }
                }
                else if (!hasUp && !hasDown)
                {
                    r.sprite = iceUp;
                }
                else if (!hasDown)
                {
                    r.sprite = iceRightUp;
                }
            }

        }

        Debug.Log("自動割り当て完了。");

    }
    bool HasBrockAt(Vector2 checkPos)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(checkPos);
        foreach (var hit in hits)
        {
            if (hit.GetComponent<TreasureSpawnPoint>() != null)
            {
                return true;
            }
        }
        return false;
    }

}