using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

/// <summary>
/// プレイヤーの操作
/// </summary>
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    // 現在地のタイル
    private Vector2Int _currentTile = new Vector2Int(1, 1);

    private PlayerInput _playerInput;
    [SerializeField] Tilemap _tilemap;
    [SerializeField] MazeData _mazeData;

    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable() { _playerInput.onActionTriggered += OnActionTriggered; }
    private void OnDisable() { _playerInput.onActionTriggered -= OnActionTriggered; }
    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.CanMove == false) return;

        // Moveのキーが押されたとき
        if (context.action.name == "MyMove")
        {
            if (context.performed == true) { OnMove(context.ReadValue<Vector2>()); }
        }
    }

    /// <summary>
    /// 移動キーの入力に応じて処理
    /// </summary>
    /// <param name="value">入力された値</param>
    private void OnMove(Vector2 value)
    {
        // 移動方向を決定（縦横同量の入力の場合横を優先）
        Vector2Int moveDirection = Vector2Int.RoundToInt(value);
        if (Mathf.Abs(value.x) < Mathf.Abs(value.y)) moveDirection.x = 0;
        else moveDirection.y = 0;

        // 移動方向による移動先のタイルを決定
        Vector2Int targetTile = _currentTile + moveDirection;

        // 移動先が壁じゃなければ移動
        if (_mazeData.GetTileData(targetTile) != TileType.Wall)
        {
            SetPlayerPosition(targetTile);

            // ゴールだったらゴール処理
            if (_mazeData.GetTileData(targetTile) == TileType.Goal) OnGoalTile();
        }
    }

    /// <summary>
    /// プレイヤーを移動
    /// </summary>
    /// <param name="targetTile">移動先</param>
    private void SetPlayerPosition(Vector2Int targetTile)
    {
        transform.position = _tilemap.GetCellCenterWorld((Vector3Int)targetTile);
        _currentTile = targetTile;
    }

    /// <summary>
    /// ゴールタイルに到着
    /// </summary>
    private void OnGoalTile()
    {
        GameManager.Instance.StageFinish(true);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 操作開始
    /// </summary>
    public void StartMove()
    {
        SetPlayerPosition(new Vector2Int(1, 1));
        gameObject.SetActive(true);
    }
}
