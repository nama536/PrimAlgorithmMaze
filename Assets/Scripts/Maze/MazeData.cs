using System;
using UnityEngine;

/// <summary>
/// タイルの種類
/// </summary>
public enum TileType
{
    Wall = 0, //壁
    Way = 1, //道
    Start = 2, //スタート
    Goal = 3, //ゴール
}

/// <summary>
/// 迷路のデータ
/// </summary>
[CreateAssetMenu(fileName = "MazeData", menuName = "Scriptable Objects/MazeData")]
public class MazeData : ScriptableObject
{
    [field: Header("最初の迷路のサイズ（奇数）")]
    [field: SerializeField] public int StartMazeSize { get; private set; }
    [field: Header("クリアで何タイル大きくするか")]
    [field: SerializeField] public int AddMazeSize { get; private set; }
    [field: Header("迷路の生成待ち時間")]
    [field: SerializeField] public float WaitGenerateMazeTime { get; private set; }
    [field: Header("カメラの迷路に対する余白")]
    [field: SerializeField] public float CameraPadding { get; private set; }
    [field: Header("制限時間")]
    [field: SerializeField] public float TimeLimit { get; private set; }

    // マス目ごとのタイルの情報（0=壁 1=道 2=スタート 3=ゴール）
    [NonSerialized] public TileType[,] TileData;
    // 現在のステージ
    [NonSerialized] public int NowStage = 1;
    

    /// <summary>
    /// Vector2Intで指定のタイルの種類をセットする
    /// </summary>
    /// <param name="targetTile">セットするタイル</param>
    /// <param name="tileType">指定の種類</param>
    public void SetTileData(Vector2Int targetTile, TileType tileType)
    {
        TileData[targetTile.x, targetTile.y] = tileType;
    }

    /// <summary>
    /// Vector2Intで指定のタイルの種類を取得する
    /// </summary>
    /// <param name="targetTile">取得するタイル</param>
    /// <returns>セットされている種類</returns>
    public TileType GetTileData(Vector2Int targetTile)
    {
        return TileData[targetTile.x, targetTile.y];
    }
}
