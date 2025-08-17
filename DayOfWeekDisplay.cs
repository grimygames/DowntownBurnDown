using UnityEngine;
using System;
using TMPro; // If using TextMeshPro (recommended)
using UnityEngine.UI; // If using older UI elements

public class DayOfWeekDisplay : MonoBehaviour
{
    public TMP_Text dayOfWeekTextTMP;
    public Color sundayColor = Color.red;
    public Color mondayColor = Color.yellow;
    public Color tuesdayColor = Color.green;
    public Color wednesdayColor = Color.blue;
    public Color thursdayColor = Color.cyan;
    public Color fridayColor = Color.magenta;
    public Color saturdayColor = Color.gray;

    public Image backgroundImage;

    void Start()
    {
        SetBackgroundAndDay();
    }

    public void SetBackgroundAndDay()
    {
        DayOfWeek today = DateTime.Now.DayOfWeek;
        string dayName = today.ToString();
        Color backgroundColor = Color.white; // Default color (just in case)

        if (backgroundImage != null)
        {
            switch (today)
            {
                case DayOfWeek.Sunday:
                    backgroundImage.color = sundayColor;
                    backgroundColor = sundayColor; // Store the color for the debug log
                    break;
                case DayOfWeek.Monday:
                    backgroundImage.color = mondayColor;
                    backgroundColor = mondayColor;
                    break;
                case DayOfWeek.Tuesday:
                    backgroundImage.color = tuesdayColor;
                    backgroundColor = tuesdayColor;
                    break;
                case DayOfWeek.Wednesday:
                    backgroundImage.color = wednesdayColor;
                    backgroundColor = wednesdayColor;
                    break;
                case DayOfWeek.Thursday:
                    backgroundImage.color = thursdayColor;
                    backgroundColor = thursdayColor;
                    break;
                case DayOfWeek.Friday:
                    backgroundImage.color = fridayColor;
                    backgroundColor = fridayColor;
                    break;
                case DayOfWeek.Saturday:
                    backgroundImage.color = saturdayColor;
                    backgroundColor = saturdayColor;
                    break;
            }

            // Debug Log:  Use ColorUtility.ToHtmlStringRGB to get the color in hex format
            Debug.Log("Background color is: #" + ColorUtility.ToHtmlStringRGB(backgroundColor));

        }
        else
        {
            Debug.LogError("Background Image not assigned in the Inspector!");
        }

        if (dayOfWeekTextTMP != null)
        {
            dayOfWeekTextTMP.text = dayName;
        }

        else
        {
            Debug.LogError("DayOfWeek Text component not assigned in the Inspector!");
        }

        Debug.Log("Today is: " + dayName);
    }
}