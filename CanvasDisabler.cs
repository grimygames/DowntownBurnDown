using UnityEngine;
using UnityEngine.UI;

public class CanvasDisabler : MonoBehaviour
{
		  public GameObject targetCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	    public void DisableCanvas()
    {
        if (targetCanvas != null)
        {
            targetCanvas.SetActive(false);
            Debug.Log("Canvas disabled: " + targetCanvas.name);
        }
    }
}
