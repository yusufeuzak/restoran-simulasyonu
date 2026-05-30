using UnityEngine;

[CreateAssetMenu(fileName = "Karakter_", menuName = "Restoran/Karakter Verisi")]
public class KarakterVerisi : ScriptableObject
{
    public string karakterAdi;
    public Sprite normalSprite;
    public Sprite kizginSprite;
    public Sprite mutluSprite;
}
