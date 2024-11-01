using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AspectManager : MonoBehaviour
{
    public float ScHeight;
    public float ScWidth;
    public float ScAspect;
    public float ScCamera;
    public float ScCamera2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ScHeight = Screen.height;
        ScWidth = Screen.width;
        ScAspect = ScWidth / ScHeight;
        ScCamera = (8 * 0.75f / ScAspect + 8) / 2;
        ScCamera2 = 24 * 0.8f / ScAspect;
        GameManager.Instance.cam1.orthographicSize = ScCamera;
        GameManager.Instance.cam2.orthographicSize = ScCamera2;
        GameManager.Instance.ScAspect = ScAspect;
    }
}
