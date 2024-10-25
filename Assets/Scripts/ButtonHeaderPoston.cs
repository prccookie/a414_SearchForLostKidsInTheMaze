using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonHeaderPoston : MonoBehaviour
{
    [SerializeField]
    private GameObject header00;
    [SerializeField]
    private GameObject header01;
    private Vector3 pos00;
    private Vector3 pos01;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        pos00 = header00.transform.position;
        pos01 = header01.transform.position; 

        if (pos00.y < pos01.y)
            this.transform.position = pos00;
        else
            this.transform.position = pos01;
    }
}
