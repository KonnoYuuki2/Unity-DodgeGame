using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "ScriptableObjects/PlayerStatsSO")]
public class PlayerStatsSO : ScriptableObject
{
    [Header("Player Stats")] 
    public bool isAlive = true;
    public float Score = 0f;
    public float Speed = 5f;

    // 임시 데이터
    [Header("Special Attack")] 
    public int SpecialAttackCount = 0;
    public int MaxSpecialAttackCount = 3;
    
}
