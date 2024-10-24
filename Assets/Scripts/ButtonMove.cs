using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonMove : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.name;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //押されたら、mynameと対応するboolをtrueにする
        if (myname == "up")
        {
            GameManager.Instance.key_up = true;
        }
        if (myname == "right")
        {
            GameManager.Instance.key_right = true;
        }
        if (myname == "down")
        {
            GameManager.Instance.key_down = true;
        }
        if (myname == "left")
        {
            GameManager.Instance.key_left = true;
        }
        //押されたら、一時的にすべてのボタンを無効化する。
        GameManager.Instance.KeyPush();
    }
}
