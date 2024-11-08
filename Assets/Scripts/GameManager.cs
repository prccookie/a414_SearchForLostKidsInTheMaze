using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public GameObject mainCamera;
    public GameObject subCamera;
    public Camera cam1;
    public Camera cam2;
    [System.NonSerialized]
    public float ScAspect;
    public int AdsCount;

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

    //メインゲーム時の迷子回収ゲージ
    [SerializeField]
    private GameObject score_back;
    [SerializeField]
    private GameObject score_front;
    private Image im_back;
    private Image im_front;
    [SerializeField]
    private GameObject PausePanel;//ポーズ画面
    //ポーズ時の迷子回収ゲージ
    [SerializeField]
    private GameObject score_back_p;
    [SerializeField]
    private GameObject score_front_p;
    private Image im_back_p;
    private Image im_front_p;
    [SerializeField]
    private GameObject GiveupPanel;//ギブアップ画面
    [SerializeField]
    private GameObject TitleUI;//タイトル画面
    [SerializeField]
    private GameObject MaingameUI;//プレイ中のUI
    [SerializeField]
    private GameObject ResultUI;//リザルト画面
    //リザルト時の迷子回収ゲージ、を流用した難易度表示
    [SerializeField]
    private GameObject score_front_r;
    private Image im_front_r;
    [SerializeField]
    private GameObject Howto;//タイトル画面内遊び方説明
    [SerializeField]
    private GameObject BestTime;//タイトル画面内記録表示
    [SerializeField]
    private GameObject LvSelect;//タイトル画面内難易度選択
    [SerializeField]
    private GameObject Conglaturations;//ゴール時メッセージ
    [SerializeField]
    private TextMeshProUGUI TextTime;//タイム表示
    [SerializeField]
    private TextMeshProUGUI TextTimeP;//ポーズ時のタイム表示
    [SerializeField]
    private TextMeshProUGUI TextTimeR;//リザルト時のタイム表示
    [SerializeField]
    private TextMeshProUGUI TextBestTime;//リザルト時のベストタイム表示

    public int scene; //現在のシーン 0:タイトル画面、1:ゲーム中、2:リザルト画面
    public bool menu; //false:遊び方説明画面 true:ベストタイム画面
    public bool lvsel; //true:難易度選択画面
    public bool map = false;//全体図表示中フラグ
    private bool pause = false;//ポーズ中フラグ
    private bool giveup = false;//ポーズ中ギブアップフラグ
    public bool goalflag = false;//ゴール到着フラグ（true:timerecordを表示）

    public int level;//難易度、迷子の初期数
    public int maigo;//迷子の現在数、0になると出口から出られる
    private float timepoint;//経過時間の基準値、スタート時に設定
    public float thistime;//現在の経過時間
    public float timerecord;//今回の経過時間の記録、ゴール時に測定

    public GameObject MazeFrame;
    public GameObject[] MazeBlock;
    public GameObject WallBreaker;
    public GameObject ExitMaker;
    public GameObject LostKid;
    private int[][] KidPos = new int[8][];//迷子の基礎座標
    private int[] temp;//シャッフル用一時ファイル
    private int randomIndex;//シャッフル用インデックス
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

    //ベストタイム
    private float[] besttimes = new float[6];//すべてのベストタイム
    //private float thisBest;//今回の難易度のベストタイムbesttimes[level]
    [SerializeField]
    private TextMeshProUGUI TextRecordTime;//記録画面のタイム一覧

    // Start is called before the first frame update
    void Start()
    {
        cam1 = mainCamera.GetComponent<Camera>();
        cam2 = subCamera.GetComponent<Camera>();

        im_back = score_back.GetComponent<Image>();
        im_front = score_front.GetComponent<Image>();
        im_back_p = score_back_p.GetComponent<Image>();
        im_front_p = score_front_p.GetComponent<Image>();
        im_front_r = score_front_r.GetComponent<Image>();

        Conglaturations.SetActive(false);
        //迷子の基礎座標
        KidPos[0] = new int[] { 0, 10 };
        KidPos[1] = new int[] { 0, 20 };
        KidPos[2] = new int[] { 10, 0 };
        KidPos[3] = new int[] { 10, 10 };
        KidPos[4] = new int[] { 10, 20 };
        KidPos[5] = new int[] { 20, 0 };
        KidPos[6] = new int[] { 20, 10 };
        KidPos[7] = new int[] { 20, 20 };

        //ベストタイム読み込み
        besttimes[0] = PlayerPrefs.GetFloat("BestTime_0", 99999.0f);
        besttimes[1] = PlayerPrefs.GetFloat("BestTime_1", 99999.0f);
        besttimes[2] = PlayerPrefs.GetFloat("BestTime_2", 99999.0f);
        besttimes[3] = PlayerPrefs.GetFloat("BestTime_3", 99999.0f);
        besttimes[4] = PlayerPrefs.GetFloat("BestTime_4", 99999.0f);
        besttimes[5] = PlayerPrefs.GetFloat("BestTime_5", 99999.0f);
        //besttimes[0] = PlayerPrefs.GetFloat("BestTime_0" + level + "_1", 999.90f);
        //PlayerPrefs.SetFloat("HIGHTIME_" + level + "_1", hightime1);

        //バナー広告を表示させるためにInvokeをはさむ（GameTitle内にtimeScale=0があるため）
        Invoke("GameTitle", 1.05f);
    }

    // Update is called once per frame
    void Update()
    {
        //自機の動きはGameManagerでコントロールする（自機はGameManagerに追従して動く）
        p1 = this.transform.position;
        //迷子回収ゲージの表示
        im_front.fillAmount = (level - maigo) / 5.0f;
        //経過時間表示
        thistime = (Time.time - timepoint) * 10;
        if (!goalflag)
        {
            TextTime.text = string.Format("{0:00000}", Mathf.Clamp(thistime, 0, 10000));
        }
        else
        {
            TextTime.text = string.Format("{0:00000}", Mathf.Clamp(timerecord, 0, 10000));
        }
        TextTimeP.text = TextTime.text;
        //移動ボタンの表示の有無
        if (wall_down || key_push || goalflag)
        {
            button_down.SetActive(false);
        }
        else
        {
            button_down.SetActive(true);
        }
        if (wall_up || key_push || goalflag)
        {
            button_up.SetActive(false);
        }
        else
        {
            button_up.SetActive(true);
        }
        if (wall_left || key_push || goalflag)
        {
            button_left.SetActive(false);
        }
        else
        {
            button_left.SetActive(true);
        }
        if (wall_right || key_push || goalflag)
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
            //遊び方説明などの表示の有無
            LvSelect.SetActive(lvsel);
            if (!lvsel) 
            {
                Howto.SetActive(!menu);
                BestTime.SetActive(menu);
            }
            else
            {
                Howto.SetActive(false);
                BestTime.SetActive(false);
            }
        }
        else
        {
            TitleUI.SetActive(false);
            menu = false;
            lvsel = false;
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
        //リザルト画面の表示の有無
        if (scene == 2)
        {
            ResultUI.SetActive(true);
        }
        else
        {
            ResultUI.SetActive(false);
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

        Shuffle(KidPos);
    }
    public void MazeMake2(float x, float y)
    {
        int m = Random.Range(0, MazeBlock.Length);
        int n = Random.Range(0, 4);
        Instantiate(MazeBlock[m], new Vector3(x, y, 0.0f), Quaternion.Euler(0, 0, 90 * n));
    }
    public void KidsSet(int n)
    {
        if (n > 0)
        {
        int x = KidPos[n][0];
        int y = KidPos[n][1];
        int a = Random.Range(0, 10);
        int b = Random.Range(0, 10);
        Instantiate(LostKid, new Vector3(x + a, y + b, 0.0f), Quaternion.identity);
        KidsSet(n - 1);
        }
        else
        {
            timepoint = Time.time;
            goalflag = false;
            return;
        }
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
        mainCamera.SetActive(true);
        subCamera.SetActive(false);
        Time.timeScale = 0.0f;
        scene = 0;
        this.transform.position = Vector3.one;
        map = false;
        pause = false;
        giveup = false;
        goalflag = false;
        key_push = false;
        PausePanel.SetActive(pause);
        GiveupPanel.SetActive(giveup);
        TextRecordTime.text = string.Format("ベストタイム\n\r\n{0:00000}\r\n{1:00000}\r\n{2:00000}\r\n{3:00000}\r\n{4:00000}\r\n{5:00000}", besttimes[0], besttimes[1], besttimes[2], besttimes[3], besttimes[4], besttimes[5]);
        MusicManager.Instance.MusicChange(0);
    }
    public void GameStart()
    {
        maigo = level;
        KidsSet(level);
        MazeMake();
        mainCamera.SetActive(true);
        subCamera.SetActive(false);
        im_back.fillAmount = level / 5.0f;
        Time.timeScale = 1.0f;
        scene = 1;
        this.transform.position = Vector3.zero;
        MusicManager.Instance.MusicChange(1);
    }
    public void GameClear()
    {
        MusicManager.Instance.MusicStop();
        SoundManager.Instance.Play("おめでとう");
        Conglaturations.SetActive(true);
        timerecord = thistime;
        goalflag = true;
        TextTimeR.text = TextTime.text;
        TextBestTime.text = TextTime.text;
        TextTimeR.text = string.Format("{0:00000}", timerecord);
        if (timerecord < besttimes[level])
        {
            besttimes[level] = timerecord;
            PlayerPrefs.SetFloat("BestTime_" + level, timerecord);
        }
        TextBestTime.text = string.Format("{0:00000}", besttimes[level]);
        Invoke("GameResult", 2.0f);
    }
    public void GameResult()
    {
        CancelInvoke(); 
        Conglaturations.SetActive(false);
        mainCamera.SetActive(true);
        subCamera.SetActive(false);
        Time.timeScale = 0.0f;
        scene = 2;
        AdsCount++;
        this.transform.position = Vector3.zero;
        im_front_r.fillAmount = im_front.fillAmount;
        MusicManager.Instance.MusicChange(2);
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
    public void GiveupChange()
    {
        giveup = !giveup;
        GiveupPanel.SetActive(giveup);
    }
    private void Shuffle(int[][] num)
    {
        for (int i = 0; i < num.Length; i++)
        {
            //（説明１）現在の要素を預けておく
            temp = num[i];
            //（説明２）入れ替える先をランダムに選ぶ
            randomIndex = Random.Range(0, num.Length);
            //（説明３）現在の要素に上書き
            num[i] = num[randomIndex];
            //（説明４）入れ替え元に預けておいた要素を与える
            num[randomIndex] = temp;
        }
    }
}
