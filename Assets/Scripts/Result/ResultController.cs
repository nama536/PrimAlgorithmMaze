using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _resultText;

    [SerializeField] MazeData _mazeData;


    void Start()
    {
        _resultText.text = "Ended at Stage " + _mazeData.NowStage;
    }

    public void Retry()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void BackToTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
