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

[CreateAssetMenu(fileName = "MazeData", menuName = "Scriptable Objects/MazeData")]
public class MazeData : ScriptableObject
{
    [field: Header("マップのサイズ（奇数）")]
    [field: SerializeField] public int MapSize { get; private set; }

    //　マス目ごとのタイルの情報
    //　左下_tileType[0, 0]　右上=_tileType[MapSize - 1, MapSize - 1]
    //　0=壁　1=道　2=スタート　3=ゴール
    [NonSerialized] public int[,] TileData;

    /// <summary>
    /// 指定のタイルの種類をセットする
    /// </summary>
    /// <param name="targetTile">セットするタイル</param>
    /// <param name="tileType">指定の種類</param>
    public void SetTileData(Vector2Int targetTile, TileType tileType)
    {
        TileData[targetTile.x, targetTile.y] = (int)tileType;
    }

    /// <summary>
    /// 指定のタイルの種類を取得する
    /// </summary>
    /// <param name="targetTile">取得するタイル</param>
    /// <returns>セットされている種類</returns>
    public TileType GetTileData(Vector2Int targetTile)
    {
        return (TileType)TileData[targetTile.x, targetTile.y];
    }
}
