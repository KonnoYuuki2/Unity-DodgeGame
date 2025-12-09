using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [Header("Player State")] 
    public PlayerStatsSO playerStatSO;
    
    public bool isAlive;
    public float Score;
    public float Speed;

    // 임시 데이터
    [Header("Special Attack")] 
    public int SpecialAttackCount;
    public int MaxSpecialAttackCount;

    private void Awake()
    {
        // playerStatSO의 내부를 직접 변경하게 되면 게임이 종료된 후 이를 리셋하기위해서는 다시 접근해야한다.
        // 그렇기에 일단은 임시로 State에 모든 상태를 저장하여 변경하는 방식을 채택하고자 한다.
        isAlive = playerStatSO.isAlive;
        Score = playerStatSO.Score;
        Speed = playerStatSO.Speed;
        SpecialAttackCount = playerStatSO.SpecialAttackCount;
        MaxSpecialAttackCount = playerStatSO.MaxSpecialAttackCount;
    }

    public void updateScore(float inputValue)
    {
        Score += inputValue;
    }
    
    public void dead()
    {
        Debug.Log("Dead");
        isAlive = false;
    }
}
