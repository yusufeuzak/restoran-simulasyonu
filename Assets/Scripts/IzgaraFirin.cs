using UnityEngine;
using System.Collections;

public class IzgaraFirin : MonoBehaviour
{
    public enum Durum { Bos, Pisiyor, Pismis }

    [Header("Sprite'lar")]
    public Sprite sisCigSprite;
    public Sprite sisPismisSprite;
    public Sprite urunSprite;

    [Header("Yiyecek görseli")]
    public SpriteRenderer yiyecekRenderer;

    [Header("Progress Bar")]
    public Transform barArka;
    public Transform barDolu;

    [Header("Ayarlar")]
    public float pisirmeSuresi = 3f;

    private Durum _durum = Durum.Bos;
    public Durum Surumdur => _durum;

    private float _barDoluOrijScaleX;
    private bool  _barHazir;

    void Awake()
    {
        if (yiyecekRenderer != null)
            yiyecekRenderer.gameObject.SetActive(false);

        if (barDolu != null && barDolu.localScale.x > 0.0001f)
        {
            _barDoluOrijScaleX = barDolu.localScale.x;
            _barHazir = true;
        }
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null) barDolu.gameObject.SetActive(false);
    }

    public void PisirmeBaslat()
    {
        if (_durum != Durum.Bos) return;
        StartCoroutine(Pisir());
    }

    public void Sifirla()
    {
        StopAllCoroutines();
        _durum = Durum.Bos;
        if (yiyecekRenderer != null) yiyecekRenderer.gameObject.SetActive(false);
        GizleVeRestore();
    }

    private IEnumerator Pisir()
    {
        _durum = Durum.Pisiyor;

        if (yiyecekRenderer != null)
        {
            yiyecekRenderer.gameObject.SetActive(true);
            yiyecekRenderer.sprite = sisCigSprite;
        }
        if (barArka != null) barArka.gameObject.SetActive(true);
        if (barDolu != null) barDolu.gameObject.SetActive(true);
        SetBarDolum(0f);

        float gecen = 0f;
        while (gecen < pisirmeSuresi)
        {
            gecen += Time.deltaTime;
            SetBarDolum(gecen / pisirmeSuresi);
            yield return null;
        }

        GizleVeRestore();
        _durum = Durum.Pismis;

        if (yiyecekRenderer != null)
            yiyecekRenderer.sprite = sisPismisSprite;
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
