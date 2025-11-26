using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float startTime = 60f;
    public float bonusPerKill = 10f;

    private float currentTime;
    private int totalKills;

    public HUDManager hud;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        currentTime = startTime;
        totalKills = 0;
    }

    private void Update()
    {
        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
            RestartScene();

        hud?.UpdateTimer(currentTime);
    }

    public void OnObjectiveDestroyed()
    {
        currentTime += bonusPerKill;
        totalKills++;
        hud?.UpdateKills(totalKills);
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
