using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BulletController : MonoBehaviour
{
    [Header("BulletController Infos")] 
    public Rigidbody2D rb;
    public BulletStatsSO bulletStats;
    public GameObject Player;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        Player = GameObject.FindGameObjectWithTag("Player");

        // 불릿을 플레이어의 위치만이 아닌 다른 부분으로도 산개 시켜야만 한다.
        Vector3 RandomPosition = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
        Vector3 pos = ((Player.transform.position - transform.position) + RandomPosition).normalized * bulletStats.Speed;
        rb.velocity = pos;
        
        Destroy(gameObject, bulletStats.lifeTime);
    }
}
