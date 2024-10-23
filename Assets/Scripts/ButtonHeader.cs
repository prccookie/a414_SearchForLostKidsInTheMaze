using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHeader : MonoBehaviour, IPointerClickHandler
{
    public string myname;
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
        if (myname == "map")
        {
            GameManager.Instance.CameraChange();
        }
    }
}
