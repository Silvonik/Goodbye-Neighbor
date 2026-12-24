using System.Collections;
using UnityEngine;

public class KeyPad : MonoBehaviour
{
    public Door KeypadsDoor;
    private string currentGuess = "";

    [SerializeField] MeshRenderer indicator;
    [SerializeField] Material normal;
    [SerializeField] Material correct;
    [SerializeField] Material reset;

    [HideInInspector]
    public bool keypadIsResetting;
    [HideInInspector]
    public bool keypadIsUnlocked = false;

    void Update()
    {
        if (keypadIsUnlocked == true) return;

        if (currentGuess == KeypadsDoor.doorPassword)
        {
            correctGuess();
        }
        else if (currentGuess.Length >= 4)
        {
            StartCoroutine(resetGuess());
        }
    }
    public void Key1()
    {
        currentGuess = currentGuess + "1";
        Debug.Log("1");
    }
    public void Key2()
    {
        currentGuess = currentGuess + "2";
        Debug.Log("2");
    }
    public void Key3()
    {
        currentGuess = currentGuess + "3";
        Debug.Log("3");
    }
    public void Key4()
    {
        currentGuess = currentGuess + "4";
        Debug.Log("4");
    }
    public void Key5()
    {
        currentGuess = currentGuess + "5";
        Debug.Log("5");
    }
    public void Key6()
    {
        currentGuess = currentGuess + "6";
        Debug.Log("6");
    }
    public void Key7()
    {
        currentGuess = currentGuess + "7";
        Debug.Log("7");
    }
    public void Key8()
    {
        currentGuess = currentGuess + "8";
        Debug.Log("8");
    }
    public void Key9()
    {
        currentGuess = currentGuess + "9";
        Debug.Log("9");
    }
    public void Key0()
    {
        currentGuess = currentGuess + "0";
        Debug.Log("0");
    }

    IEnumerator resetGuess()
    {   
        currentGuess = "";
        Debug.Log("reset");
        indicator.material = reset;
        keypadIsResetting = true;

        yield return new WaitForSeconds(1);

        indicator.material = normal;
        keypadIsResetting = false;

    }
    void correctGuess()
    {
        keypadIsUnlocked = true;
        indicator.material = correct;
        KeypadsDoor.doorPassword = null;
        Debug.Log("correct");
    }
}
