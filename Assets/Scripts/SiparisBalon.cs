using UnityEngine;

public class SiparisBalon : MonoBehaviour
{
    [Header("Slot ayarları")]
    public float slotAraligi = 0.3f;
    public float slotY       = 0.05f;
    public float ikonScale   = 0.4f;

    [Header("Sprite başına özel ölçek")]
    public OzelIkonAyar[] ozelAyarlar = new OzelIkonAyar[0];

    [System.Serializable]
    public class OzelIkonAyar
    {
        public Sprite sprite;
        public float  scaleX = 0.4f;
        public float  scaleY = 0.4f;
    }

    [Header("Zaman barı referansları (sahnede ayarla)")]
    public Transform barArka;
    public Transform barDolu;

    private SpriteRenderer[] _slotlar    = new SpriteRenderer[3];
    private Sprite[]         _siparisler = new Sprite[3];
    private bool[]           _tamamlandi = new bool[3];
    private int              _siparisAdedi;

    // Bar fill — orijinal scale bir kez ölçülür, sıfırlanmaz
    private float _barDoluOrijScaleX = -1f;
    private bool  _barHazir;

    void Awake()
    {
        for (int i = 0; i < 3; i++)
        {
            Transform t = transform.Find("SiparisSlot_" + i);
            if (t != null) _slotlar[i] = t.GetComponent<SpriteRenderer>();
        }
    }

    public void SiparisAyarla(Sprite[] siparisler)
    {
        int sayi = Mathf.Clamp(siparisler != null ? siparisler.Length : 0, 0, 3);
        _siparisAdedi = sayi;

        for (int i = 0; i < 3; i++)
        {
            _siparisler[i] = null;
            _tamamlandi[i] = false;
            if (_slotlar[i] != null) _slotlar[i].gameObject.SetActive(false);
        }

        if (sayi == 0) return;

        float baslangicX = -(sayi - 1) * slotAraligi / 2f;
        for (int i = 0; i < sayi; i++)
        {
            if (_slotlar[i] == null) continue;
            _siparisler[i] = siparisler[i];
            _slotlar[i].gameObject.SetActive(true);
            _slotlar[i].sprite = siparisler[i];
            _slotlar[i].transform.localPosition = new Vector3(baslangicX + i * slotAraligi, slotY, 0f);

            Vector2 olcek = IkonOlcekBul(siparisler[i]);
            _slotlar[i].transform.localScale = new Vector3(olcek.x, olcek.y, 1f);
            _slotlar[i].color = new Color(1f, 1f, 1f, 0.4f);
        }
    }

    private Vector2 IkonOlcekBul(Sprite sprite)
    {
        if (sprite != null && ozelAyarlar != null)
            foreach (OzelIkonAyar ayar in ozelAyarlar)
                if (ayar.sprite == sprite) return new Vector2(ayar.scaleX, ayar.scaleY);
        return new Vector2(ikonScale, ikonScale);
    }

    public bool TeslimEt(Sprite urun, out bool hepsiTamam)
    {
        hepsiTamam = false;
        bool eslesti = false;

        for (int i = 0; i < _siparisAdedi; i++)
        {
            if (_tamamlandi[i] || _siparisler[i] != urun) continue;
            _tamamlandi[i] = true;
            eslesti = true;
            if (_slotlar[i] != null) _slotlar[i].color = Color.white;
            break;
        }

        if (!eslesti) return false;

        hepsiTamam = true;
        for (int i = 0; i < _siparisAdedi; i++)
            if (!_tamamlandi[i]) { hepsiTamam = false; break; }

        return true;
    }

    // --- Zaman barı ---

    public void ZamanBarBaslat()
    {
        if (barArka == null || barDolu == null) return;

        // Orijinal scale'i yalnızca ilk geçerli ölçümde kaydet
        if (_barDoluOrijScaleX < 0f && barDolu.localScale.x > 0.0001f)
            _barDoluOrijScaleX = barDolu.localScale.x;

        if (_barDoluOrijScaleX < 0f) return; // henüz ölçülemediyse çık

        barArka.gameObject.SetActive(true);
        barDolu.gameObject.SetActive(true);
        _barHazir = true;
        SetBarDolum(1f);
    }

    public void ZamanBarAyarla(float oran) => SetBarDolum(oran);

    public void ZamanBarGizle()
    {
        // Scale'i sıfırla ki sonraki müşteri tam dolu başlasın
        if (barDolu != null && _barDoluOrijScaleX > 0f)
        {
            Vector3 s = barDolu.localScale;
            s.x = _barDoluOrijScaleX;
            barDolu.localScale = s;
        }
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null) barDolu.gameObject.SetActive(false);
        _barHazir = false;
    }

    void OnDisable()
    {
        if (barArka != null) barArka.gameObject.SetActive(false);
        if (barDolu != null) barDolu.gameObject.SetActive(false);
        _barHazir = false;
    }

    private void SetBarDolum(float oran)
    {
        if (!_barHazir || barDolu == null || _barDoluOrijScaleX < 0f) return;
        Vector3 s = barDolu.localScale;
        s.x = _barDoluOrijScaleX * Mathf.Clamp01(oran);
        barDolu.localScale = s;
    }
}
