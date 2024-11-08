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
        SoundManager.Instance.Play("ボタン");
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
            GameManager.Instance.scene = 3;
            Time.timeScale = 1.0f;
            //広告表示できるようにInvokeをはさむ
            Invoke("to_title", 0.1f);
        }
        if (myname == "Bt_replay")
        {
            GameManager.Instance.scene = 3;
            Time.timeScale = 1.0f;
            Invoke("replay", 0.1f);
        }
    }
    private void to_title()
    {
        GameManager.Instance.GameTitle();
    }
    private void replay()
    {
        GameManager.Instance.GameTitle();
        GameManager.Instance.GameStart();
    }
}
