using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    private Transform itemHoldPoint;
    private string currentKeyColor;
    private bool hasKey;


    [SerializeField] float longThrow = 4f;
    [SerializeField] float shortThrow = 2f;
    [SerializeField] float minHoldTime = 3f;

    private bool isHoldingMouse;
    private float holdStartTime; 

    public PlayerMovement playerScript;

    [SerializeField] GameObject fuseInBox;
    [SerializeField] GameObject leverInSwitch;
    [SerializeField] GameObject gate;
    private bool fuseIsInBox = false;
    private bool switchBox = false;

    [SerializeField] GameObject PlayersFlashlight;

    //UI
    [SerializeField] RawImage Crosshair;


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

        if (fuseIsInBox == true && switchBox == true)
        {
            gate.SetActive(false);
        }
        else
        {
            gate.SetActive(true);
        }
    }

    void LateUpdate()
    {
        if (holdingItem == true && itemGO != null && itemRB != null){
            itemGO.transform.rotation = Quaternion.Lerp(itemGO.transform.rotation, itemHoldPoint.rotation, Time.deltaTime * pickupSpeed);
            itemGO.transform.position = Vector3.Lerp(itemGO.transform.position, itemHoldPoint.position, Time.deltaTime * pickupSpeed); 
        }


    }

    void handleInteraction()
    {
        Crosshair.color = new Color(1, 1, 1, 0.1f);

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange))
        {
            if (hit.collider.CompareTag("Item") && hit.collider.GetComponent<Item>() && !holdingItem)
            {
                Crosshair.color = new Color(1, 1, 1, 1);

                if (Input.GetKeyDown(KeyCode.E))
                {   
                    itemGO = hit.collider.gameObject;
                    itemRB = hit.rigidbody;
                    itemRB.transform.SetParent(hit.collider.GetComponent<Item>().holdPoint);

                    Item item = hit.collider.GetComponent<Item>();
                    itemHoldPoint = item.holdPoint;
                    
                    if (!string.IsNullOrEmpty(item.keyColor))
                    {
                        currentKeyColor = itemGO.GetComponent<Item>().keyColor;
                        hasKey = true;
                    }
                    
                    ChangeLayerName(itemGO, "Held");
                    itemRB.isKinematic = true;
                    itemGO.GetComponent<Collider>().isTrigger = true;
                    holdingItem = true;
                }
            }

            if (hit.collider.CompareTag("FlashLight"))
            {
                Crosshair.color = new Color(1,1,1,1);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    Destroy(hit.collider.gameObject);
                    PlayersFlashlight.SetActive(true);
                }
            }

            if (hit.collider.CompareTag("Door"))
            {
                Crosshair.color = new Color(1, 1, 1, 1);

                if (Input.GetKeyDown(KeyCode.E))
                {   
                    Door door = hit.collider.GetComponent<Door>();
                    if (!door.doorBusy == true)
                    {
                        if (string.IsNullOrEmpty(door.doorLockColor) && string.IsNullOrEmpty(door.doorPassword))
                        {
                            door.Interact();                            
                        }
                    }

                } 
            }
            if (hit.collider.CompareTag("SwitchBox"))
            {   
                Crosshair.color = new Color(1, 1, 1, 1);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (switchBox == false)
                    {
                        switchBox = true;
                        leverInSwitch.transform.localPosition = new Vector3(0.1f, leverInSwitch.transform.localPosition.y, leverInSwitch.transform.localPosition.z);
                    }
                    else
                    {
                        switchBox = false;
                        leverInSwitch.transform.localPosition = new Vector3(-0.3f, leverInSwitch.transform.localPosition.y, leverInSwitch.transform.localPosition.z);
                    }     
                }
            }

            if (hit.collider.CompareTag("Door"))
            {
                Crosshair.color = new Color(1, 1, 1, 1);

                if (Input.GetMouseButtonDown(0))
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
                            door.physicalLock.GetComponent<BoxCollider>().enabled = true;
                        }
                    }
                }
            }
            if (hit.collider.CompareTag("ElectricBox"))
            {
                Crosshair.color = new Color(1, 1, 1, 1);

                if (Input.GetMouseButtonDown(0))
                {
                    if (hasKey && currentKeyColor == "Fuse")
                    {   
                        fuseInBox.SetActive(true);
                        fuseIsInBox = true;

                        Destroy(itemGO);
                        currentKeyColor = null;
                        holdingItem = false;
                        hasKey = false;
                    }
                }
            }  

            //KeyPad
            if (hit.collider.CompareTag("Key1"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();

                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key1();
                    } 
                }

            }
            if (hit.collider.CompareTag("Key2"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key2();
                    } 
                }
            }
            if (hit.collider.CompareTag("Key3"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key3();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key4"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key4();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key5"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key5();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key6"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key6();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key7"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key7();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key8"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key8();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key9"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key9();
                    } 
                }
            }  
            if (hit.collider.CompareTag("Key0"))
            {
                KeyPad key = hit.collider.GetComponentInParent<KeyPad>();
                
                if (key.keypadIsResetting == false && key.keypadIsUnlocked == false)
                {                
                    Crosshair.color = new Color(1,1,1,1);

                    if (Input.GetMouseButtonDown(0))
                    {
                        key.Key0();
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
            ChangeLayerName(itemGO, "Default");

            itemGO.transform.rotation = newDropPos.rotation;
            itemGO.transform.position = newDropPos.position;
            itemHoldPoint = null;

            itemRB.isKinematic = false;
            itemGO.GetComponent<Collider>().isTrigger = false;
            itemRB.transform.SetParent(null);

        }
        else if (pitch >= 70 && pitch <= 90 && !playerScript.playerCharacterController.isGrounded)
        {
            holdingItem = false;
            hasKey = false;
            currentKeyColor = null;
            ChangeLayerName(itemGO, "Default");

            itemGO.transform.rotation = newJumpDropPos.rotation;
            itemGO.transform.position = newJumpDropPos.position;
            itemHoldPoint = null;

            itemRB.isKinematic = false;
            itemGO.GetComponent<Collider>().isTrigger = false;
            itemRB.transform.SetParent(null);
        }
        else
        {
            holdingItem = false;
            hasKey = false;
            currentKeyColor = null;
            ChangeLayerName(itemGO, "Default");

            itemRB.isKinematic = false;
            itemGO.GetComponent<Collider>().isTrigger = false;
            itemRB.transform.SetParent(null);

            itemGO.transform.rotation = dropPoint.rotation;
            itemGO.transform.position = dropPoint.position;
            itemHoldPoint = null;

            Vector3 foward = Camera.main.transform.forward;
            itemRB.AddForce(foward * throwForce, ForceMode.Impulse);
        }

    }

    void ChangeLayerName(GameObject item, string LayerName)
    {   
        int layer = LayerMask.NameToLayer(LayerName);

        foreach (Transform child in item.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.layer = layer;
        }
    }
}
