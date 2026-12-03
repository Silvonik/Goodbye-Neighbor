using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] float interactRange = 2.25f;
    [SerializeField] float pickupSpeed = 25f;
    [SerializeField] Transform dropPoint;
    
    private bool holdingItem = false;

    private GameObject itemGO;
    private Rigidbody itemRB;

    [SerializeField] float longThrow = 4f;
    [SerializeField] float shortThrow = 2f;
    [SerializeField] float minHoldTime = 3f;

    private bool isHoldingMouse;
    private float holdStartTime; 

    void Start()
    {
        
    }


    void Update()
    {
        handleInteraction();

        if (Input.GetMouseButtonDown(1) && holdingItem == true)
        {
            holdStartTime = Time.time;
            isHoldingMouse = true;
            Debug.Log("pressDown");
        }
        if (Input.GetMouseButtonUp(1) && holdingItem == true && isHoldingMouse == true)
        {
            isHoldingMouse = false;
            float holdDuration = Time.time - holdStartTime;
            Debug.Log(holdDuration);

            if (holdDuration >= minHoldTime)
            {
                dropItem(longThrow);
                Debug.Log("long");
            }
            else
            {
                dropItem(shortThrow);
                Debug.Log("short");
            }
        }
    }

    void LateUpdate()
    {
        if (holdingItem == true && itemGO != null & itemRB != null){
            itemGO.transform.rotation = Quaternion.Lerp(itemGO.transform.rotation, itemGO.GetComponent<Item>().holdPoint.rotation, Time.deltaTime * pickupSpeed);
            itemGO.transform.position = Vector3.Lerp(itemGO.transform.position, itemGO.GetComponent<Item>().holdPoint.position, Time.deltaTime * pickupSpeed); 
        }
    }

    void handleInteraction()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                if (Input.GetKeyDown(KeyCode.F) && hit.collider.GetComponent<Item>())
                {   
                    itemGO = hit.collider.gameObject;
                    itemRB = hit.rigidbody;
                    itemRB.transform.SetParent(hit.collider.GetComponent<Item>().holdPoint);

                    itemRB.isKinematic = true;
                    holdingItem = true;
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                        
                }
            }
        }
    }

    void dropItem(float throwForce)
    {
        holdingItem = false;
        itemRB.isKinematic = false;
        itemRB.transform.SetParent(null);
        itemGO.transform.rotation = dropPoint.rotation;
        itemGO.transform.position = dropPoint.position;

        Vector3 foward = Camera.main.transform.forward;
        itemRB.AddForce(foward * throwForce, ForceMode.Impulse);
    }
}
