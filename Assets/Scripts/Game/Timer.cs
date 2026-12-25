using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    private float _currenTime; //現在の残り時間
    [SerializeField] Image _gauge; //タイマーゲージ

    [SerializeField] MazeData _mazeData;


    void Update()
    {
        DoCount();
    }

    /// <summary>
    /// タイマーをリセット
    /// </summary>
    public void SetTimer()
    {
        _currenTime = _mazeData.TimeLimit;
    }

    /// <summary>
    /// タイマーを動かす
    /// </summary>
    private void DoCount()
    {
        if (GameManager.Instance.CanMove == false) return;

        _currenTime -= Time.deltaTime;
        _gauge.fillAmount = Mathf.Clamp01(_currenTime / _mazeData.TimeLimit);

        // 残り０秒になったら失敗で終了
        if (_currenTime <= 0f) GameManager.Instance.StageFinish(false);
    }
}
