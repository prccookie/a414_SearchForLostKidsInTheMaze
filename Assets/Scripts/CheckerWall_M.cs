using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class CheckerWall_M : MonoBehaviour
{
    private string myname;
    //private string yourname;
    private GameObject myparent;
    private lostkid lKid;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.name;
        myparent = this.transform.parent.gameObject;
        lKid = myparent.GetComponent<lostkid>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        //yourname = collision.gameObject.name;
        //yourname = yourname.Substring(0, 4);
        if (collision.gameObject.tag == "Wall")
        //if (yourname == "Wall" || yourname == "Exit")
        {
            if (myname == "Checker_U")
            {
                lKid.wall_up = true;
            }
            if (myname == "Checker_R")
            {
                lKid.wall_right = true;
            }
            if (myname == "Checker_D")
            {
                lKid.wall_down = true;
            }
            if (myname == "Checker_L")
            {
                lKid.wall_left = true;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //yourname = collision.gameObject.name;
        //yourname = yourname.Substring(0, 4);
        if (collision.gameObject.tag == "Wall")
        {
            if (myname == "Checker_U")
            {
                lKid.wall_up = false;
            }
            if (myname == "Checker_R")
            {
                lKid.wall_right = false;
            }
            if (myname == "Checker_D")
            {
                lKid.wall_down = false;
            }
            if (myname == "Checker_L")
            {
                lKid.wall_left = false;
            }
        }
    }
}
