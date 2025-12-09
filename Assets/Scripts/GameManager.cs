using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Manager Infos")] 
    [Range(1,10)]public int round = 1;
    public bool isPlay = true;
    
    [Header("Canvas Infos")]
    public Canvas endGameCanvas;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI scoreText;
    
    [Header("Player Infos")]
    public GameObject player;
    public PlayerState playerState;

    [Header("Bullet Infos")] 
    public GameObject[] bulletSpawners;
    public BulletSpawnController[] bulletSpawnControllers;
    public float SpawnCoolTime = 5f;
    public float SpawnCount = 0f;
    
    private void Start()
    {
        // 플레이어 찾기
        player = GameObject.FindGameObjectWithTag("Player");
        playerState = player.GetComponent<PlayerState>();
        
        // 숨기기
        endGameCanvas.enabled = false;
        
        // 불릿 스폰들 저장
        bulletSpawnControllers = new BulletSpawnController[bulletSpawners.Length];
        
        for (int i = 0; i < bulletSpawners.Length; i++)
        {
            bulletSpawnControllers[i] = bulletSpawners[i].GetComponent<BulletSpawnController>();
        }
    }

    private void Update()
    {
        if (isPlay)
        {
            // 점수 추가
            updateScore();
        
            // 라운드 업데이트
            updateRound(playerState.Score);
        
            // 불릿 스폰
            SpawnCount += Time.deltaTime;

            if (SpawnCount >= SpawnCoolTime)
            {
                for (int i = 0; i < bulletSpawnControllers.Length; i++)
                {
                    bulletSpawnControllers[i].SpawnBullets(round);
                }

                SpawnCount = 0f;
            }
        }
        
    }

    private void LateUpdate()
    {
        // 플레이어가 사망 상태라면
        if (!playerState.isAlive)
        {
            Debug.Log("Game Over");
            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
            playerRb.velocity = Vector2.zero;
            isPlay = false;
            // 사망 화면 띄워주기
            endGameCanvas.enabled = true;
        }
    }

    private void updateScore()
    {
        playerState.updateScore(Time.deltaTime * round * 0.03f);
        scoreText.text = "Score: " + (int)playerState.Score;
    }
    
    private void updateRound(float Score)
    {
        if (Score % 10 > round && round < 10)
        {
            round++;
            roundText.text = "Round:" + round;
        }
    }
}
