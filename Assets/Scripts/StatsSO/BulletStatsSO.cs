using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletStatsSO", menuName = "ScriptableObjects/BulletStatsSO")]
public class BulletStatsSO : ScriptableObject
{
    [Header("Bullet Stats")] 
    public float Speed = 3f;
    public float lifeTime = 5f;
    // 특수 불릿을 위해서는 어떤 정보가 필요할까?
}
