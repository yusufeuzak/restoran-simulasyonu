using UnityEngine;
using System.Collections;

public class IcecekYuvasi : MonoBehaviour
{
    public enum Durum { Bos, Doluyor, Dolu }

    [Header("Sprite'lar")]
    public Sprite bosBardakSprite;
    public Sprite doluBardakSprite;

    [Header("Ürün (sipariş eşleştirme)")]
    public Sprite urunSprite;

    [Header("Dolum süresi (saniye)")]
    public float dolumSuresi = 1.5f;

    [Header("Progress Bar")]
    public Transform barDolu;
    public Transform barArka;

    private Durum _durum = Durum.Bos;
    private SpriteRenderer _sr;

    private float _barDoluOrijScaleX;
    private bool  _barHazir;

    public Durum Surumdur => _durum;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _sr.sprite = bosBardakSprite;

        if (barDolu != null && barDolu.localScale.x > 0.0001f)
        {
            _barDoluOrijScaleX = barDolu.localScale.x;
            _barHazir = true;
        }
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null) barDolu.gameObject.SetActive(false);
    }

    public void DoldurBaslat()
    {
        if (_durum == Durum.Bos)
            StartCoroutine(Doldur());
    }

    public void Sifirla()
    {
        StopAllCoroutines();
        _durum = Durum.Bos;
        _sr.sprite = bosBardakSprite;
        GizleVeRestore();
    }

    private IEnumerator Doldur()
    {
        _durum = Durum.Doluyor;
        if (barArka != null) barArka.gameObject.SetActive(true);
        if (barDolu != null) barDolu.gameObject.SetActive(true);
        SetBarDolum(0f);

        float gecen = 0f;
        while (gecen < dolumSuresi)
        {
            gecen += Time.deltaTime;
            SetBarDolum(gecen / dolumSuresi);
            yield return null;
        }

        GizleVeRestore();
        _durum = Durum.Dolu;
        _sr.sprite = doluBardakSprite;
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
