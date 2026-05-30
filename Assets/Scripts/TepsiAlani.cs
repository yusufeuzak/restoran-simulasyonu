using UnityEngine;

public class TepsiAlani : MonoBehaviour
{
    public enum AlanTipi { Hamur, Kiyma, Merdane }

    public AlanTipi tip;
    public Tepsi tepsi;

    public void Tiklandi()
    {
        if (tepsi == null) return;
        switch (tip)
        {
            case AlanTipi.Hamur:   tepsi.HamurEkle();     break;
            case AlanTipi.Kiyma:   tepsi.KiymaEkle();     break;
            case AlanTipi.Merdane: tepsi.MerdaneBaslat(); break;
        }
    }
}
