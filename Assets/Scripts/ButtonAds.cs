using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.TextCore.Text;

public class ButtonAds : MonoBehaviour
{
    private string mystr;
    private TextMeshProUGUI mytext;
    private string mystr1;
    private string mystr2;

    // Start is called before the first frame update
    void Start()
    {
        mytext = this.gameObject.GetComponent<TextMeshProUGUI>();
        mystr = mytext.text;
        mystr1 = mystr.Substring(0, mystr.IndexOf(">") + 1);
        mystr2 = mystr.Remove(0, mystr.IndexOf(">") + 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.AdsCount < 5)
        {
            mytext.text = mystr2;
        }
        else 
        {
            mytext.text = mystr;
        }
    }
}
