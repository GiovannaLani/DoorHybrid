using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ButtonController : MonoBehaviour
{
    public Button button;
    private bool clicked = false;
    public bool active = false;
 
    private void Update()
    {
        if (active)
        {
            if (GroupController.numGroup >= 4)
            {
                button.interactable = false;
            }
            else
            {
                if (!clicked)
                {
                    button.interactable = true;
                }
            }
        }

    }
    public void OnClickButton()
    {
        StartCoroutine(DisableButton());
    }
    private IEnumerator DisableButton()
    {
        clicked = true;
        button.interactable = false;
        yield return new WaitForSeconds(1f);
        if (GroupController.numGroup < 4)  button.interactable = true;
        clicked = false;
    }
}
