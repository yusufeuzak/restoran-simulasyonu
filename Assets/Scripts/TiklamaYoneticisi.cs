using UnityEngine;
using UnityEngine.InputSystem;

public class TiklamaYoneticisi : MonoBehaviour
{
    private const float SURUKLE_ESIK = 0.15f;

    // Bekleme durumu
    private bool _bekliyor;
    private Vector2 _pressPos;
    private Sprite _bekleyenUrun;
    private SpriteRenderer _bekleyenSR;
    private System.Action _bekleyenSifirla;

    // Aktif sürükleme
    private GameObject _hayalet;
    private Sprite _surukleUrun;
    private System.Action _surekleSifirla;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.OyunBittiMi) return;

        // Aktif drag
        if (_hayalet != null)
        {
            MoveHayalet();
            if (Mouse.current.leftButton.wasReleasedThisFrame)
                BırakSurukle();
            return;
        }

        // Bekleme: drag mı, tıklama mı?
        if (_bekliyor)
        {
            if (Vector2.Distance(WorldPos(), _pressPos) > SURUKLE_ESIK)
            {
                BaslatSurukle(WorldPos());
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                _bekliyor = false;
                TemizleBekleme();
                MakineKontrol(_pressPos);
            }
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
            HandlePress();
    }

    private void HandlePress()
    {
        Vector2 dunyaPoz = WorldPos();

        // 1. Dolu içecek bardağı
        IcecekYuvasi icecek = DoluIcecekBul(dunyaPoz);
        if (icecek != null)
        {
            _bekliyor = true;
            _pressPos = dunyaPoz;
            _bekleyenUrun    = icecek.urunSprite;
            _bekleyenSR      = icecek.GetComponent<SpriteRenderer>();
            _bekleyenSifirla = icecek.Sifirla;
            return;
        }

        // 2. Pişmiş ızgara ürünü
        IzgaraFirin ocak = PismisOcakBul(dunyaPoz);
        if (ocak != null)
        {
            _bekliyor = true;
            _pressPos = dunyaPoz;
            _bekleyenUrun    = ocak.urunSprite;
            _bekleyenSR      = ocak.yiyecekRenderer;
            _bekleyenSifirla = ocak.Sifirla;
            return;
        }

        // 3. Tepsideki pide_cig
        SpriteRenderer pideSR;
        System.Action  pideSifirla;
        Tepsi tepsi = PideCigBul(dunyaPoz, out pideSR, out pideSifirla);
        if (tepsi != null)
        {
            _bekliyor = true;
            _pressPos = dunyaPoz;
            _bekleyenUrun    = pideSR.sprite;
            _bekleyenSR      = pideSR;
            _bekleyenSifirla = pideSifirla;
            return;
        }

        // 4. Fırındaki pide_pismis
        Firin firinPismis = PismisFirinBul(dunyaPoz);
        if (firinPismis != null)
        {
            _bekliyor = true;
            _pressPos = dunyaPoz;
            _bekleyenUrun    = firinPismis.urunSprite;
            _bekleyenSR      = firinPismis.pidePismisRenderer;
            _bekleyenSifirla = firinPismis.Sifirla;
            return;
        }

        // 5. Hazır tabak (sadece Hazir ise yakala, değilse geç)
        Tabak tabak = TabakBul(dunyaPoz);
        if (tabak != null)
        {
            _bekliyor = true;
            _pressPos = dunyaPoz;
            _bekleyenUrun    = tabak.urunSprite;
            _bekleyenSR      = tabak.GetComponent<SpriteRenderer>();
            _bekleyenSifirla = tabak.Sifirla;
            return;
        }

        // 6. Makine / fırın tıklaması
        MakineKontrol(dunyaPoz);
    }

    private void MakineKontrol(Vector2 dunyaPoz)
    {
        Collider2D col = Physics2D.OverlapPoint(dunyaPoz);
        if (col == null) return;

        SalgamMakinesi salgam = col.GetComponent<SalgamMakinesi>()
            ?? col.GetComponentInParent<SalgamMakinesi>();
        if (salgam != null) { salgam.MakineyeTiklandi(); return; }

        IzgaraFirinYoneticisi firinYon = col.GetComponent<IzgaraFirinYoneticisi>()
            ?? col.GetComponentInParent<IzgaraFirinYoneticisi>();
        if (firinYon != null) { firinYon.Tiklandi(); return; }

        TepsiAlani tepsiAlani = col.GetComponent<TepsiAlani>()
            ?? col.GetComponentInParent<TepsiAlani>();
        if (tepsiAlani != null) { tepsiAlani.Tiklandi(); return; }

        DonerMalzemeAlani malzemeAlani = col.GetComponent<DonerMalzemeAlani>()
            ?? col.GetComponentInParent<DonerMalzemeAlani>();
        if (malzemeAlani != null) { malzemeAlani.Tiklandi(); return; }

        DonerKesmeAlani kesmeAlani = col.GetComponent<DonerKesmeAlani>()
            ?? col.GetComponentInParent<DonerKesmeAlani>();
        if (kesmeAlani != null) { kesmeAlani.Tiklandi(); return; }

        DonerEkleAlani donerEkle = col.GetComponent<DonerEkleAlani>()
            ?? col.GetComponentInParent<DonerEkleAlani>();
        if (donerEkle != null) donerEkle.Tiklandi();
    }

    // --- Tespit ---

    private Tepsi PideCigBul(Vector2 dunyaPoz, out SpriteRenderer pideSR, out System.Action sifirla)
    {
        pideSR  = null;
        sifirla = null;
        foreach (Tepsi t in FindObjectsByType<Tepsi>(FindObjectsSortMode.None))
        {
            if (t.PozPideCigMi(dunyaPoz, out pideSR, out sifirla))
                return t;
        }
        return null;
    }

    private Tabak TabakBul(Vector2 dunyaPoz)
    {
        Vector3 poz3 = new Vector3(dunyaPoz.x, dunyaPoz.y, 0f);
        foreach (Tabak t in FindObjectsByType<Tabak>(FindObjectsSortMode.None))
        {
            if (t.Surumdur != Tabak.Durum.Hazir) continue;
            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr != null && sr.bounds.Contains(poz3)) return t;
        }
        return null;
    }

    private Firin PismisFirinBul(Vector2 dunyaPoz)
    {
        Vector3 poz3 = new Vector3(dunyaPoz.x, dunyaPoz.y, 0f);
        foreach (Firin f in FindObjectsByType<Firin>(FindObjectsSortMode.None))
        {
            if (f.Surumdur != Firin.Durum.Pismis) continue;
            if (f.pidePismisRenderer == null) continue;
            if (f.pidePismisRenderer.bounds.Contains(poz3)) return f;
        }
        return null;
    }

    private IcecekYuvasi DoluIcecekBul(Vector2 dunyaPoz)
    {
        Vector3 poz3 = new Vector3(dunyaPoz.x, dunyaPoz.y, 0f);
        foreach (IcecekYuvasi ic in FindObjectsByType<IcecekYuvasi>(FindObjectsSortMode.None))
        {
            if (ic.Surumdur != IcecekYuvasi.Durum.Dolu) continue;
            SpriteRenderer sr = ic.GetComponent<SpriteRenderer>();
            if (sr != null && sr.bounds.Contains(poz3)) return ic;
        }
        return null;
    }

    private IzgaraFirin PismisOcakBul(Vector2 dunyaPoz)
    {
        Vector3 poz3 = new Vector3(dunyaPoz.x, dunyaPoz.y, 0f);
        foreach (IzgaraFirin oc in FindObjectsByType<IzgaraFirin>(FindObjectsSortMode.None))
        {
            if (oc.Surumdur != IzgaraFirin.Durum.Pismis) continue;
            if (oc.yiyecekRenderer == null) continue;
            if (oc.yiyecekRenderer.bounds.Contains(poz3)) return oc;
        }
        return null;
    }

    // --- Sürükleme ---

    private void BaslatSurukle(Vector2 poz)
    {
        _bekliyor = false;
        _surukleUrun    = _bekleyenUrun;
        _surekleSifirla = _bekleyenSifirla;
        SpriteRenderer kaynakSR = _bekleyenSR;
        TemizleBekleme();

        _hayalet = new GameObject("Hayalet");
        SpriteRenderer sr = _hayalet.AddComponent<SpriteRenderer>();
        sr.sprite       = kaynakSR != null ? kaynakSR.sprite : null;
        sr.sortingOrder = 10;
        sr.color        = new Color(1f, 1f, 1f, 0.75f);
        _hayalet.transform.position   = new Vector3(poz.x, poz.y, 0f);
        _hayalet.transform.localScale = kaynakSR != null ? kaynakSR.transform.lossyScale : Vector3.one;
    }

    private void MoveHayalet()
    {
        Vector2 poz = WorldPos();
        _hayalet.transform.position = new Vector3(poz.x, poz.y, 0f);
    }

    private void BırakSurukle()
    {
        Vector2    dunyaPoz = WorldPos();
        Collider2D col      = Physics2D.OverlapPoint(dunyaPoz);

        if (col != null && _surukleUrun != null)
        {
            Musteri musteri = col.GetComponent<Musteri>();
            if (musteri != null)
            {
                bool kabul = musteri.IcecekTeslimAl(_surukleUrun);
                if (kabul) _surekleSifirla?.Invoke();
            }

            FirinAlani firinAlani = col.GetComponent<FirinAlani>()
                ?? col.GetComponentInParent<FirinAlani>();
            if (firinAlani != null && firinAlani.firin != null)
            {
                bool kabul = firinAlani.firin.PideEkle();
                if (kabul) _surekleSifirla?.Invoke();
            }
        }

        if (_hayalet != null) Destroy(_hayalet);
        _hayalet        = null;
        _surukleUrun    = null;
        _surekleSifirla = null;
    }

    private void TemizleBekleme()
    {
        _bekleyenUrun    = null;
        _bekleyenSR      = null;
        _bekleyenSifirla = null;
    }

    private Vector2 WorldPos()
    {
        return Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
}
