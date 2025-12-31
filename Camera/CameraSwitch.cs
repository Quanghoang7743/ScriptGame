using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    [Header("Camera Setup")]
    public GameObject tppCamera;
    public GameObject fppCamera;

    [Header("Key Settings")]
    public KeyCode switchKey = KeyCode.V;

    [Header("UI & Managers")]
    public GameObject crosshairUI;
    public GameObject keyUI;  
    public GameObject selectionManagerGO;

    private bool isThirdPerson = false;

   void Start()
    {
        SetFPP();
    }

    void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            isThirdPerson = !isThirdPerson;
            
            if (isThirdPerson)
            {
                SetTPP();
            }
            else
            {
                SetFPP();
            }
        }
    }

    void SetFPP()
    {
        fppCamera.SetActive(true);
        tppCamera.SetActive(false);

        if (crosshairUI != null) crosshairUI.SetActive(true);
        
        if (selectionManagerGO != null) selectionManagerGO.SetActive(true);
        
    }

    void SetTPP()
    {
        tppCamera.SetActive(true);
        fppCamera.SetActive(false);

        if (crosshairUI != null) crosshairUI.SetActive(false);
        
        if (selectionManagerGO != null) selectionManagerGO.SetActive(false);
        
        if (keyUI != null) keyUI.SetActive(false);
    }
}
