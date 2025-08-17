using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI; // Required for Toggle

public class DateTimeDisplay : MonoBehaviour
{
    public TextMeshProUGUI dateTimeText;
    public Toggle toggle12Hour; // Assign your Toggle in the Inspector
    public string dateFormat = "MM/dd/yyyy";

    private void Start()
    {
        if (dateTimeText == null)
        {
            Debug.LogError("DateTime TextMeshProUGUI not assigned!");
            enabled = false;
            return;
        }

        if (toggle12Hour == null)
        {
            Debug.LogError("12-Hour Toggle not assigned!");
            enabled = false;
            return;
        }

        // Add a listener to the toggle's value changed event
        toggle12Hour.onValueChanged.AddListener(OnToggleValueChanged);

        UpdateDateTime(); // Initial update
    }

    private void OnToggleValueChanged(bool is12Hour)
    {
        UpdateDateTime(); // Update display when toggle changes
    }


    private void Update()
    {
       //You can remove this if you only want to update on toggle change.
       //If you keep this you can have a separate toggle to update every frame.
       //UpdateDateTime(); // Update every frame (adjust as needed)
    }

    private void UpdateDateTime()
    {
        DateTime currentDateTime = DateTime.Now;
        string formattedDate = currentDateTime.ToString(dateFormat);
        string formattedTime;

        if (toggle12Hour.isOn)
        {
            formattedTime = currentDateTime.ToString("hh:mm:ss tt"); // 12-hour format
        }
        else
        {
            formattedTime = currentDateTime.ToString("HH:mm:ss"); // 24-hour format
        }

        dateTimeText.text = $"{formattedDate} {formattedTime}";
    }
}