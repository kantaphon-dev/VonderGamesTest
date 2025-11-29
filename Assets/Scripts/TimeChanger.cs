using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeChanger : MonoBehaviour
{
   private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.DayTimeChange();
            }
            else
            {
                Debug.LogError("Time Manager is null!");
            }
        }
    }
}
