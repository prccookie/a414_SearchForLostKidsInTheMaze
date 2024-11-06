using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    GameObject child0;
    GameObject child5;
    SpriteRenderer sprite0;
    //public Slider slider;
    float col_a;
    // Start is called before the first frame update
    void Start()
    {
        child0 = transform.GetChild(0).gameObject;
        sprite0 = child0.GetComponent<SpriteRenderer>();
        child5 = transform.GetChild(5).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.scene != 3)
        {
            sprite0.color = new Color(sprite0.color.r, sprite0.color.g, sprite0.color.b, System.Convert.ToInt32(GameManager.Instance.map));
            //col_a = 1.0f / 255 * slider.value;
            //sprite0.color = new Color(sprite0.color.r, sprite0.color.g, sprite0.color.b, col_a);
            child5.SetActive(!GameManager.Instance.map);
        }
        else
        {
            sprite0.color = new Color(sprite0.color.r, sprite0.color.g, sprite0.color.b, 0);
            child5.SetActive(false);
        }

        if (GameManager.Instance.key_up)
        {
            this.gameObject.transform.position += transform.up;
            GameManager.Instance.gameObject.transform.position += transform.up;
            GameManager.Instance.key_up = false;
        }
        if (GameManager.Instance.key_down)
        {
            GameManager.Instance.gameObject.transform.position -= transform.up;
            GameManager.Instance.key_down = false;
        }
        if (GameManager.Instance.key_left)
        {
            GameManager.Instance.gameObject.transform.position -= transform.right;
            GameManager.Instance.key_left = false;
        }
        if (GameManager.Instance.key_right)
        {
            GameManager.Instance.gameObject.transform.position += transform.right;
            GameManager.Instance.key_right = false;
        }

        if (!GameManager.Instance.goalflag)
        {
            if (this.gameObject.transform.position.x >= 30)
            {
                GameManager.Instance.GameClear();
            }
            if (this.gameObject.transform.position.x <= -1)
            {
                GameManager.Instance.GameClear();
            }
            if (this.gameObject.transform.position.y >= 30)
            {
                GameManager.Instance.GameClear();
            }
            if (this.gameObject.transform.position.y <= -1)
            {
                GameManager.Instance.GameClear();
            }
        }

        this.gameObject.transform.position = GameManager.Instance.gameObject.transform.position;
    }
}
