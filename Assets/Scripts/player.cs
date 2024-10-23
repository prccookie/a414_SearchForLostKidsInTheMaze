using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    GameObject child0;
    SpriteRenderer sprite0;
    //public Slider slider;
    float col_a;
    // Start is called before the first frame update
    void Start()
    {
        child0 = transform.GetChild(0).gameObject;
        sprite0 = child0.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //col_a = 1.0f / 255 * slider.value;
        //sprite0.color = new Color(sprite0.color.r, sprite0.color.g, sprite0.color.b, col_a);

        if (GameManager.Instance.key_up)
        {
            this.gameObject.transform.position += transform.up;
            GameManager.Instance.key_up = false;
        }
        if (GameManager.Instance.key_down)
        {
            this.gameObject.transform.position -= transform.up;
            GameManager.Instance.key_down = false;
        }
        if (GameManager.Instance.key_left)
        {
            this.gameObject.transform.position -= transform.right;
            GameManager.Instance.key_left = false;
        }
        if (GameManager.Instance.key_right)
        {
            this.gameObject.transform.position += transform.right;
            GameManager.Instance.key_right = false;
        }

        if (this.gameObject.transform.position.x >= 30)
        {
            GameManager.Instance.Clear();
        }
        if (this.gameObject.transform.position.x <= -1)
        {
            GameManager.Instance.Clear();
        }
        if (this.gameObject.transform.position.y >= 30)
        {
            GameManager.Instance.Clear();
        }
        if (this.gameObject.transform.position.y <= -1)
        {
            GameManager.Instance.Clear();
        }
    }
}
