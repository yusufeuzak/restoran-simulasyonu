using UnityEngine;
using System.Collections;

public class Tepsi : MonoBehaviour
{
    public enum TepsiDurum { Bos, Hamur1, Hamur2, CigPide }

    [Header("Hamur objeleri")]
    public SpriteRenderer hamur1;
    public SpriteRenderer hamur2;

    [Header("Sprite'lar")]
    public Sprite hamurSprite;
    public Sprite hamurCigSprite;
    public Sprite pideCigSprite;

    [Header("Merdane")]
    public Transform merdaneBarArka;
    public Transform merdaneBarDolu;
    public float merdaneSuresi  = 2f;
    public float hamurCigOlcekX = 2f; // pide_hamur olunca yatayda bu kadar büyür

    private TepsiDurum _durum        = TepsiDurum.Bos;
    public  TepsiDurum Durum         => _durum;

    private bool _hamur1Rolled       = false;
    private bool _hamur2Rolled       = false;
    private bool _hamur1KiymaEklendi = false;
    private bool _hamur2KiymaEklendi = false;
    private bool _merdaneAktif       = false;

    // Orijinal scale'ler
    private Vector3 _hamur1BasScale;
    private Vector3 _hamur2BasScale;

    // Progress bar
    private float _barDoluOrijScaleX;
    private bool  _barHazir;

    void Awake()
    {
        if (hamur1 != null) { _hamur1BasScale = hamur1.transform.localScale; hamur1.gameObject.SetActive(false); }
        if (hamur2 != null) { _hamur2BasScale = hamur2.transform.localScale; hamur2.gameObject.SetActive(false); }

        if (merdaneBarDolu != null && merdaneBarDolu.localScale.x > 0.0001f)
        {
            _barDoluOrijScaleX = merdaneBarDolu.localScale.x;
            _barHazir = true;
        }
        if (merdaneBarArka != null) merdaneBarArka.gameObject.SetActive(false);
        if (merdaneBarDolu != null) merdaneBarDolu.gameObject.SetActive(false);
    }

    // ── Hamur ──────────────────────────────────────────────

    public void HamurEkle()
    {
        if (hamur1 != null && !hamur1.gameObject.activeSelf)
        {
            hamur1.gameObject.SetActive(true);
            _durum = (hamur2 != null && hamur2.gameObject.activeSelf) ? TepsiDurum.Hamur2 : TepsiDurum.Hamur1;
            return;
        }
        if (hamur2 != null && !hamur2.gameObject.activeSelf)
        {
            hamur2.gameObject.SetActive(true);
            _durum = TepsiDurum.Hamur2;
        }
    }

    // ── Merdane ────────────────────────────────────────────

    public void MerdaneBaslat()
    {
        if (_merdaneAktif) return;

        if (hamur1 != null && hamur1.gameObject.activeSelf && !_hamur1Rolled)
            StartCoroutine(MerdaneCo(1));
        else if (hamur2 != null && hamur2.gameObject.activeSelf && !_hamur2Rolled)
            StartCoroutine(MerdaneCo(2));
    }

    private IEnumerator MerdaneCo(int hamurNo)
    {
        _merdaneAktif = true;
        if (merdaneBarArka != null) merdaneBarArka.gameObject.SetActive(true);
        if (merdaneBarDolu != null) merdaneBarDolu.gameObject.SetActive(true);
        SetBarDolum(0f);

        float gecen = 0f;
        while (gecen < merdaneSuresi)
        {
            gecen += Time.deltaTime;
            SetBarDolum(gecen / merdaneSuresi);
            yield return null;
        }

        MerdaneGizleVeRestore();
        _merdaneAktif = false;

        SpriteRenderer hedefSR = hamurNo == 1 ? hamur1 : hamur2;
        if (hedefSR == null) yield break;

        // Sprite değiştir ve yatayda genişlet
        if (hamurCigSprite != null) hedefSR.sprite = hamurCigSprite;
        Vector3 olcek = hedefSR.transform.localScale;
        olcek.x = hamurCigOlcekX;
        hedefSR.transform.localScale = olcek;

        if (hamurNo == 1) _hamur1Rolled = true;
        else              _hamur2Rolled = true;
    }

    // ── Kıyma ──────────────────────────────────────────────

    public void KiymaEkle()
    {
        if (pideCigSprite == null) return;

        if (_hamur1Rolled && !_hamur1KiymaEklendi && hamur1 != null)
        {
            hamur1.sprite = pideCigSprite;
            _hamur1KiymaEklendi = true;
        }
        else if (_hamur2Rolled && !_hamur2KiymaEklendi && hamur2 != null)
        {
            hamur2.sprite = pideCigSprite;
            _hamur2KiymaEklendi = true;
        }
    }

    // ── Pide Sürükleme ─────────────────────────────────────

    // Verilen dünya konumunda sürüklenebilir pide_cig var mı?
    public bool PozPideCigMi(Vector2 dunyaPoz, out SpriteRenderer pideSR, out System.Action sifirlaAksiyon)
    {
        pideSR        = null;
        sifirlaAksiyon = null;

        Vector3 poz3 = new Vector3(dunyaPoz.x, dunyaPoz.y, 0f);

        if (_hamur1KiymaEklendi && hamur1 != null && hamur1.gameObject.activeSelf)
        {
            if (hamur1.bounds.Contains(poz3))
            {
                pideSR        = hamur1;
                int no        = 1;
                sifirlaAksiyon = () => HamurAlindi(no);
                return true;
            }
        }

        if (_hamur2KiymaEklendi && hamur2 != null && hamur2.gameObject.activeSelf)
        {
            if (hamur2.bounds.Contains(poz3))
            {
                pideSR        = hamur2;
                int no        = 2;
                sifirlaAksiyon = () => HamurAlindi(no);
                return true;
            }
        }

        return false;
    }

    private void HamurAlindi(int no)
    {
        if (no == 1)
        {
            Resetle(hamur1);
            _hamur1Rolled       = false;
            _hamur1KiymaEklendi = false;
        }
        else
        {
            Resetle(hamur2);
            _hamur2Rolled       = false;
            _hamur2KiymaEklendi = false;
        }
        bool h1 = hamur1 != null && hamur1.gameObject.activeSelf;
        bool h2 = hamur2 != null && hamur2.gameObject.activeSelf;
        if (h1 && h2) _durum = TepsiDurum.Hamur2;
        else if (h1 || h2) _durum = TepsiDurum.Hamur1;
        else _durum = TepsiDurum.Bos;
    }

    // ── Sıfırla ────────────────────────────────────────────

    public void Sifirla()
    {
        StopAllCoroutines();
        _merdaneAktif       = false;
        _hamur1Rolled       = false;
        _hamur2Rolled       = false;
        _hamur1KiymaEklendi = false;
        _hamur2KiymaEklendi = false;
        _durum              = TepsiDurum.Bos;

        Resetle(hamur1);
        Resetle(hamur2);
        MerdaneGizleVeRestore();
    }

    private void Resetle(SpriteRenderer sr)
    {
        if (sr == null) return;
        sr.gameObject.SetActive(false);
        if (hamurSprite != null) sr.sprite = hamurSprite;
        if (sr == hamur1) sr.transform.localScale = _hamur1BasScale;
        else if (sr == hamur2) sr.transform.localScale = _hamur2BasScale;
    }

    // ── Progress Bar ───────────────────────────────────────

    private void MerdaneGizleVeRestore()
    {
        if (merdaneBarArka != null) merdaneBarArka.gameObject.SetActive(false);
        if (merdaneBarDolu != null)
        {
            merdaneBarDolu.gameObject.SetActive(false);
            if (_barHazir) { Vector3 s = merdaneBarDolu.localScale; s.x = _barDoluOrijScaleX; merdaneBarDolu.localScale = s; }
        }
    }

    private void SetBarDolum(float oran)
    {
        if (!_barHazir || merdaneBarDolu == null) return;
        Vector3 s = merdaneBarDolu.localScale;
        s.x = _barDoluOrijScaleX * Mathf.Clamp01(oran);
        merdaneBarDolu.localScale = s;
    }
}
