using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 迷路の生成
/// </summary>
public class MazeGenerator : MonoBehaviour
{
    // 現在のマップのサイズ
    private int _currentMazeSize;
    // 生成待ちのタイル情報
    private struct WaitWay
    {
        public Vector2Int OneAhead; //一つ先のタイル
        public Vector2Int TwoAhead; //二つ先のタイル

        public WaitWay(Vector2Int oneAhead, Vector2Int twoAhead)
        {
            OneAhead = oneAhead;
            TwoAhead = twoAhead;
        }
    }
    // 現在の生成待ちの道
    private List<WaitWay> _waitWays = new List<WaitWay>();

    // 東西南北に+1できる変数
    Vector2Int[] _nsewInts = { Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left };

    [SerializeField] MazeData _mazeData;
    [SerializeField] Tilemap _tilemap;
    [SerializeField] TileBase _wallTile, _wayTile, _startTile, _goalTile;


    /// <summary>
    /// 迷路の生成を開始
    /// </summary>
    public void DoGenerateMaze()
    {
        InitializeMaze();
        StartCoroutine(GenerateData());
    }

    /// <summary>
    /// 迷路の初期設定
    /// </summary>
    private void InitializeMaze()
    {
        _tilemap.ClearAllTiles();
        _waitWays.Clear();

        // 迷路の大きさを設定
        _currentMazeSize = _mazeData.StartMazeSize;
        _currentMazeSize += (_mazeData.NowStage - 1) * _mazeData.AddMazeSize; //現在のステージよって大きさ変更
        _currentMazeSize = Mathf.Max(5, _currentMazeSize); //過小値対策
        if (_currentMazeSize % 2 == 0) _currentMazeSize++; //偶数対策

        // 迷路の空データを作成
        _mazeData.TileData = new TileType[_currentMazeSize, _currentMazeSize];

        // 迷路全てを壁にする
        for (int x = 0; x < _currentMazeSize; x++)
        {
            for (int y = 0; y < _currentMazeSize; y++)
            {
                _mazeData.SetTileData(new Vector2Int(x, y), TileType.Wall);
                RenderTile(new Vector2Int(x, y), TileType.Wall);
            }
        }

        // 迷路の大きさにカメラを合わせる
        GameManager.Instance.SetCameraSize();
    }

    /// <summary>
    /// プリム法で迷路のデータを生成する
    /// </summary>
    private IEnumerator GenerateData()
    {
        // １タイル生成毎の待ち時間を迷路のサイズから計算
        int twoAheadTileCount = ((_currentMazeSize - 1) / 2) * ((_currentMazeSize - 1) / 2);
        int generateTileCount = 2 * twoAheadTileCount - 1;
        float waitGenerateTileTime = _mazeData.WaitGenerateMazeTime / generateTileCount;

        // ランダムな迷路の範囲内で奇数のタイルを生成のスタート地点に決定
        Vector2Int firstTile = new Vector2Int(Random.Range(0, _currentMazeSize - 1), Random.Range(0, _currentMazeSize - 1));
        if (firstTile.x % 2 == 0) firstTile.x++;
        if (firstTile.y % 2 == 0) firstTile.y++;

        // 生成のスタート地点を設定
        yield return new WaitForSeconds(waitGenerateTileTime);
        _mazeData.SetTileData(firstTile, TileType.Way);
        RenderTile(firstTile, TileType.Way);
        CheckNSEWTile(firstTile);

        // 生成待ちの道がなくなるまで
        while (_waitWays.Count > 0)
        {
            // ランダムに生成待ちの道を指定
            WaitWay targetWay = _waitWays[Random.Range(0, _waitWays.Count)];

            // 二つ先のタイルが壁だったら道を繋げる
            if (_mazeData.GetTileData(targetWay.TwoAhead) == TileType.Wall)
            {
                yield return new WaitForSeconds(waitGenerateTileTime);
                _mazeData.SetTileData(targetWay.OneAhead, TileType.Way);
                RenderTile(targetWay.OneAhead, TileType.Way);
                yield return new WaitForSeconds(waitGenerateTileTime);
                _mazeData.SetTileData(targetWay.TwoAhead, TileType.Way);
                RenderTile(targetWay.TwoAhead, TileType.Way);

                // そこから先のタイルが繋げられるか確認
                CheckNSEWTile(targetWay.TwoAhead);
            }

            // 生成待ちリストから削除
            _waitWays.Remove(targetWay);
        }

        // 左下をスタート地点にして右上をゴール地点にする
        _mazeData.SetTileData(new Vector2Int(1, 1), TileType.Start);
        RenderTile(new Vector2Int(1, 1), TileType.Start);
        _mazeData.SetTileData(new Vector2Int(_currentMazeSize - 2, _currentMazeSize - 2), TileType.Goal);
        RenderTile(new Vector2Int(_currentMazeSize - 2, _currentMazeSize - 2), TileType.Goal);

        GameManager.Instance.FinishSettingMaze();
    }

    /// <summary>
    /// 指定のタイルの東西南北に道を繋げられるか調べる
    /// </summary>
    /// <param name="targetTile">指定のタイル</param>
    private void CheckNSEWTile(Vector2Int targetTile)
    {
        // 東西南北のタイルを調べる
        foreach (var nsewInt in _nsewInts)
        {
            Vector2Int oneAhead = targetTile + nsewInt; //１マス先
            Vector2Int twoAhead = targetTile + (nsewInt * 2); //２マス先

            // ２つ先のタイルが生成可能範囲内で壁で
            if (0 < twoAhead.x && twoAhead.x < _currentMazeSize && 0 < twoAhead.y && twoAhead.y < _currentMazeSize)
            {
                // ２つ先のタイルが壁で
                if (_mazeData.GetTileData(twoAhead) == TileType.Wall)
                {
                    // ２つ先のタイルがまだ登録されてないなら生成待ちの道に追加する
                    if (_waitWays.Exists(way => way.TwoAhead == twoAhead) == false)
                    {
                        _waitWays.Add(new WaitWay(oneAhead, twoAhead));
                    }
                }
            }
        }
    }

    /// <summary>
    /// 指定のタイルを種類に合わせて描画する
    /// </summary>
    /// <param name="targetTile">指定のタイル</param>
    /// <param name="tileType">種類</param>
    private void RenderTile(Vector2Int targetTile, TileType tileType)
    {
        switch (tileType)
        {
            case TileType.Wall: _tilemap.SetTile((Vector3Int)targetTile, _wallTile); break;
            case TileType.Way: _tilemap.SetTile((Vector3Int)targetTile, _wayTile); break;
            case TileType.Start: _tilemap.SetTile((Vector3Int)targetTile, _startTile); break;
            case TileType.Goal: _tilemap.SetTile((Vector3Int)targetTile, _goalTile); break;
        }
    }
}
