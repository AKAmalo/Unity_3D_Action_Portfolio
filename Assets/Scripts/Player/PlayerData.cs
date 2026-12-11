using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerData",
    menuName = "Game Data/Player Data")]

public class PlayerData : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float runSpeed = 8f;

    [Header("Jump")]
    public float jumpForce = 5f;

    [Header("Air")]
    public float airAcceleration = 30f;   // 공중 입력 가속도 (m/s²)
    public float airDrag = 3f;            // 입력 없을 때 공중 감속 (m/s²), 0이면 관성 완전 유지

    // 코요테 타임
    public float coyoteTime = 0.1f;

    // 점프 버퍼
    public float jumpBufferTime = 0.1f;

    [Header("Fall")]
    // 공중 판정 유예
    public float fallGraceTime = 0.12f;

    // Hard Landing 기준
    public float hardLandingThreshold = -7f;

    [Header("Dash")]
    public float dashSpeed = 15f;

    // 대쉬 쿨다운
    public float dashCooldown = 1f;
    // 대시 입력 유지 시간 (이 시간 지나면 입력 무효)
    public float dashBufferTime = 0.15f;
}
