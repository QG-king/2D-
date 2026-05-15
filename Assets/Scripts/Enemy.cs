using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour {
    [SerializeField]
    private Transform exitPoint;
    [SerializeField]
    private Transform[] wayPoints;
    [SerializeField]
    private float navigationUpdate;
    [SerializeField]
    private int healthPoints;
    [SerializeField]
    private int rewardAmount;

    private int target = 0;
    private Transform enemy;
    private Collider2D enemyCollider;
    private Animator anim;
    private float navigationTime = 0;
    private bool isDead = false;

    public bool IsDead
    {
        get { return isDead; }
    }

	void Start () {
        enemy = GetComponent<Transform>();
        enemyCollider = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        GameManager.Instance.RegisterEnemy(this);
	}
	
	void Update () {
		if (wayPoints != null && !isDead)
        {
            navigationTime += Time.deltaTime;
            if(navigationTime > navigationUpdate)
            {
                if(target < wayPoints.Length)
                {
                    enemy.position = Vector2.MoveTowards(enemy.position, wayPoints[target].position, navigationTime);
                }
                else
                {
                    enemy.position = Vector2.MoveTowards(enemy.position, exitPoint.position, navigationTime);
                }
                navigationTime = 0;
            }
        }
	}

    void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (isDead)
            return;

        if (collider2D.tag == "checkpoint")
            target += 1;
        else if (collider2D.tag == "Finish")
        {
            Escape();
        }
        else if(collider2D.tag == "projectile")
        {
            Projectile newP = collider2D.gameObject.GetComponent<Projectile>();
            if (newP != null)
            {
                enemyHit(newP.AttackStrength);
            }
        }
    }

    public void Escape()
    {
        if (isDead)
            return;

        Debug.Log("Enemy escaped!");
        isDead = true;
        enemyCollider.enabled = false;
        
        if (GameManager.Instance.EnemyList.Contains(this))
        {
            GameManager.Instance.EnemyList.Remove(this);
        }
        
        GameManager.Instance.RoundEscaped += 1;
        GameManager.Instance.TotalEscape += 1;
        GameManager.Instance.isWaveOver();
        
        Destroy(gameObject);
    }

    public void enemyHit(int hitPoints)
    {
        if (isDead)
            return;

        if(healthPoints - hitPoints > 0)
        {
            healthPoints -= hitPoints;
            anim.Play("Hurt");
            GameManager.Instance.AudioSource.PlayOneShot(SoundManager.Instance.Hit);
        }
        else
        {
            anim.SetTrigger("didDie");
            die();
        }
    }

    public void die()
    {
        if (isDead)
            return;

        Debug.Log("Enemy died!");
        isDead = true;
        enemyCollider.enabled = false;
        
        if (GameManager.Instance.EnemyList.Contains(this))
        {
            GameManager.Instance.EnemyList.Remove(this);
        }
        
        GameManager.Instance.TotalKilled += 1;
        GameManager.Instance.AudioSource.PlayOneShot(SoundManager.Instance.Death);
        GameManager.Instance.AddMoney(rewardAmount);
        GameManager.Instance.isWaveOver();
        
        Destroy(gameObject, 2f);
    }
}
