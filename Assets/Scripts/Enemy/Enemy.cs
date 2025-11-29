using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private protected int _maxHealth;
    protected int _currentHealth;

    [SerializeField] private float _chaseSpeed;
    [SerializeField]private float chaseRange;
    private Rigidbody2D _rb;
    private Transform _playerTarget;
    private PlayerStat _playerStat;
    protected virtual void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            _playerTarget = playerObject.transform;
            _playerStat = playerObject.GetComponent<PlayerStat>();
        }
        else
        {
            Debug.LogError("Can't Find Player Object");
        }

        gameObject.tag = "Enemy";
        _currentHealth = _maxHealth;
    }
    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, _playerTarget.position);

        if (_playerTarget != null && _rb != null)
        {
            if (distanceToPlayer <= chaseRange)
            {
                Vector3 directionToPlayer = _playerTarget.position - transform.position;
                _rb.velocity = directionToPlayer.normalized * _chaseSpeed;
            }
            else
            {
                _rb.velocity = Vector2.zero;
                _playerStat.Heal();
            }
        }
        else if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
        }
    }
    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(this.gameObject);
    }


}
