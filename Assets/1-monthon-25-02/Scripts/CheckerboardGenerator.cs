using UnityEngine;
using UnityEngine.Tilemaps;
// Unity Editorでこのスクリプトを実行するための属性
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class CheckerboardGeneratorEditor : MonoBehaviour
{
    // タイルマップをアタッチするための変数
    public Tilemap targetTilemap;

    // 使用する2つのタイルをアタッチするための変数
    public TileBase tileA;
    public TileBase tileB;

    // 作成するグリッドのサイズ
    public int width = 10;
    public int height = 10;
    
    // スクリプトからタイルマップに描画するためのボタン
    [ContextMenu("Generate Checkerboard")]
    public void GenerateCheckerboard()
    {
        // タイルマップが設定されているか確認
        if (targetTilemap == null || tileA == null || tileB == null)
        {
            Debug.LogError("Tilemap or Tiles not assigned!");
            return;
        }

        // 指定された幅と高さで市松模様を生成
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // 現在の座標を格納するVector3Int
                Vector3Int tilePosition = new Vector3Int(x, y, 0);

                // (x + y)が偶数か奇数かで配置するタイルを切り替える
                if ((x + y) % 2 == 0)
                {
                    targetTilemap.SetTile(tilePosition, tileA);
                }
                else
                {
                    targetTilemap.SetTile(tilePosition, tileB);
                }
            }
        }
        Debug.Log("Checkerboard generated in the Editor!");

        // 変更を保存する（Editor専用）
#if UNITY_EDITOR
        if (targetTilemap.gameObject.scene.isLoaded)
        {
            EditorUtility.SetDirty(targetTilemap);
            EditorSceneManager.MarkSceneDirty(targetTilemap.gameObject.scene);
        }
#endif
    }
    
    // 描画したタイルマップをクリアするためのボタン
    [ContextMenu("Clear Tilemap")]
    public void ClearTilemap()
    {
        if (targetTilemap != null)
        {
            targetTilemap.ClearAllTiles();
            Debug.Log("Tilemap cleared!");
        }
    }
}
