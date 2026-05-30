using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class YenidenBaslaButon : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
            GameManager.Instance?.OyunuYeniden());
    }
}
