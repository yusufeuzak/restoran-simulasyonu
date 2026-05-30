using UnityEngine;
using System.Collections;

public class Firin : MonoBehaviour
{
    public enum Durum { Bos, Pisiyor, Pismis }

    [Header("Görseller")]
    public SpriteRenderer pidePismisRenderer;
    public Sprite         pidePismisSprite;
    public Sprite         urunSprite;

    [Header("Progress Bar")]
    public Transform barArka;
    public Transform barDolu;
    public float     pisirmeSuresi = 5f;

    private Durum _durum = Durum.Bos;
    public  Durum Surumdur => _durum;

    private float _barDoluOrijScaleX;
    private bool  _barHazir;

    void Start()
    {
        if (pidePismisRenderer != null) pidePismisRenderer.gameObject.SetActive(false);

        if (barDolu != null && barDolu.localScale.x > 0.0001f)
        {
            _barDoluOrijScaleX = barDolu.localScale.x;
            _barHazir = true;
        }
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null) barDolu.gameObject.SetActive(false);
    }

    public bool PideEkle()
    {
        if (_durum != Durum.Bos) return false;
        _durum = Durum.Pisiyor;
        StartCoroutine(PisirmeCo());
        return true;
    }

    public void Sifirla()
    {
        StopAllCoroutines();
        _durum = Durum.Bos;
        if (pidePismisRenderer != null) pidePismisRenderer.gameObject.SetActive(false);
        GizleVeRestore();
    }

    private IEnumerator PisirmeCo()
    {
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

        if (pidePismisRenderer != null)
        {
            if (pidePismisSprite != null) pidePismisRenderer.sprite = pidePismisSprite;
            pidePismisRenderer.gameObject.SetActive(true);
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
