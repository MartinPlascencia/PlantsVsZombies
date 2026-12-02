using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField]
    private LaneManager laneManager;
    [SerializeField]
    private UnityEvent onAllEnemiesDefeated;
    [SerializeField]
    private UnityEvent onEnemiesWin;
    private List<Zombie> currentEnemies = new List<Zombie>();
    private int currentEnemiesNumber;
    public void SpawnEnemies(EnemyData[] enemies)
    {
        currentEnemiesNumber = 0;
        foreach (EnemyData enemy in enemies)
        {
            StartCoroutine(SpawnEnemy(enemy));
        }
    }
    private IEnumerator SpawnEnemy(EnemyData enemy)
    {
        yield return new WaitForSeconds(enemy.spawnTime);
        Lane lane = laneManager.GetLane(enemy.laneIndex);
        Zombie zombie = PoolManager.Instance.GetObject(enemy.enemyPrefab, 
            lane.LaneStart.position).GetComponent<Zombie>();
        RegisterEnemy(zombie);
        zombie.Initialize();
    }
    public void RegisterEnemy(Zombie zombie)
    {
        zombie.onDie += EnemyDied;
        zombie.onWin += EnemyWon;
        zombie.RegisterEnemy += RegisterEnemy;
        currentEnemies.Add(zombie);
        currentEnemiesNumber++;
    }
    public void UnregisterEnemy(Zombie zombie)
    {
        zombie.onDie -= EnemyDied;
        zombie.onWin -= EnemyWon;
        zombie.RegisterEnemy -= RegisterEnemy;
        currentEnemies.Remove(zombie);
        currentEnemiesNumber--;
    }
    private void EnemyDied(Zombie zombie)
    {
        UnregisterEnemy(zombie);
        if (currentEnemiesNumber <= 0)
        {
            onAllEnemiesDefeated?.Invoke();
        }
    }
    private void EnemyWon()
    {
        foreach (Zombie zombie in currentEnemies)
        {
            zombie.onWin -= EnemyWon;
            zombie.Win();
        }
        currentEnemies.Clear();
        currentEnemiesNumber = 0;
        onEnemiesWin?.Invoke();
    }

}
