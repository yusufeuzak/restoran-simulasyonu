using UnityEngine;

public class DonerEkleAlani : MonoBehaviour
{
    public DonerMakinesi  donerMakinesi;
    public DonerHazirlama donerHazirlama;

    void Awake()
    {
        if (donerMakinesi == null)
            donerMakinesi = FindFirstObjectByType<DonerMakinesi>();
        if (donerHazirlama == null)
            donerHazirlama = GetComponentInParent<DonerHazirlama>();
    }

    public void Tiklandi()
    {
        if (donerMakinesi == null || donerHazirlama == null) return;
        if (donerMakinesi.Surumdur != DonerMakinesi.Durum.Dolu) return;
        bool eklendi = donerHazirlama.MalzemeEkle(DonerMalzemeAlani.Malzeme.Doner);
        if (eklendi) donerMakinesi.DonerHarcandi();
    }
}
