using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    public bool CanMove { get; private set; } = false; //現在操作が可能かどうか

    private Camera _mainCamera;
    [SerializeField] Tilemap _tilemap;
    [SerializeField] MazeData _mazeData;
    [SerializeField] MazeGenerator _mazeGenerator;
    [SerializeField] PlayerController _playerController;
    [SerializeField] Timer _timer;


    public static GameManager Instance { get; private set; }
    void Awake() { if (Instance == null) Instance = this; }
    void Start()
    {
        _mainCamera = Camera.main;
        _mazeData.NowStage = 1;
        DoSettingMaze();
    }

    /// <summary>
    /// 迷路の用意を開始
    /// </summary>
    private void DoSettingMaze()
    {
        CanMove = false;
        _mazeGenerator.DoGenerateMaze();
    }

    /// <summary>
    /// 迷路の準備が完了
    /// </summary>
    public void FinishSettingMaze()
    {
        _timer.SetTimer();
        _playerController.StartMove();
        CanMove = true;
    }

    /// <summary>
    /// ステージ終了処理
    /// </summary>
    /// <param name="DoGoal">ゴールしたかどうか</param>
    public void StageFinish(bool DoGoal)
    {
        // ゴールしてたら次のステージへ
        if (DoGoal == true) 
        {
            _mazeData.NowStage++;
            DoSettingMaze();
        }
        // 制限時間内に到達できなければ終了
        else
        {
            CanMove = false;
            SceneManager.LoadScene("Result");
        }
    }

    public void SetCameraSize()
    {
        // カメラの位置を迷路の中心に設定
        Vector3 _mazeCenter = _tilemap.transform.TransformPoint(_tilemap.localBounds.center);
        _mainCamera.transform.position = new Vector3(_mazeCenter.x, _mazeCenter.y, -10f);

        // 迷路の全体をカメラに収める
        float mazeSizeY = _tilemap.localBounds.size.y;
        float mazeSizeX = _tilemap.localBounds.size.x;
        _mainCamera.orthographicSize = Mathf.Max(mazeSizeY / 2f, mazeSizeX / (2f * _mainCamera.aspect)) + _mazeData.CameraPadding;
    }
}
