using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConversationTrigger : MonoBehaviour
{
    public GameObject conversationPanel;
    public TMP_Text conversationText;
    public List<string> conversationLines;
    public float typingSpeed = 0.05f;
    public UnityEvent onConversationEnd;

    private int currentLineIndex = 0;
    private bool isConversationActive = false;
    private float originalTimeScale;
    private Coroutine typingCoroutine;
    private Camera mainCamera;
	
	public Button dismissButton;

    public bool IsConversationOngoing { get; private set; }

    void Start()
    {
        conversationPanel.SetActive(false);
        if (conversationLines == null)
        {
            conversationLines = new List<string>();
        }
        mainCamera = Camera.main;
		
		        if (dismissButton != null) {
            dismissButton.onClick.AddListener(OnDismissButtonClick);
        } else {
            Debug.LogError("Dismiss Button not assigned in the Inspector!");
        }
    }

    void Update() // Use Update for mouse click detection
    {
        if (Input.GetMouseButtonDown(0) && mainCamera != null) // Check for mouse click
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                if (!isConversationActive)
                {
                    StartConversation();
                }
                else
                {
                    HandleConversationAdvance();
                }
            } else if (isConversationActive) { // Click anywhere to continue
                HandleConversationAdvance();
            }
        } else if (isConversationActive && Input.GetMouseButtonDown(0)) { // Click anywhere to continue
            HandleConversationAdvance();
        }
    }

    private void HandleConversationAdvance()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            conversationText.text = conversationLines[currentLineIndex - 1];
            typingCoroutine = null;
        }
        else
        {
            DisplayNextLine();
        }
    }


    void StartConversation()
    {
        IsConversationOngoing = true;
        isConversationActive = true;
        originalTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        conversationPanel.SetActive(true);
        currentLineIndex = 0;
        DisplayNextLine();
    }

    void DisplayNextLine()
    {
        if (currentLineIndex < conversationLines.Count)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            conversationText.text = ""; // Clear text before typing
            typingCoroutine = StartCoroutine(TypeText(conversationLines[currentLineIndex]));
            currentLineIndex++;
        }
        else
        {
            EndConversation();
        }
    }

    IEnumerator TypeText(string textToType)
    {
        foreach (char letter in textToType.ToCharArray())
        {
            conversationText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
        typingCoroutine = null;
    }

    void EndConversation()
    {
        IsConversationOngoing = false;
        isConversationActive = false;
        Time.timeScale = originalTimeScale;
        conversationPanel.SetActive(false);

        onConversationEnd?.Invoke(); // Trigger the event if listeners are attached
    }

    public void AddConversationLines(List<string> newLines)
    {
        if (conversationLines == null)
        {
            conversationLines = new List<string>();
        }
        conversationLines.AddRange(newLines);
    }
	
	   public void OnDismissButtonClick()
    {
        EndConversation();
    }
}