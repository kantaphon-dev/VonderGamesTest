using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStat : MonoBehaviour
{
    private float _currentHP = 100f;
    [SerializeField] private Image _healthBar;

    void Update()
    {
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        bool isEnemyFound = (enemy != null);
        if (!isEnemyFound)
        {
            Heal();
        }
        if (_currentHP <= 0)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    public void TakeDamage(int damage)
    {
        _currentHP -= damage;
        _healthBar.fillAmount = _currentHP/100;
    }

    public void Heal()
    {
        _currentHP = 100;
        _healthBar.fillAmount = _currentHP/100;
    }


}
