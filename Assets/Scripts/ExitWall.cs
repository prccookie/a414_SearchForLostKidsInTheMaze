using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitWall : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.maigo == 0 && this.tag == "Wall")
        this.tag = "Untagged";
    }
}
