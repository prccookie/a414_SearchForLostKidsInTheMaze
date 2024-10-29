using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class CheckerWall : MonoBehaviour
{
    private string myname;
    //private string yourname;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.name;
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
        //if (yourname == "Wall" || (yourname == "Exit" && GameManager.Instance.maigo > 0))
        {
            if (myname == "Checker_U")
            {
                GameManager.Instance.wall_up = true;
            }
            if (myname == "Checker_R")
            {
                GameManager.Instance.wall_right = true;
            }
            if (myname == "Checker_D")
            {
                GameManager.Instance.wall_down = true;
            }
            if (myname == "Checker_L")
            {
                GameManager.Instance.wall_left = true;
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
                GameManager.Instance.wall_up = false;
            }
            if (myname == "Checker_R")
            {
                GameManager.Instance.wall_right = false;
            }
            if (myname == "Checker_D")
            {
                GameManager.Instance.wall_down = false;
            }
            if (myname == "Checker_L")
            {
                GameManager.Instance.wall_left = false;
            }
        }
    }
}
