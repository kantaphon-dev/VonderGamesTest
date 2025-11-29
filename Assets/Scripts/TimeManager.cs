using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }
    [SerializeField] private Text _dayTimeText;
    [SerializeField] private Text _dayText;
    [SerializeField] private Text _dayAmountText;

    private enum DayTime { Morning, Afternoon, Evening }
    private enum DayName { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday};
    private DayTime _currentDayTime = DayTime.Morning;
    private DayName _currentDayName = DayName.Monday;
    private int _dayTimeCounter = 1;
    private int _currentDayAmount = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    
    public void DayTimeChange()
    {
        DayTime[] dayTimeValues = (DayTime[])Enum.GetValues(typeof(DayTime));
        DayName[] dayNamesValues = (DayName[])Enum.GetValues(typeof(DayName));

        int nextDayTimeIndex = ((int)_currentDayTime + 1) % dayTimeValues.Length;
        int nextDayNameIndex = ((int)_currentDayName + 1) % dayNamesValues.Length;

        _dayTimeCounter++;

        if (_dayTimeCounter > 3)
        {   
            _dayTimeCounter = 1;
            _currentDayAmount++;

            _currentDayName = dayNamesValues[nextDayNameIndex];
            _dayText.text = _currentDayName.ToString();

            _dayAmountText.text = $"DAY : {_currentDayAmount.ToString()}";
        }

        _currentDayTime = dayTimeValues[nextDayTimeIndex];
        _dayTimeText.text = _currentDayTime.ToString();
    }
}
