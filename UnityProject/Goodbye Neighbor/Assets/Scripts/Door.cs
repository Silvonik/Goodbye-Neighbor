using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{   
    [SerializeField] Animator anim;
    
    [HideInInspector]
    public bool doorBusy;
    private bool isOpen;
    
    
    public string doorLockColor;
    public Rigidbody physicalLock;

    public void Interact()
    {
        StartCoroutine(door());
    }

    IEnumerator door()
    {
        doorBusy = true;

        if (!isOpen)
        {
            BoxCollider collider = gameObject.GetComponent<BoxCollider>();
            collider.isTrigger = true;
        }

        isOpen = !isOpen;
        anim.SetBool("IsOpen", isOpen);

        yield return new WaitForSeconds(0.5f);

        if (!isOpen)
        {
            BoxCollider collider = gameObject.GetComponent<BoxCollider>();
            collider.isTrigger = false;
        }

        doorBusy = false;
    }
}
