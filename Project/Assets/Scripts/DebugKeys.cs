using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugKeys : MonoBehaviour
{
    public Camera mainCamera;
    public float zoomedOutSize = 20f;
    private float originalSize;
    private bool isZoomedOut = false;


    private bool isGodMode = false;
    //public HeroStats heroStats;
    void Start()
    {
        mainCamera = Camera.main;

        if (mainCamera != null)
        {
            originalSize = mainCamera.orthographicSize;
            //Debug.Log("Main camera assigned: " + mainCamera.name);
        }
        else
        {
            Debug.LogWarning("No camera found in scene at Start()");
        }

        
    }

    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera != null)
            {
                originalSize = mainCamera.orthographicSize;
                //Debug.Log("Main camera assigned at runtime: " + mainCamera.name);
            }
        }

        // F1 - Reload scene
        if (Input.GetKeyDown(KeyCode.F1))
        {
            //Debug.Log("F1 pressed: Reloading scene...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // F2 - Toggle zoom out
        if (Input.GetKeyDown(KeyCode.F2))
        {
            if (mainCamera != null)
            {
                isZoomedOut = !isZoomedOut;

                float targetSize = isZoomedOut ? zoomedOutSize : originalSize;
                mainCamera.orthographicSize = targetSize;

                Debug.Log("F2 pressed: Zoom " + (isZoomedOut ? "OUT to " + zoomedOutSize : "IN to " + originalSize));
            }
            else
            {
                Debug.LogWarning("F2 pressed: Main Camera is not assigned!");
            }
        }

        /*
        god mode
        player health: 100
        player speed: x2
        */

        // F3 - Toggle God Mode
        if (Input.GetKeyDown(KeyCode.F3))
        {
            isGodMode = !isGodMode;

            HeroStats hero = FindObjectOfType<HeroStats>();
            if (hero != null)
            {

                hero.IsGodMode = isGodMode;
                if (isGodMode)
                {
                    
                    Debug.Log("F3: God Mode ENABLED");
                }
                else
                {
                    
                    Debug.Log("F3: God Mode DISABLED");
                }
            }
            else
            {
                Debug.LogWarning("F3: HeroStats not found!");
            }
        }
    }
}
