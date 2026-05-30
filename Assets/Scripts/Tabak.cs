using UnityEngine;

public class Tabak : MonoBehaviour
{
    public enum Durum { Bos, Hazirlaniyor, Hazir }

    [Header("Sprite'lar")]
    public Sprite bosSprite;
    public Sprite lavasSprite;
    public Sprite lavasMarulSprite;
    public Sprite lavasSosSprite;
    public Sprite lavasMarulSosSprite;
    public Sprite lavasDonerSprite;
    public Sprite lavasMarulDonerSprite;
    public Sprite lavasSosDonerSprite;
    public Sprite tabakDurumSprite; // lavas+marul+sos+doner → hazır

    [Header("Sipariş eşleşmesi")]
    public Sprite urunSprite;

    private SpriteRenderer _sr;
    private Durum _durum = Durum.Bos;
    public  Durum Surumdur => _durum;

    public bool LavasEklendi { get; private set; }
    public bool MarulEklendi { get; private set; }
    public bool SosEklendi   { get; private set; }
    public bool DonerEklendi { get; private set; }

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        SpriteGuncelle();
    }

    public bool MalzemeEkle(DonerMalzemeAlani.Malzeme malzeme)
    {
        if (_durum == Durum.Hazir) return false;

        switch (malzeme)
        {
            case DonerMalzemeAlani.Malzeme.Lavas:
                if (_durum != Durum.Bos) return false;
                LavasEklendi = true;
                _durum = Durum.Hazirlaniyor;
                SpriteGuncelle();
                return true;

            case DonerMalzemeAlani.Malzeme.Marul:
                if (!LavasEklendi || MarulEklendi) return false;
                MarulEklendi = true;
                SpriteGuncelle();
                return true;

            case DonerMalzemeAlani.Malzeme.Sos:
                if (!LavasEklendi || SosEklendi) return false;
                SosEklendi = true;
                SpriteGuncelle();
                return true;

            case DonerMalzemeAlani.Malzeme.Doner:
                if (!LavasEklendi || DonerEklendi) return false;
                DonerEklendi = true;
                SpriteGuncelle();
                return true;
        }
        return false;
    }

    public void Sifirla()
    {
        _durum       = Durum.Bos;
        LavasEklendi = false;
        MarulEklendi = false;
        SosEklendi   = false;
        DonerEklendi = false;
        SpriteGuncelle();
    }

    private void SpriteGuncelle()
    {
        Sprite hedef;
        if      (LavasEklendi && MarulEklendi && SosEklendi && DonerEklendi)
        {
            hedef  = tabakDurumSprite;
            _durum = Durum.Hazir;
        }
        else if (LavasEklendi && MarulEklendi && DonerEklendi) hedef = lavasMarulDonerSprite;
        else if (LavasEklendi && SosEklendi   && DonerEklendi) hedef = lavasSosDonerSprite;
        else if (LavasEklendi && DonerEklendi)                 hedef = lavasDonerSprite;
        else if (LavasEklendi && MarulEklendi && SosEklendi)   hedef = lavasMarulSosSprite;
        else if (LavasEklendi && MarulEklendi)                 hedef = lavasMarulSprite;
        else if (LavasEklendi && SosEklendi)                   hedef = lavasSosSprite;
        else if (LavasEklendi)                                 hedef = lavasSprite;
        else                                                   hedef = bosSprite;

        if (_sr != null && hedef != null) _sr.sprite = hedef;
    }
}
