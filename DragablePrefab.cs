using UnityEngine;
using UnityEngine.SceneManagement;

public class DragablePrefab : MonoBehaviour
{
    public string positionPlayerPrefsKey = "prefabPosition";

    private Vector3 originalPosition;
    private bool isDragging = false;
    private Camera mainCamera;
    private Renderer rendererComponent;
    private Collider colliderComponent;

    public BoxCollider2D myCollider;

    private void Awake()
    {
        mainCamera = Camera.main;
        rendererComponent = GetComponent<Renderer>();
        colliderComponent = GetComponent<Collider>();
    }

    void Start()
    {
        if (PlayerPrefs.HasKey(positionPlayerPrefsKey + gameObject.name.Replace("(Clone)", "")))
        {
            try
            {
                Vector3 savedPosition = JsonUtility.FromJson<Vector3>(PlayerPrefs.GetString(positionPlayerPrefsKey + gameObject.name.Replace("(Clone)", "")));
                transform.position = savedPosition;
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error loading saved position: " + e.Message);
            }
        }

        originalPosition = transform.position;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("No Main Camera Found!");
        }
    }

    void OnMouseDown()
    {
        isDragging = true;
    }

    void OnMouseUp()
    {
        isDragging = false;
        PlayerPrefs.SetString(positionPlayerPrefsKey + gameObject.name.Replace("(Clone)", ""), JsonUtility.ToJson(transform.position));
    }

    void Update()
    {
        if (isDragging)
        {
            if (mainCamera != null)
            {
                Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                mousePosition.z = transform.position.z;

                // Get screen boundaries in world space
                Vector3 screenBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, mainCamera.nearClipPlane));
                Vector3 objectExtents = rendererComponent.bounds.extents;

                // Clamp the position
                mousePosition.x = Mathf.Clamp(mousePosition.x, -screenBounds.x + objectExtents.x, screenBounds.x - objectExtents.x);
                mousePosition.y = Mathf.Clamp(mousePosition.y, -screenBounds.y + objectExtents.y, screenBounds.y - objectExtents.y);

                transform.position = mousePosition;
            }
            else
            {
                Debug.LogWarning("Main camera is null. Cannot drag.");
            }
        }
        if (SceneManager.GetActiveScene().name == "home")
        {
            if (myCollider != null) myCollider.enabled = true;
            if (rendererComponent != null) rendererComponent.enabled = true;
        }
        else
        {
            if (myCollider != null) myCollider.enabled = false;
            if (rendererComponent != null) rendererComponent.enabled = false;
        }
    }
}