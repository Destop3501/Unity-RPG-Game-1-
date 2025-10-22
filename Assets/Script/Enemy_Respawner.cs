using UnityEngine;

public class Enemy_Respawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPreFab;
    [SerializeField] private Transform[] respownPoint;
    [SerializeField] private float CoolDown = 2f;
    private float Timer;
    private Transform ObjecttoProtect;
    [Space]
    [SerializeField] private float CoolDownDecreaseTime = .05f;
    [SerializeField] private float CoolDownCap = .7f;


    private void Awake()
    {
        ObjecttoProtect = FindFirstObjectByType<ObjectToProtect>().transform;
    }

    private void Update()
    {
        Timer -= Time.deltaTime;

        if (Timer < 0)
        {
            Timer = CoolDown;
            CreateNewEnemy();

            CoolDown = Mathf.Max(CoolDownCap, CoolDown - CoolDownDecreaseTime);
        }
    }
    private void CreateNewEnemy()
    {
        int respownPointIndex = Random.Range(0, respownPoint.Length);
        Vector3 SpawnPosition = respownPoint[respownPointIndex].position;
        GameObject newEnemy = Instantiate(enemyPreFab, SpawnPosition, Quaternion.identity);
        bool CreatedOnTheRight = newEnemy.transform.position.x > ObjecttoProtect.transform.position.x;

        if (CreatedOnTheRight)
        {
            newEnemy.GetComponent<Enemy>().Flip();
        }
    }
}
