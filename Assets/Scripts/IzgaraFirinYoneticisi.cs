using UnityEngine;

public class IzgaraFirinYoneticisi : MonoBehaviour
{
    public IzgaraFirin[] ocaklar = new IzgaraFirin[4];

    public void Tiklandi()
    {
        foreach (IzgaraFirin ocak in ocaklar)
        {
            if (ocak != null && ocak.Surumdur == IzgaraFirin.Durum.Bos)
            {
                ocak.PisirmeBaslat();
                return;
            }
        }
    }
}
