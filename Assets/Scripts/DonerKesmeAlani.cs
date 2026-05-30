using UnityEngine;

public class DonerKesmeAlani : MonoBehaviour
{
    public DonerMakinesi donerMakinesi;

    public void Tiklandi()
    {
        if (donerMakinesi != null)
            donerMakinesi.Kes();
    }
}
