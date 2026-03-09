using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int currentWave = 1;

    void Start() {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves() {
    while (currentWave <= 3) {
        for (int i = 0; i < currentWave * 5; i++) { 
            // REMOVED Random.Range. Now it uses the exact position of this object.
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }
        yield return new WaitForSeconds(10f); 
        currentWave++;
        }
    }
}