using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelfVanish : MonoBehaviour
{
    private Image myimage;
    // Start is called before the first frame update
    void Start()
    {
        myimage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.ScAspect > 0.7f)
            myimage.enabled = !GameManager.Instance.map;
        else myimage.enabled = true;
    }
}
