using UnityEngine;
using TMPro;
using DreamNoms.HeartSystem;
using DreamNoms.HeartSystem.EventSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Can Sistemi")]
    public HealthController healthController;
    public HeartEvents heartEvents;

    [Header("UI")]
    public TextMeshProUGUI puanText;

    [Header("Game Over")]
    public GameObject      gameOverPanel;
    public TextMeshProUGUI gameOverPuanText;

    [Header("Ürün Puanları")]
    public UrunPuan[] urunPuanlar = new UrunPuan[0];

    private int  _puan = 0;
    private bool _oyunBittiMi;
    public  bool OyunBittiMi => _oyunBittiMi;

    public int Puan
    {
        get => _puan;
        set
        {
            _puan = value;
            if (puanText != null)
                puanText.text = "Puan: " + _puan;
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        if (heartEvents != null)
            heartEvents.OnDeath += OyunBitti;
    }

    void OnDisable()
    {
        if (heartEvents != null)
            heartEvents.OnDeath -= OyunBitti;
    }

    public void PuanEkle(int miktar)
    {
        Puan += miktar;
    }

    public void SiparisTamamlandi(Sprite[] siparisler)
    {
        int toplam = 0;
        foreach (Sprite urun in siparisler)
            foreach (UrunPuan up in urunPuanlar)
                if (up.urunSprite == urun) { toplam += up.puan; break; }
        PuanEkle(toplam);
    }

    public void HasarAl(float miktar = 1f)
    {
        if (healthController != null)
            healthController.TakeDamage(miktar);
    }

    private void OyunBitti()
    {
        _oyunBittiMi = true;
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverPuanText != null) gameOverPuanText.text = "Puan: " + _puan;
    }

    public void OyunuYeniden()
    {
        Time.timeScale = 1f;
        string sahneAdi = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Debug.Log("OyunuYeniden çağrıldı, sahne: " + sahneAdi);
        UnityEngine.SceneManagement.SceneManager.LoadScene(sahneAdi);
    }
}

[System.Serializable]
public class UrunPuan
{
    public Sprite urunSprite;
    public int    puan;
}
