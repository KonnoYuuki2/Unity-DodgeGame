using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 플레이어의 이동, 데미지를 받음 등의 플레이어의 주된 행동 처리
public class PlayerController : MonoBehaviour
{
     [Header("Controller Infos")]
     private Rigidbody2D rb2d;
     private PlayerState playerState;

     private void Start()
     {
          rb2d = GetComponent<Rigidbody2D>();
          playerState = GetComponent<PlayerState>();
     }

     public void OnMove(InputAction.CallbackContext context)
     {
          if (playerState.isAlive)
          {
               Vector2 move = context.ReadValue<Vector2>();
          
               rb2d.velocity = move * playerState.Speed;
          }
          
     }
}
