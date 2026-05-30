using UnityEngine;
using System.Collections;

public class Musteri : MonoBehaviour
{
    public enum MusteriDurum { Normal, Kizgin, Mutlu }

    [Header("Karakter")]
    public KarakterVerisi karakter;

    [Header("Sipariş (min 1, maks 3)")]
    public Sprite[] siparisler;
    public SiparisBalon siparisBalon;

    [Header("Süre (sipariş başına saniye)")]
    public float siparisBasinaSure = 12f;

    private SpriteRenderer _sr;
    private MusteriDurum   _durum;
    private Coroutine      _sayacCo;
    private bool           _siparisBitti;

    public MusteriDurum Durum => _durum;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        DurumAyarla(MusteriDurum.Normal);
    }

    public void KarakterAyarla(KarakterVerisi veri)
    {
        karakter = veri;
        DurumAyarla(MusteriDurum.Normal);
    }

    public void DurumAyarla(MusteriDurum yeniDurum)
    {
        _durum = yeniDurum;
        if (karakter == null) return;
        _sr.sprite = yeniDurum switch
        {
            MusteriDurum.Kizgin => karakter.kizginSprite,
            MusteriDurum.Mutlu  => karakter.mutluSprite,
            _                   => karakter.normalSprite
        };
    }

    public void SiparisAtaVeGoster(Sprite[] yeniSiparisler, float gecikme)
    {
        siparisler    = yeniSiparisler;
        _siparisBitti = false;
        StartCoroutine(BalonGosterKo(gecikme));
    }

    private IEnumerator BalonGosterKo(float gecikme)
    {
        yield return new WaitForSeconds(gecikme);
        if (siparisBalon == null) yield break;
        siparisBalon.gameObject.SetActive(true);
        siparisBalon.SiparisAyarla(siparisler);

        float toplamSure = siparisler.Length * siparisBasinaSure;
        _sayacCo = StartCoroutine(SayacCo(toplamSure));
    }

    private IEnumerator SayacCo(float toplamSure)
    {
        siparisBalon?.ZamanBarBaslat();
        float kalan = toplamSure;
        while (kalan > 0f)
        {
            kalan -= Time.deltaTime;
            siparisBalon?.ZamanBarAyarla(kalan / toplamSure);
            yield return null;
        }

        if (_siparisBitti) yield break;

        // Süre doldu
        siparisBalon?.ZamanBarAyarla(0f);
        siparisBalon?.ZamanBarGizle();
        _siparisBitti = true;
        GameManager.Instance?.HasarAl();
        DurumAyarla(MusteriDurum.Kizgin);
        StartCoroutine(YokOlCo());
    }

    public bool IcecekTeslimAl(Sprite urun)
    {
        if (_siparisBitti) return false;
        if (siparisBalon == null) return false;

        bool eslesti = siparisBalon.TeslimEt(urun, out bool hepsiTamam);
        if (!eslesti) return false;

        if (hepsiTamam)
        {
            _siparisBitti = true;
            if (_sayacCo != null) StopCoroutine(_sayacCo);
            siparisBalon?.ZamanBarGizle();
            GameManager.Instance?.SiparisTamamlandi(siparisler);
            DurumAyarla(MusteriDurum.Mutlu);
            StartCoroutine(YokOlCo());
        }
        return true;
    }

    private IEnumerator YokOlCo()
    {
        yield return new WaitForSeconds(1f);
        SiparisiTamamla();
    }

    public void SiparisiTamamla()
    {
        MusteriYoneticisi.Instance?.MusteriKaldir(this);
    }
}
