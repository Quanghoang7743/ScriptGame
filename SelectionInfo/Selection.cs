using UnityEngine;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject interaction_Info_UI;
    public Text interaction_text;

    [Header("Player References")]
    public GameObject player;
    public Transform holdPos;

    [Header("Settings")]
    public float interactionRange = 3f;

    private GameObject heldObj;
    private Rigidbody heldObjRb;
    private int LayerNumber;

    private void Start()
    {
        if (interaction_Info_UI != null) interaction_Info_UI.SetActive(false);


        LayerNumber = LayerMask.NameToLayer("holdLayer");
        if (LayerNumber == -1) LayerNumber = 0;
    }

    void Update()
    {

        if (heldObj != null && heldObj.Equals(null))
        {
            heldObj = null;
            heldObjRb = null;
            if (interaction_Info_UI != null) interaction_Info_UI.SetActive(false);
            return;
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // Biến tạm để lưu vật phẩm tìm thấy
        InteractionMovement interactableItem = null;

        if (Physics.Raycast(ray, out hit, interactionRange))
        {
            interactableItem = hit.transform.GetComponentInParent<InteractionMovement>();



            if (interactableItem != null && heldObj == null)
            {
                interaction_Info_UI.SetActive(true);

                if (interaction_text != null)
                    interaction_text.text = interactableItem.GetItemName();
            }
            else
            {
                interaction_Info_UI.SetActive(false);
            }
        }
        else
        {
            interaction_Info_UI.SetActive(false);
        }


        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObj == null)
            {

                if (interactableItem != null)
                {
                    PickupObject(interactableItem.gameObject);
                }
            }
            else
            {

                DropObject();
            }
        }


    }

    void PickupObject(GameObject obj)
    {
        heldObj = obj;
        heldObjRb = obj.GetComponent<Rigidbody>();


        if (heldObjRb != null)
        {
            heldObjRb.isKinematic = true;
            heldObjRb.useGravity = false;

            heldObjRb.freezeRotation = true;
        }


        heldObj.transform.SetParent(holdPos);


        heldObj.transform.localPosition = Vector3.zero;
        heldObj.transform.localRotation = Quaternion.identity;


        heldObj.layer = LayerNumber;

        Physics.IgnoreCollision(heldObj.GetComponent<Collider>(), player.GetComponent<Collider>(), true);

        interaction_Info_UI.SetActive(false);
    }

    void DropObject()
    {

        Physics.IgnoreCollision(heldObj.GetComponent<Collider>(), player.GetComponent<Collider>(), false);

        heldObj.layer = 0;

        if (heldObjRb != null)
        {
            // Bật lại vật lý
            heldObjRb.isKinematic = false;
            heldObjRb.useGravity = true;
            heldObjRb.freezeRotation = false;

            // (Tùy chọn) Thêm lực ném nhẹ
            heldObjRb.AddForce(Camera.main.transform.forward * 2f, ForceMode.Impulse);
        }

        heldObj.transform.SetParent(null);

        heldObj = null;
        heldObjRb = null;
    }
}