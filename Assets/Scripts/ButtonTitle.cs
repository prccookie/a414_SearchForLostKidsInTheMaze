using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonTitle : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    //private Image myImage;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.name;
        //myImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (myname == "Bt_start")
        {
            if (!GameManager.Instance.lvsel)
            {
                GameManager.Instance.lvsel = !GameManager.Instance.lvsel;
            }
            else
            {
                GameManager.Instance.GameStart();
            }
        }
        if (myname == "Bt_exchange")
        {
            if (!GameManager.Instance.lvsel)
            {
                GameManager.Instance.menu = !GameManager.Instance.menu;
            }
            else
            {
                GameManager.Instance.lvsel = !GameManager.Instance.lvsel;
            }
        }
        if (myname == "Bt_title")
        {
            GameManager.Instance.GameTitle();
        }
        if (myname == "Bt_replay")
        {
            GameManager.Instance.GameTitle();
            //GameManager.Instance.GameStart();
            //広告表示できるようにInvokeをはさむ
            Invoke("GameManager.Instance.GameStart", 0.2f);
        }
    }
}
