using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{   
    [SerializeField] Animator anim;
    
    [HideInInspector]
    public bool doorBusy;
    private bool isOpen;

    
    [Header("Key")]
    public string doorLockColor;
    public Rigidbody physicalLock;

    [Header("KeyPad")]
    public string doorPassword;
    

    public void Interact()
    {
        StartCoroutine(door());
    }

    IEnumerator door()
    {
        doorBusy = true;

        BoxCollider collider = gameObject.GetComponent<BoxCollider>();
        collider.isTrigger = true;

        isOpen = !isOpen; 
        anim.SetBool("IsOpen", isOpen);

        yield return new WaitForSeconds(0.5f);


        collider.isTrigger = false;

        doorBusy = false;
    }
}
