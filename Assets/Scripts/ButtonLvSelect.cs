using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonLvSelect : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    private int myid;
    private Image myimage;
    // Start is called before the first frame update
    void Awake()
    {
        myname = this.gameObject.name;
        myid = int.Parse(myname.Substring(2, 1));
        myimage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (myid == GameManager.Instance.level)
        {
            myimage.color = new Color32(255, 255, 255, 255);
        }
        else 
        {
            myimage.color = new Color32(180, 180, 180, 255);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        GameManager.Instance.level = myid;
        SoundManager.Instance.Play("レベル");
    }
}
