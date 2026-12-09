using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // 用到 LoadScene() 時必須加上這行

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    float jumpForce = 550.0f;   // 跳躍力道（講義 List6-1）
    float walkForce = 30.0f;    // 左右移動力道
    float maxWalkSpeed = 2.0f;  // 最大走路速度
    bool isGrounded = false;    // 是否站在雲上

    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 跳躍：按 Space 且腳踩在雲上才能跳（防止空中連跳，講義 9-10-6）
        // 講義原本用 velocity.y == 0 判斷，但站在雲上時 y 速度常常有極小的誤差，
        // 不會剛好等於 0，導致按了跳不起來，所以改用「腳底有沒有碰到東西」來判斷
        if (Input.GetKeyDown(KeyCode.Space) && this.isGrounded)
        {
            this.rigid2D.AddForce(transform.up * this.jumpForce);
            this.isGrounded = false;
        }

        // 左右移動：右鍵 key = 1，左鍵 key = -1
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        // 角色速度
        float speedx = Mathf.Abs(this.rigid2D.linearVelocity.x);

        // 速度限制：未達最大速度才繼續給力
        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForce);
        }

        // 依移動方向翻轉角色（localScale.x = ±1）
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 根據角色速度調整動畫速度（不動時動畫停止）
        this.animator.speed = speedx / 2.0f;

        // 跑出畫面（掉下去）就重新開始
        if (transform.position.y < -10)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    // 持續碰到雲時：碰撞點的法線朝上（代表是踩在上面，不是撞到側邊）就算站在地上
    void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                this.isGrounded = true;
                return;
            }
        }
    }

    // 離開雲時就不算站在地上
    void OnCollisionExit2D(Collision2D collision)
    {
        this.isGrounded = false;
    }

    // 碰到終點旗（旗子的 Collider 勾選 Is Trigger）
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("終點");
        SceneManager.LoadScene("ClearScene");
    }
}
