using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public GameObject mainCamera;
    public GameObject subCamera;
    public Camera cam1;
    public Camera cam2;

    public bool key_up;
    public bool key_down;
    public bool key_left;
    public bool key_right;
    public bool key_push;
    public bool wall_up;
    public bool wall_down;
    public bool wall_left;
    public bool wall_right;
    public GameObject button_up;
    public GameObject button_down;
    public GameObject button_left;
    public GameObject button_right;

    public Vector2 p1;//自機の現在位置

    [SerializeField]
    private GameObject score_back;
    [SerializeField]
    private GameObject score_front;
    private Image im_back;
    private Image im_front;
    [SerializeField]
    private GameObject PausePanel;
    [SerializeField]
    private GameObject score_back_p;
    [SerializeField]
    private GameObject score_front_p;
    private Image im_back_p;
    private Image im_front_p;
    [SerializeField]
    private GameObject TitleUI;//タイトル画面
    [SerializeField]
    private GameObject MaingameUI;//プレイ中のUI
    [SerializeField]
    private GameObject ResultUI;//リザルト画面

    public int scene; //現在のシーン 0:タイトル画面、1:ゲーム中、2:リザルト画面
    public bool map = false;//全体図表示中フラグ
    private bool pause = false;//ポーズ中フラグ

    public int level;//難易度、迷子の初期数
    public int maigo;//迷子の現在数、0になると出口から出られる

    public GameObject MazeFrame;
    public GameObject[] MazeBlock;
    public GameObject WallBreaker;
    public GameObject ExitMaker;
    public GameObject LostKid;
    private int[,] Breaker_table = {
        { 0, 1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 7},
        { 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 0, 1, 7},
        { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 1, 1, 2},
        { 0, 0, 1, 1, 1, 0, 1, 1, 0, 1, 1, 1, 2},

        { 1, 0, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1, 3},
        { 0, 1, 1, 1, 0, 0, 1, 1, 0, 1, 1, 1, 3},
        { 0, 1, 1, 0, 1, 0, 0, 1, 1, 1, 1, 1, 2},
        { 0, 1, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 2},

        { 1, 1, 0, 0, 1, 1, 1, 1, 0, 0, 1, 1, 9},
        { 0, 1, 1, 1, 1, 0, 0, 1, 1, 1, 1, 0, 9},
        { 0, 1, 1, 0, 1, 1, 0, 1, 0, 1, 1, 1, 2},
        { 0, 1, 1, 0, 1, 1, 0, 1, 1, 1, 0, 1, 2},

        { 0, 1, 1, 1, 1, 0, 0, 1, 1, 1, 1, 0, 9},
        { 1, 1, 0, 0, 1, 1, 1, 1, 0, 0, 1, 1, 9},
        { 1, 1, 0, 0, 1, 0, 0, 1, 1, 1, 1, 1, 4},
        { 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 1, 4},

        { 1, 1, 0, 1, 0, 1, 0, 1, 0, 1, 1, 1, 6},
        { 0, 1, 1, 1, 1, 0, 0, 1, 1, 0, 1, 1, 6},
        { 1, 1, 0, 0, 1, 0, 1, 1, 0, 1, 1, 1, 4},
        { 1, 1, 0, 0, 1, 0, 1, 1, 1, 0, 1, 1, 4},

        { 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 0, 1, 8},
        { 1, 1, 0, 0, 1, 1, 1, 1, 0, 1, 1, 0, 8},
        { 1, 1, 0, 1, 1, 0, 0, 1, 0, 1, 1, 1, 4},
        { 1, 1, 0, 1, 0, 0, 1, 1, 0, 1, 1, 1, 4},
    };//迷路の経路24通り

    // Start is called before the first frame update
    void Start()
    {
        cam1 = mainCamera.GetComponent<Camera>();
        cam2 = subCamera.GetComponent<Camera>();

        im_back = score_back.GetComponent<Image>();
        im_front = score_front.GetComponent<Image>();
        im_back.fillAmount = level / 5.0f;
        im_back_p = score_back_p.GetComponent<Image>();
        im_front_p = score_front_p.GetComponent<Image>();

        maigo = level;
        MazeMake();
        subCamera.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //自機の動きはGameManagerでコントロールする（自機はGameManagerに追従して動く）
        p1 = this.transform.position;
        //迷子回収ゲージの表示
        im_front.fillAmount = (level - maigo) / 5.0f;
        //移動ボタンの表示の有無
        if (wall_down || key_push)
        {
            button_down.SetActive(false);
        }
        else
        {
            button_down.SetActive(true);
        }
        if (wall_up || key_push)
        {
            button_up.SetActive(false);
        }
        else
        {
            button_up.SetActive(true);
        }
        if (wall_left || key_push)
        {
            button_left.SetActive(false);
        }
        else
        {
            button_left.SetActive(true);
        }
        if (wall_right || key_push)
        {
            button_right.SetActive(false);
        }
        else
        {
            button_right.SetActive(true);
        }
        //タイトル画面の表示の有無
        if (scene == 0)
        {
            TitleUI.SetActive(true);
        }
        else
        {
            TitleUI.SetActive(false);
        }
        //MaingameUI(ポーズボタンやタイム)の表示の有無
        if (scene == 1)
        {
            MaingameUI.SetActive(true);
        }
        else
        {
            MaingameUI.SetActive(false);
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

        int m = Random.Range(0, 24);//迷路の経路をランダムで決定
        int n = Breaker_table[m, 12];//Exitナンバー出口の位置
        int o = Random.Range(0, 2);//出口矢印の向き。Exitナンバーが3,7,9の場合は向きが2種類ある
        //壁に穴をあけて迷路の経路を作成
        if (Breaker_table[m, 0] == 1)
            Instantiate(WallBreaker, new Vector3(9.5f, 0.0f + Random.Range(0, 9), 0.0f), Quaternion.identity);
        if (Breaker_table[m, 1] == 1)
            Instantiate(WallBreaker, new Vector3(19.5f, 0.0f + Random.Range(0, 9), 0.0f), Quaternion.identity);
        if (Breaker_table[m, 2] == 1)
            Instantiate(WallBreaker, new Vector3(0.0f + Random.Range(0, 9), 9.5f, 0.0f), Quaternion.identity);
        if (Breaker_table[m, 3] == 1)
            Instantiate(WallBreaker, new Vector3(10.0f + Random.Range(0, 9), 9.5f, 0.0f), Quaternion.identity);
        if (Breaker_table[m, 4] == 1)
            Instantiate(WallBreaker, new Vector3(20.0f + Random.Range(0, 9), 9.5f, 0.0f), Quaternion.identity);
        if (Breaker_table[m, 5] == 1)
            Instantiate(WallBreaker, new Vector3(9.5f, 10.0f + Random.Range(0, 9), 0.0f), Quaternion.identity);
        if (Breaker_table[m, 6] == 1)
            Instantiate(WallBreaker, new Vector3(19.5f, 10.0f + Random.Range(0, 9), 0.0f), Quaternion.identity);
        if (Breaker_table[m, 7] == 1)
            Instantiate(WallBreaker, new Vector3(0.0f + Random.Range(0, 9), 19.5f, 0.0f), Quaternion.identity);
        if (Breaker_table[m, 8] == 1)
            Instantiate(WallBreaker, new Vector3(10.0f + Random.Range(0, 9), 19.5f, 0.0f), Quaternion.identity);
        if (Breaker_table[m, 9] == 1)
            Instantiate(WallBreaker, new Vector3(20.0f + Random.Range(0, 9), 19.5f, 0.0f), Quaternion.identity);
        if (Breaker_table[m, 10] == 1)
            Instantiate(WallBreaker, new Vector3(9.5f, 20.0f + Random.Range(0, 9), 0.0f), Quaternion.identity);
        if (Breaker_table[m, 11] == 1)
            Instantiate(WallBreaker, new Vector3(19.5f, 20.0f + Random.Range(0, 9), 0.0f), Quaternion.identity);
        //壁に穴をあけて出口を作成
        if (n == 2)
            Instantiate(ExitMaker, new Vector3(10.0f + Random.Range(0, 9), -0.5f, 0.0f), Quaternion.Euler(0, 0, 180));
        if (n == 4)
            Instantiate(ExitMaker, new Vector3(-0.5f, 10.0f + Random.Range(0, 9), 0.0f), Quaternion.Euler(0, 0, 90));
        if (n == 6)
            Instantiate(ExitMaker, new Vector3(29.5f, 10.0f + Random.Range(0, 9), 0.0f), Quaternion.Euler(0, 0, 270));
        if (n == 8)
            Instantiate(ExitMaker, new Vector3(10.0f + Random.Range(0, 9), 29.5f, 0.0f), Quaternion.identity);
        if (n == 3 && o == 0)
            Instantiate(ExitMaker, new Vector3(20.0f + Random.Range(0, 9), -0.5f, 0.0f), Quaternion.Euler(0, 0, 180));
        if (n == 3 && o == 1)
            Instantiate(ExitMaker, new Vector3(29.5f, 0.0f + Random.Range(0, 9), 0.0f), Quaternion.Euler(0, 0, 270));
        if (n == 7 && o == 0)
            Instantiate(ExitMaker, new Vector3(-0.5f, 20.0f + Random.Range(0, 9), 0.0f), Quaternion.Euler(0, 0, 90));
        if (n == 7 && o == 1)
            Instantiate(ExitMaker, new Vector3(0.0f + Random.Range(0, 9), 29.5f, 0.0f), Quaternion.identity);
        if (n == 9 && o == 0)
            Instantiate(ExitMaker, new Vector3(29.5f, 20.0f + Random.Range(0, 9), 0.0f), Quaternion.Euler(0, 0, 270));
        if (n == 9 && o == 1)
            Instantiate(ExitMaker, new Vector3(20.0f + Random.Range(0, 9), 29.5f, 0.0f), Quaternion.identity);

        KidsSet(level);
    }
    public void MazeMake2(float x, float y)
    {
        int m = Random.Range(0, MazeBlock.Length);
        int n = Random.Range(0, 4);
        Instantiate(MazeBlock[m], new Vector3(x, y, 0.0f), Quaternion.Euler(0, 0, 90 * n));
    }
    public void KidsSet(int n)
    {
        if (n == 0) return;
        //Instantiate(LostKid,new Vector3(), Quaternion.identity);
        KidsSet(n - 1);
    }
    public void KeyPush()
    {
        key_push = true;
        Invoke("KeyPush2", 0.05f);
    }
    private void KeyPush2()
    {
        key_push = false;
    }
    public void GameTitle()
    {
        subCamera.SetActive(false);
        Time.timeScale = 0.0f;
        scene = 0;
        this.transform.position = Vector3.zero;
    }
    public void GameStart()
    {
        maigo = level;
        MazeMake();
        subCamera.SetActive(false);
        Time.timeScale = 1.0f;
        scene = 1;
    }
    public void GameClear()
    {
        subCamera.SetActive(false);
        Time.timeScale = 0.0f;
        scene = 2;
        this.transform.position = Vector3.zero;
    }
    public void CameraChange()
    {
        // 各カメラオブジェクトの有効フラグを逆転(true→false,false→true)させる
        mainCamera.SetActive(!mainCamera.activeSelf);
        subCamera.SetActive(!subCamera.activeSelf);
        map = !map;
    }
    public void PauseChange()
    {
        pause = !pause;
        Time.timeScale = 1.0f * System.Convert.ToInt32(!pause);
        PausePanel.SetActive(pause);
        im_back_p.fillAmount = im_back.fillAmount;
        im_front_p.fillAmount = im_front.fillAmount;
    }
}
