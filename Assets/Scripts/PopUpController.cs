using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopUpController : MonoBehaviour
{
    private int popCounter;
    [SerializeField] private TextMeshProUGUI pop0;
    [SerializeField] private TextMeshProUGUI pop1;
    [SerializeField] private Image image0;
    [SerializeField] private Image image1;
    [SerializeField] public PlayerController PlayerController;
    [SerializeField] private Sprite enterCannonKeyboard;
    [SerializeField] private Sprite enterCannonController;
    [SerializeField] private Sprite glideKeyboard;
    [SerializeField] private Sprite glideController;
    [SerializeField] private Sprite shootKeyboard;
    [SerializeField] private Sprite shootController;
    [SerializeField] private Sprite exitCannonKeyboard;
    [SerializeField] private Sprite exitCannonController;
    [SerializeField] private Sprite fallKeyboard;
    [SerializeField] private Sprite fallController;

    // Start is called before the first frame update
    void Start()
    {
        HideAll();
    }

    private void DisablePop0()
    {
        pop0.enabled = false;
        image0.enabled = false;
    }

    private void DisablePop1()
    {
        pop1.enabled = false;
        image1.enabled = false;
    }


    private void Display(Sprite image, string action)
    {
        switch (popCounter)
        {
            case 0:
                DisplayPop0(image, action);
                break;
            case 1:
                DisplayPop1(image, action);
                break;
        }
        popCounter++;
    }

    private void DisplayPop0(Sprite image, string action)
    {
        pop0.text = "to " + action;
        image0.sprite = image;
        pop0.enabled = true;
        image0.enabled = true;
    }

    private void DisplayPop1(Sprite image, string action)
    {
        pop1.text = "to " + action;
        image0.sprite = image;
        pop1.enabled = true;
        image1.enabled = true;
    }

    public void EnterCannon()
    {
        HideAll();
        Display((PlayerController.ControlSchemeIsKeyboard) ? enterCannonKeyboard : enterCannonController, "enter cannon");
    }

    public void Glide()
    {
        HideAll();
        Display((PlayerController.ControlSchemeIsKeyboard) ? glideKeyboard : glideController, "glide");
    }

    public void InCannon()
    {
        HideAll();
        Display((PlayerController.ControlSchemeIsKeyboard) ? shootKeyboard : shootController, "shoot");
        Display((PlayerController.ControlSchemeIsKeyboard) ? exitCannonKeyboard : exitCannonController, "exit cannon");
    }

    public void Fall()
    {
        HideAll();
        Display((PlayerController.ControlSchemeIsKeyboard) ? fallKeyboard : fallController, "fall");
    }

    public void HideAll()
    {
        Debug.Log("Hide");
        DisablePop0();
        DisablePop1();
        popCounter = 0;
    }
}
