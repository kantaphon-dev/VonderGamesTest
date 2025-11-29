using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject _bullet;
    [SerializeField] private Transform _firePoint;
    private int _attackPenalty = 10;

    private InventoryManager _inventoryManager;

    void Start()
    {
        _inventoryManager = FindObjectOfType<InventoryManager>(); 
        if (_inventoryManager == null)
        {
            Debug.LogError("Can't Find Inventory Manager");
        }
    }

    public void Fire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return; 
            }
            else
            {
            PlayerStat playerStat = gameObject.GetComponent<PlayerStat>();
            playerStat.TakeDamage(_attackPenalty);

            Bullet bul = _bullet.GetComponent<Bullet>();
            GameObject bulletClone = Instantiate(_bullet, _firePoint.position, Quaternion.identity);
            bulletClone.GetComponent<Rigidbody2D>().velocity = _firePoint.right * bul.bulletSpeed; 
            }
            
        }
    }
}
