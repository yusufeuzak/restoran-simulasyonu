using UnityEngine;

public class DonerMalzemeAlani : MonoBehaviour
{
    public enum Malzeme { Lavas, Marul, Sos, Doner }

    public Malzeme malzeme;
    public DonerHazirlama donerHazirlama;

    public void Tiklandi()
    {
        if (donerHazirlama == null) return;
        donerHazirlama.MalzemeEkle(malzeme);
    }
}
