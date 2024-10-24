using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallBreaker : MonoBehaviour
{
    private string yourname;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        yourname = collision.gameObject.name;
        yourname = yourname.Substring(0, 4);
        //if (collision.gameObject.tag == "Wall")
        if (yourname == "Wall")
        {
            Destroy(collision.gameObject);
            Destroy(transform.parent.gameObject);
        }
        else
        {
            Destroy(transform.parent.gameObject);
        }
    }
}
