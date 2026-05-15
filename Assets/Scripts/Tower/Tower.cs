﻿﻿﻿using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour {

    [SerializeField]
    private float timeBetweenAttacks;
    [SerializeField]
    private float attackRange;
    [SerializeField]
    private Projectile projectile;
    [SerializeField]
    private float projectileSpeed = 10f;
    private Enemy targetEnemy = null;
    private float attackCounter;

	void Start () {
        attackCounter = 0f;
	}
	
	void Update () {
        attackCounter -= Time.deltaTime;

        if (targetEnemy == null || targetEnemy.IsDead)
        {
            targetEnemy = GetClosestEnemyInRange();
        }
        else
        {
            if (Vector2.Distance(transform.position, targetEnemy.transform.position) > attackRange)
            {
                targetEnemy = null;
            }
            else if (attackCounter <= 0f)
            {
                Attack();
                attackCounter = timeBetweenAttacks;
            }
        }
	}

    public void Attack()
    {
        if (targetEnemy == null || targetEnemy.IsDead)
            return;

        Projectile newProjectile = Instantiate(projectile);
        newProjectile.transform.position = transform.position;

        if(newProjectile.ProjectileType == ProjectileType.arrow)
        {
            GameManager.Instance.AudioSource.PlayOneShot(SoundManager.Instance.Arrow);
        } else if(newProjectile.ProjectileType == ProjectileType.fireball)
        {
            GameManager.Instance.AudioSource.PlayOneShot(SoundManager.Instance.Fireball);
        } else if (newProjectile.ProjectileType == ProjectileType.rock)
        {
            GameManager.Instance.AudioSource.PlayOneShot(SoundManager.Instance.Rock);
        }

        Rigidbody2D rb = newProjectile.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = newProjectile.gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        Vector2 direction = (targetEnemy.transform.position - transform.position).normalized;
        rb.velocity = direction * projectileSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        newProjectile.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        Destroy(newProjectile.gameObject, 3f);
    }

    private List<Enemy> GetEnemiesInRange()
    {
        List<Enemy> enemiesInRange = new List<Enemy>();

        if (GameManager.Instance == null || GameManager.Instance.EnemyList == null) 
            return enemiesInRange;

        foreach (Enemy enemy in GameManager.Instance.EnemyList)
        {
            if (enemy != null && !enemy.IsDead)
            {
                if (Vector2.Distance(transform.position, enemy.transform.position) <= attackRange)
                {
                    enemiesInRange.Add(enemy);
                }
            }
        }
        return enemiesInRange;
    }

    private Enemy GetClosestEnemyInRange()
    {
        Enemy closestEnemy = null;
        float smallestDistance = float.PositiveInfinity; 

        foreach(Enemy enemy in GetEnemiesInRange())
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if(distance < smallestDistance)
            {
                smallestDistance = distance;
                closestEnemy = enemy;
            }
        }
        return closestEnemy;
    }
}
