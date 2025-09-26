using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AzarashiController : MonoBehaviour
{
    Rigidbody2D rb2d;
    Animator animator;
    float angle;
    bool isDead;

    public float maxHeight;
    public float flapVelocity;
    public float relativeVelocityX;
    public GameObject sprite;

    public bool IsDead()
    {
        return isDead;
    }

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = sprite.GetComponent<Animator>();
    }

    void Update()
    {
        //最高高度に達していない場合に限りタップの入力を受け付ける
        if (Input.GetButtonDown("Fire1") && transform.position.y < maxHeight)
        {
            Flap();
        }

        //角度を反映
        ApplyAngle();

        //angleが水平以上だったら、アニメーターのflapフラグをtrueにする
        animator.SetBool("flap", angle >= 0.0f && !isDead);
    }

    public void Flap()
    {
        //死んだら羽ばたけない
        if (isDead) return;

        //重力が聞いていないときは操作しない
        if (rb2d.bodyType == RigidbodyType2D.Kinematic) return;

        //Velocityを直接買い替えて上方向に加速
        rb2d.linearVelocity = new Vector2(0.0f, flapVelocity);
    }

    void ApplyAngle()
    {
        //現在の速度、相対速度から進んでいる角度を求める
        float targetAngle;

        //死亡したら常にひっくり返る
        if (isDead)
        {
            targetAngle = 180.0f;
        }
        else
        {
            targetAngle = Mathf.Atan2(rb2d.linearVelocity.y, relativeVelocityX) * Mathf.Rad2Deg;
        }

        //回転アニメをスムージング
        angle = Mathf.Lerp(angle, targetAngle, Time.deltaTime + 10.0f);

        //Rotationを反映
        sprite.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, angle);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        Camera.main.SendMessage("Clash");

        //何かにぶつかったら死亡フラグを立てる
        isDead = true;
    }

    public void SetSteerActive(bool active)
    {
        //Rigidbodyのオン、オフを切り替える
        if (active)
        {
            rb2d.bodyType = RigidbodyType2D.Dynamic;
        }
        else
        {
            rb2d.bodyType = RigidbodyType2D.Kinematic;
        }
        
    }
}
