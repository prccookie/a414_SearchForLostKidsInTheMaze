using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonText : MonoBehaviour
{
    [SerializeField]
    private GameObject HowtoPlay00;
    [SerializeField]
    private GameObject Record00;
    [SerializeField]
    private GameObject LevelSelect00;
    [SerializeField]
    private GameObject HowtoPlay01;
    [SerializeField]
    private GameObject Record01;
    [SerializeField]
    private GameObject LevelSelect01;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HowtoPlay00.SetActive(HowtoPlay01.activeSelf);
        Record00.SetActive(Record01.activeSelf);
        LevelSelect00.SetActive(LevelSelect01.activeSelf);
    }
}
