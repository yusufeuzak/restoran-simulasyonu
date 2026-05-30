using UnityEngine;

public class SalgamMakinesi : MonoBehaviour
{
    // Soldan sağa sırayla atanacak 3 bardak
    public IcecekYuvasi[] bardaklar = new IcecekYuvasi[3];

    public void MakineyeTiklandi()
    {
        foreach (IcecekYuvasi bardak in bardaklar)
        {
            if (bardak.Surumdur == IcecekYuvasi.Durum.Bos)
            {
                bardak.DoldurBaslat();
                return;
            }
        }
        // Hepsi doluysa hiçbir şey yapma
    }
}
