using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DynamicFanMeshGenerator : MonoBehaviour
{
    [Range(0, 360)]
    public float angle = 60f; // 扇形の角度
    public float radius = 5f; // 半径（Rayの最大距離）
    public int rayCount = 30; // 扇形を形成するRayの本数
    public LayerMask obstacleLayer; // 障害物となるレイヤー

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        
        // マテリアルの設定 (半透明の青色を例に)
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.material.color = new Color(0.5f, 0.5f, 1.0f, 0.3f);
    }

    void Update()
    {
        GenerateDynamicFanMesh();
    }

    // 指定された角度に基づいてワールド座標系のレイ方向を計算するヘルパー関数
    private Vector2 GetWorldRayDirection(float currentRelativeAngle)
    {
        // transform.rightを基準に、オブジェクトの回転と相対角度を適用したベクトルを計算
        return transform.rotation * Quaternion.Euler(0, 0, currentRelativeAngle) * Vector2.right;
    }

    void GenerateDynamicFanMesh()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        // 扇形の中心は常にローカル原点
        vertices.Add(Vector3.zero);

        float startAngle = -angle / 2f;
        float angleIncrement = angle / rayCount;

        for (int i = 0; i <= rayCount; i++)
        {
            float currentRelativeAngle = startAngle + i * angleIncrement;
            Vector2 rayDirection = GetWorldRayDirection(currentRelativeAngle);
            
            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, radius, obstacleLayer);

            Vector3 vertexPosition;
            if (hit.collider != null)
            {
                // ワールド座標の衝突点をローカル座標に変換
                vertexPosition = transform.InverseTransformPoint(hit.point);
            }
            else
            {
                // ワールド座標の終点をローカル座標に変換
                vertexPosition = transform.InverseTransformPoint(transform.position + (Vector3)rayDirection * radius);
            }
            vertices.Add(vertexPosition);
        }

        for (int i = 0; i < rayCount; i++)
        {
            triangles.Add(0);
            triangles.Add(i + 1);
            triangles.Add(i + 2);
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || !meshFilter) return;

        Gizmos.color = Color.red;
        float startAngle = -angle / 2f;
        float angleIncrement = angle / rayCount;

        for (int i = 0; i <= rayCount; i++)
        {
            float currentRelativeAngle = startAngle + i * angleIncrement;
            Vector2 rayDirection = GetWorldRayDirection(currentRelativeAngle);

            Vector3 rayOrigin = transform.position;
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, rayDirection, radius, obstacleLayer);

            if (hit.collider != null)
            {
                Gizmos.DrawLine(rayOrigin, hit.point);
                Gizmos.DrawSphere(hit.point, 0.1f);
            }
            else
            {
                Gizmos.DrawLine(rayOrigin, rayOrigin + (Vector3)rayDirection * radius);
            }
        }
    }
}