using UnityEngine;

// Keeps the whole scene on screen whatever the window size, without showing past its edges
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    public float levelWidth = 19.2f;   // 480 px * 4 / 100
    public float levelHeight = 10.88f; // 272 px * 4 / 100

    Camera cam;
    int lastW, lastH;

    void Awake() { cam = GetComponent<Camera>(); Fit(); }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH) Fit();
    }

    void Fit()
    {
        lastW = Screen.width; lastH = Screen.height;
        float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
        cam.orthographicSize = Mathf.Min(levelHeight / 2f, levelWidth / 2f / aspect);
    }
}
