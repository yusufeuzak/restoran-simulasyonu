using UnityEngine;
using System.Collections.Generic;

public class MusteriYoneticisi : MonoBehaviour
{
    public static MusteriYoneticisi Instance { get; private set; }

    [Header("Karakterler (random seçilir)")]
    public KarakterVerisi[] karakterler;

    [Header("Slotlar (soldan sağa, maks 3)")]
    public Transform[] slotlar = new Transform[3];

    [Header("Spawn ayarları")]
    public float ilkSpawnGecikmesi = 3f;
    public float spawnAraligi = 10f;

    [Header("Sipariş")]
    public Sprite[] mevcutUrunler;
    public float siparisGecikme = 2f;

    [Header("Zorluk")]
    public float ciftSiparisBaslangic = 60f;
    public float ucluSiparisBaslangic = 120f;

    [SerializeField] private Musteri[] _musteriler = new Musteri[3];

    public int AktifSayi
    {
        get
        {
            int sayi = 0;
            for (int i = 0; i < 3; i++)
                if (_musteriler[i] != null) sayi++;
            return sayi;
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // Editörde görünür olan balonları oyun başında gizle
        foreach (Transform slot in slotlar)
        {
            if (slot == null) continue;
            MusteriSlot ms = slot.GetComponent<MusteriSlot>();
            if (ms != null && ms.siparisBalon != null)
                ms.siparisBalon.gameObject.SetActive(false);
        }
        InvokeRepeating(nameof(OtomatikSpawn), ilkSpawnGecikmesi, spawnAraligi);
    }

    private void OtomatikSpawn()
    {
        if (karakterler == null || karakterler.Length == 0) return;

        var mevcutlar = new HashSet<KarakterVerisi>();
        for (int i = 0; i < 3; i++)
            if (_musteriler[i] != null)
                mevcutlar.Add(_musteriler[i].karakter);

        var uygunlar = new List<KarakterVerisi>();
        foreach (var k in karakterler)
            if (k != null && !mevcutlar.Contains(k))
                uygunlar.Add(k);

        if (uygunlar.Count == 0) return;
        SpawnMusteri(uygunlar[Random.Range(0, uygunlar.Count)]);
    }

    public bool SpawnMusteri(KarakterVerisi veri)
    {
        List<int> boslar = new List<int>();
        for (int i = 0; i < 3; i++)
            if (_musteriler[i] == null && slotlar[i] != null)
                boslar.Add(i);

        if (boslar.Count == 0 || veri == null) return false;

        int secilen      = boslar[0];
        Transform slot   = slotlar[secilen];
        MusteriSlot slotVeri = slot.GetComponent<MusteriSlot>();

        // Karakter objesi
        GameObject obj = new GameObject(veri.karakterAdi);
        obj.transform.position = slot.position;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 2;

        Musteri musteri = obj.AddComponent<Musteri>();
        musteri.KarakterAyarla(veri);

        // Slota sığdır
        if (slotVeri != null && sr.sprite != null)
        {
            Vector2 spriteBoyut = sr.sprite.bounds.size;
            float olcek = Mathf.Min(slotVeri.boyut.x / spriteBoyut.x,
                                    slotVeri.boyut.y / spriteBoyut.y);
            obj.transform.localScale = new Vector3(olcek, olcek, 1f);
        }

        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        if (sr.sprite != null)
            col.size = sr.sprite.bounds.size;

        // Slotun önceden hazır balonunu müşteriye ver
        if (slotVeri != null && slotVeri.siparisBalon != null &&
            mevcutUrunler != null && mevcutUrunler.Length > 0)
        {
            musteri.siparisBalon = slotVeri.siparisBalon;
            int adet = Time.time >= ucluSiparisBaslangic ? 3 :
                       Time.time >= ciftSiparisBaslangic  ? 2 : 1;
            Sprite[] siparis = new Sprite[adet];
            for (int i = 0; i < adet; i++)
                siparis[i] = mevcutUrunler[Random.Range(0, mevcutUrunler.Length)];
            musteri.SiparisAtaVeGoster(siparis, siparisGecikme);
        }

        _musteriler[secilen] = musteri;
        return true;
    }

    public void MusteriKaldir(Musteri musteri)
    {
        // Balonu gizle (slot'un child'ı, yok edilmemeli)
        if (musteri.siparisBalon != null)
            musteri.siparisBalon.gameObject.SetActive(false);

        for (int i = 0; i < 3; i++)
        {
            if (_musteriler[i] != musteri) continue;
            _musteriler[i] = null;
            break;
        }
        Destroy(musteri.gameObject);
    }
}
