using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;


public class PlayerCtrl : MonoBehaviour
{
    public CharacterController charCtrl;
    public Animator animator;

    public float speed = 5f;
    public float jumpForce = 6f;
    public float gravity = -20f;

    float yVelocity;

    void Awake()
    {
        if (charCtrl == null) charCtrl = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        bool isGrounded = charCtrl.isGrounded;
        if (isGrounded && yVelocity < 0f)
            yVelocity = -2f; // 貼地

        // === 讀 WASD（每幀）===
        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1f;
        if (Keyboard.current.sKey.isPressed) input.y -= 1f;

        if (Keyboard.current.aKey.isPressed) input.x = -1f;
        else if (Keyboard.current.dKey.isPressed) input.x = 1f;

        bool isMoving = input != Vector2.zero;

        // === 跳躍（空白鍵）===
        if (isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            yVelocity = jumpForce;

        // === 重力 ===
        yVelocity += gravity * Time.deltaTime;

        // === 合成移動向量（重點：y 放 yVelocity）===
        Vector3 move = new Vector3(input.x, yVelocity, input.y);

        // 轉向只看水平
        if (isMoving)
            transform.rotation = Quaternion.LookRotation(new Vector3(input.x, 0f, input.y));

        //  一定要用 Move 才能跳
        charCtrl.Move(move * speed * Time.deltaTime);

        // 動畫：Jump 跟 Run 共用 run（你要的）
        if (animator != null)
            animator.SetBool("isRun", isMoving);
    }
}
