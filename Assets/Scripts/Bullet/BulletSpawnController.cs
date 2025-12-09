using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BulletSpawnController : MonoBehaviour
{
    [Header("Bullet Spawn Settings")]
    public GameObject bulletPrefab;
    public Vector3 spawnXRange;
    public Vector3 spawnYRange;
    private void Awake()
    {
        spawnXRange = transform.position;
        spawnYRange = transform.position;
    }

    public void SpawnBullets(int currentRound)
    {
        for (int i = 0; i < currentRound; i++)
        {
            Vector3 position = new Vector3(transform.position.x + Random.Range(-currentRound / 2f,currentRound / 2f), transform.position.y + Random.Range(-currentRound / 2f,currentRound / 2f), 0);
            Instantiate(bulletPrefab, position, Quaternion.identity);
        }
    }
}
