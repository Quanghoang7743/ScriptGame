using NUnit.Framework;
using UnityEngine;

public class InventorySystems : MonoBehaviour
{
    public static InventorySystems instance { get; set;}

    public GameObject inventoryUI;
    public bool isOpen;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        } else
        {
            instance = this;
        }
    }

    void Start()
    {
        isOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) && !isOpen)
        {
            inventoryUI.SetActive(true);
            isOpen = true;
        } else if (Input.GetKeyDown(KeyCode.I) && isOpen)
        {
            inventoryUI.SetActive(false);
            isOpen = false;
        }
    }
}
