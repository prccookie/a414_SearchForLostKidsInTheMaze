using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public bool key_up;
    public bool key_down;
    public bool key_left;
    public bool key_right;
    public bool wall_up;
    public bool wall_down;
    public bool wall_left;
    public bool wall_right;
    public GameObject button_up;
    public GameObject button_down;
    public GameObject button_left;
    public GameObject button_right;

    public GameObject MazeFrame;
    public GameObject[] MazeBlock;
    public GameObject WallBreaker;
    private int[,] Breaker_table = {
        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},//ここまで入力済み

        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},

        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},

        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},

        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},

        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},
    };
    //private int[] Breaker_table2;

    // Start is called before the first frame update
    void Start()
    {
        MazeMake();
    }

    // Update is called once per frame
    void Update()
    {
        if (wall_down)
        {
            button_down.SetActive(false);
        }
        else
        {
            button_down.SetActive(true);
        }
        if (wall_up)
        {
            button_up.SetActive(false);
        }
        else
        {
            button_up.SetActive(true);
        }
        if (wall_left)
        {
            button_left.SetActive(false);
        }
        else
        {
            button_left.SetActive(true);
        }
        if (wall_right)
        {
            button_right.SetActive(false);
        }
        else
        {
            button_right.SetActive(true);
        }
    }

    public void MazeMake()
    {
        Instantiate(MazeFrame, new Vector3(14.5f, 14.5f, 0.0f), Quaternion.identity);
        MazeMake2(4.5f, 4.5f);
        MazeMake2(4.5f, 14.5f);
        MazeMake2(4.5f, 24.5f);
        MazeMake2(14.5f, 4.5f);
        MazeMake2(14.5f, 14.5f);
        MazeMake2(14.5f, 24.5f);
        MazeMake2(24.5f, 4.5f);
        MazeMake2(24.5f, 14.5f);
        MazeMake2(24.5f, 24.5f);

        int m = Random.Range(0, 24);
        int n = Breaker_table[m,12];//Exitナンバー出口の位置

        if (Breaker_table[m, 0] == 1)
        Instantiate(WallBreaker, new Vector3(9.5f, 0.0f+Random.Range(0,9), 0.0f), Quaternion.identity);
        if (Breaker_table[m, 1] == 1)
            Instantiate(WallBreaker, new Vector3(19.5f, 0.0f+Random.Range(0,9), 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(0.0f+Random.Range(0,9), 9.5f, 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(10.0f+Random.Range(0,9), 9.5f, 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(20.0f+Random.Range(0,9), 9.5f, 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(9.5f, 10.0f+Random.Range(0,9), 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(19.5f, 10.0f+Random.Range(0,9), 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(9.5f, 20.0f+Random.Range(0,9), 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(19.5f, 20.0f+Random.Range(0,9), 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(0.0f+Random.Range(0,9), 19.5f, 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(10.0f+Random.Range(0,9), 19.5f, 0.0f), Quaternion.identity);
        Instantiate(WallBreaker, new Vector3(20.0f+Random.Range(0,9), 19.5f, 0.0f), Quaternion.identity);
    }
    public void MazeMake2(float x, float y)
    {
        int m = Random.Range(0,MazeBlock.Length);
        int n = Random.Range(0,4);
        Instantiate(MazeBlock[m], new Vector3(x, y, 0.0f), Quaternion.Euler(0, 0, 90*n));
    }
}
