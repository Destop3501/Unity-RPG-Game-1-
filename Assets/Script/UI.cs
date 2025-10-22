using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    public static UI instance;
    [SerializeField] private GameObject GameOverUI;
    [SerializeField] private TextMeshProUGUI Timer_Value;
    [SerializeField] private TextMeshProUGUI Kill_Count;
    private int KillCount;
    private void Awake()
    {
        instance = this;
        Time.timeScale = 1;
        GameOverUI.SetActive(false);
    }

    // Update is called once per frame
    private void Update()
    {
        Timer_Value.text = Time.time.ToString("F2") + "s";
    }
    public void AddKillCount()
    {
        KillCount++;
        Kill_Count.text = KillCount.ToString();
    }
    public void EnableGameOverUI()
    {
        Time.timeScale = .3f;
        GameOverUI.SetActive(true);
    }
    public void RestartLevel()
    {
        int SceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(SceneIndex);
    }
}
