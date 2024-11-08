using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lostkid : MonoBehaviour
{
    public bool wall_up;
    public bool wall_down;
    public bool wall_left;
    public bool wall_right;

    private float mytime;
    private int direction;

    private GameObject child0;
    private GameObject child5;

    Vector2 p1; //現在位置、常時更新
    Vector2 dir1;//現在位置と自機のベクトル
    float d1;//dir1の大きさ
    // Start is called before the first frame update
    void Start()
    {
        mytime = Time.time;
        child0 = transform.GetChild(0).gameObject;
        child5 = transform.GetChild(5).gameObject;
        p1 = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        child0.SetActive(GameManager.Instance.map);
        child5.SetActive(!GameManager.Instance.map);

        dir1 = p1 - GameManager.Instance.p1;
        d1 = dir1.magnitude;

        if (Time.time - mytime > 1.0f)
        {
            direction = Random.Range(0, 4);
            if (direction == 0 && !wall_up)
            {
                this.gameObject.transform.position += transform.up;
            }
            if (direction == 1 && !wall_down)
            {
                this.gameObject.transform.position -= transform.up;
            }
            if (direction == 2 && !wall_left)
            {
                this.gameObject.transform.position -= transform.right;
            }
            if (direction == 3 && !wall_right)
            {
                this.gameObject.transform.position += transform.right;
            }
            mytime = Time.time;
            p1 = this.transform.position;
        }

        if (d1 < 0.5f)
        {
            GameManager.Instance.maigo --;
            SoundManager.Instance.Play("キャッチ");
            Destroy(this.gameObject);
        }
    }
}
