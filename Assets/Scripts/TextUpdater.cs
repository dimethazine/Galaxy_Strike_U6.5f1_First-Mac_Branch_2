using TMPro;
using UnityEngine;

public class TextUpdater : MonoBehaviour
{
    [SerializeField] private TMP_Text textMeshPro;

    public void Start()
    {
        textMeshPro.text = "Score: 0";
    }
    public void UpdateText(int score)
    {
        textMeshPro.text = "Score: " + score;
    }
}
