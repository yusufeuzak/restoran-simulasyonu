using UnityEngine;
using System.Collections;

public class DonerMakinesi : MonoBehaviour
{
    public enum Durum { Bos, Hazirlaniyor, Dolu }

    [Header("Görseller")]
    public SpriteRenderer donerRenderer;
    public Sprite         donerBosSprite;
    public Sprite         donerDoluSprite;

    [Header("Progress Bar")]
    public Transform barArka;
    public Transform barDolu;
    public float     hazirlamaSuresi = 3f;

    [Header("Ayarlar")]
    public int porsiyonSayisi = 2;

    private Durum _durum = Durum.Bos;
    public  Durum Surumdur => _durum;
    private int _kalanPorsiyon = 0;

    private float _barDoluOrijScaleX;
    private bool  _barHazir;

    void Start()
    {
        if (donerRenderer != null && donerBosSprite != null)
            donerRenderer.sprite = donerBosSprite;

        if (barDolu != null && barDolu.localScale.x > 0.0001f)
        {
            _barDoluOrijScaleX = barDolu.localScale.x;
            _barHazir = true;
        }
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null) barDolu.gameObject.SetActive(false);
    }

    public void Kes()
    {
        if (_durum != Durum.Bos) return;
        _durum = Durum.Hazirlaniyor;
        StartCoroutine(HazirlamaCo());
    }

    private IEnumerator HazirlamaCo()
    {
        if (barArka != null) barArka.gameObject.SetActive(true);
        if (barDolu != null) barDolu.gameObject.SetActive(true);
        SetBarDolum(0f);

        float gecen = 0f;
        while (gecen < hazirlamaSuresi)
        {
            gecen += Time.deltaTime;
            SetBarDolum(gecen / hazirlamaSuresi);
            yield return null;
        }

        GizleVeRestore();
        _durum = Durum.Dolu;
        _kalanPorsiyon = porsiyonSayisi;
        if (donerRenderer != null && donerDoluSprite != null)
            donerRenderer.sprite = donerDoluSprite;
    }

    public void DonerHarcandi()
    {
        if (_durum != Durum.Dolu) return;
        _kalanPorsiyon--;
        if (_kalanPorsiyon <= 0)
        {
            _durum = Durum.Bos;
            if (donerRenderer != null && donerBosSprite != null)
                donerRenderer.sprite = donerBosSprite;
        }
    }

    private void GizleVeRestore()
    {
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null)
        {
            barDolu.gameObject.SetActive(false);
            if (_barHazir) { Vector3 s = barDolu.localScale; s.x = _barDoluOrijScaleX; barDolu.localScale = s; }
        }
    }

    private void SetBarDolum(float oran)
    {
        if (!_barHazir || barDolu == null) return;
        Vector3 s = barDolu.localScale;
        s.x = _barDoluOrijScaleX * Mathf.Clamp01(oran);
        barDolu.localScale = s;
    }
}
