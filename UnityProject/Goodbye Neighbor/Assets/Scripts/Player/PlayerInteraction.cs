using NUnit.Framework;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] float interactRange = 2.25f;
    [SerializeField] float pickupSpeed = 25f;
    [SerializeField] Transform dropPoint;
    [SerializeField] Transform newDropPos;
    [SerializeField] Transform newJumpDropPos;
    
    private bool holdingItem = false;

    private GameObject itemGO;
    private Rigidbody itemRB;
    private string currentKeyColor;
    private bool hasKey;


    [SerializeField] float longThrow = 4f;
    [SerializeField] float shortThrow = 2f;
    [SerializeField] float minHoldTime = 3f;

    private bool isHoldingMouse;
    private float holdStartTime; 

    public PlayerMovement playerScript;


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
        }
        if (Input.GetMouseButtonUp(1) && holdingItem == true && isHoldingMouse == true)
        {
            isHoldingMouse = false;
            float holdDuration = Time.time - holdStartTime;

            if (holdDuration >= minHoldTime)
            {
                dropItem(longThrow);
            }
            else
            {
                dropItem(shortThrow);
            }
        }
    }

    void LateUpdate()
    {
        if (holdingItem == true && itemGO != null && itemRB != null){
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
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (hit.collider.CompareTag("Item") && hit.collider.GetComponent<Item>() && !holdingItem)
                {   
                    itemGO = hit.collider.gameObject;
                    itemRB = hit.rigidbody;
                    itemRB.transform.SetParent(hit.collider.GetComponent<Item>().holdPoint);

                    Item item = hit.collider.GetComponent<Item>();
                    
                    if (!string.IsNullOrEmpty(item.keyColor))
                    {
                        currentKeyColor = itemGO.GetComponent<Item>().keyColor;
                        hasKey = true;
                    }

                    itemRB.isKinematic = true;
                    itemGO.GetComponent<Collider>().isTrigger = true;
                    holdingItem = true;
                }
            }

            
            if (Input.GetKeyDown(KeyCode.E))
            {

                if (hit.collider.CompareTag("Door"))
                {   
                    Door door = hit.collider.GetComponent<Door>();
                    if (!door.doorBusy == true)
                    {
                        if (string.IsNullOrEmpty(door.doorLockColor))
                        {
                            door.Interact();                            
                        }
                    }

                }
            }

            if (Input.GetMouseButton(0))
            {
                if (hit.collider.CompareTag("Door"))
                {
                    Door door = hit.collider.GetComponent<Door>();
                    if (!door.doorBusy == true)
                    {
                        if (hasKey == true && door.doorLockColor == currentKeyColor && !string.IsNullOrEmpty(door.doorLockColor))
                        {
                            hasKey = false;
                            //currentKeyColor = null;
                            door.doorLockColor = null;
                            //Destroy(itemGO);
                            //holdingItem = false;
                            door.physicalLock.isKinematic = false;
                        }
                    }
                }
            }
        }
    }



    void dropItem(float throwForce)
    {   
        float pitch = Camera.main.transform.eulerAngles.x;

        if (pitch >= 70 && pitch <= 90 && playerScript.playerCharacterController.isGrounded)
        {
            holdingItem = false;
            hasKey = false;
            currentKeyColor = null;

            itemGO.transform.rotation = newDropPos.rotation;
            itemGO.transform.position = newDropPos.position;

            itemRB.isKinematic = false;
            itemGO.GetComponent<Collider>().isTrigger = false;
            itemRB.transform.SetParent(null);

        }
        else if (pitch >= 70 && pitch <= 90 && !playerScript.playerCharacterController.isGrounded)
        {
            holdingItem = false;
            hasKey = false;
            currentKeyColor = null;

            itemGO.transform.rotation = newJumpDropPos.rotation;
            itemGO.transform.position = newJumpDropPos.position;

            itemRB.isKinematic = false;
            itemGO.GetComponent<Collider>().isTrigger = false;
            itemRB.transform.SetParent(null);
        }
        else
        {
            holdingItem = false;
            hasKey = false;
            currentKeyColor = null;

            itemRB.isKinematic = false;
            itemGO.GetComponent<Collider>().isTrigger = false;
            itemRB.transform.SetParent(null);

            itemGO.transform.rotation = dropPoint.rotation;
            itemGO.transform.position = dropPoint.position;
            Vector3 foward = Camera.main.transform.forward;
            itemRB.AddForce(foward * throwForce, ForceMode.Impulse);
        }

    }
}
