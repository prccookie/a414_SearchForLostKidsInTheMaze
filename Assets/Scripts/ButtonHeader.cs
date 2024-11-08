using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHeader : MonoBehaviour, IPointerClickHandler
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
        SoundManager.Instance.Play("ボタン");
        if (myname == "map")
        {
            GameManager.Instance.CameraChange();
        }
        if (myname == "pause")
        {
            GameManager.Instance.PauseChange();
        }
        if (myname == "giveup")
        {
            GameManager.Instance.GiveupChange();
        }
        if (myname == "Yes_giveup")
        {
            GameManager.Instance.GameTitle();
        }
    }
}
