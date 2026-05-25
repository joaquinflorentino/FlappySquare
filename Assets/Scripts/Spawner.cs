using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab;
    private bool canSpawn = true;
    [SerializeField] private float spawnRate;
    private float timeUntilNextSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeUntilNextSpawn = spawnRate;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeUntilNextSpawn <= 0) {
            Spawn();
            timeUntilNextSpawn = spawnRate;
        }
        else if (canSpawn) {
            timeUntilNextSpawn -= Time.deltaTime;
        }
    }

    public void SetCanSpawn(bool _canSpawn) {
        canSpawn = _canSpawn;
    }

    private void Spawn() {
        GameObject newPipe = Instantiate(pipePrefab, new Vector2(transform.position.x, Random.Range(-3, 3)), Quaternion.identity);
        Destroy(newPipe, 10f);
    }
}
