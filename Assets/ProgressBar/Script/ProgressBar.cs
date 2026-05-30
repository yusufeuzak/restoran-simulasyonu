using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


[ExecuteInEditMode]

public class ProgressBar : MonoBehaviour
{

    [Header("Title Setting")]
    public string Title;
    public Color TitleColor;
    public Font TitleFont;
    public int TitleFontSize = 10;

    [Header("Bar Setting")]
    public Color BarColor;   
    public Color BarBackGroundColor;
    public Sprite BarBackGroundSprite;
    [Range(1f, 100f)]
    public int Alert = 20;
    public Color BarAlertColor;

    [Header("Sound Alert")]
    public AudioClip sound;
    public bool repeat = false;
    public float RepeatRate = 1f;

    private Image bar, barBackground;
    private float nextPlay;
    private AudioSource audiosource;
    private Text txtTitle;
    private float barValue;
    public float BarValue
    {
        get { return barValue; }

        set
        {
            value = Mathf.Clamp(value, 0, 100);
            barValue = value;
            UpdateValue(barValue);

        }
    }

        

    private void Awake()
    {
        Transform barT = transform.Find("Bar");
        if (barT != null) bar = barT.GetComponent<Image>();

        Transform barBgT = transform.Find("BarBackground");
        if (barBgT != null) barBackground = barBgT.GetComponent<Image>();

        Transform txtT = transform.Find("Text");
        if (txtT != null)
        {
            txtT.gameObject.SetActive(true);
            txtTitle = txtT.GetComponent<Text>();
        }

        audiosource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (txtTitle != null)
        {
            txtTitle.text      = Title;
            txtTitle.color     = TitleColor;
            txtTitle.font      = TitleFont;
            txtTitle.fontSize  = TitleFontSize;
        }

        if (bar != null) bar.color = BarColor;
        if (barBackground != null)
        {
            barBackground.color  = BarBackGroundColor;
            barBackground.sprite = BarBackGroundSprite;
        }

        UpdateValue(barValue);
    }

    void UpdateValue(float val)
    {
        if (bar != null)
        {
            bar.fillAmount = val / 100;
            bar.color = (Alert >= val) ? BarAlertColor : BarColor;
        }

        if (txtTitle != null)
            txtTitle.text = Title + (string.IsNullOrEmpty(Title) ? "" : " ") + val + "%";
    }


    private void Update()
    {
        if (!Application.isPlaying)
        {
            UpdateValue(50);
            if (txtTitle != null)
            {
                txtTitle.color    = TitleColor;
                txtTitle.font     = TitleFont;
                txtTitle.fontSize = TitleFontSize;
            }
            if (bar != null) bar.color = BarColor;
            if (barBackground != null)
            {
                barBackground.color  = BarBackGroundColor;
                barBackground.sprite = BarBackGroundSprite;
            }
        }
        else
        {
            if (audiosource != null && sound != null && Alert >= barValue && Time.time > nextPlay)
            {
                nextPlay = Time.time + RepeatRate;
                audiosource.PlayOneShot(sound);
            }
        }
    }

}
