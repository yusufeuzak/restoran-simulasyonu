using UnityEngine;

public class DonerHazirlama : MonoBehaviour
{
    public Tabak[] tabaklar = new Tabak[4];
    public DonerMalzemeAlani[] malzemeAlanlari = new DonerMalzemeAlani[3];

    public bool MalzemeEkle(DonerMalzemeAlani.Malzeme malzeme)
    {
        foreach (Tabak t in tabaklar)
        {
            if (t == null) continue;
            if (t.MalzemeEkle(malzeme)) return true;
        }
        return false;
    }
}
