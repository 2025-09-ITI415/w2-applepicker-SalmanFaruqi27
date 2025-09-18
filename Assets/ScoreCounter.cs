using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreCounter : MonoBehaviour
{
    [Header("Dynamic")]
    public int score = 0;

    private TMP_Text uiText;

    void Start()
    {
        GameObject scoreGO = GameObject.Find("ScoreCounter");
        uiText = scoreGO.GetComponent<TMP_Text>();

        // uiText = GetComponent<Text>();
        uiText.text = score.ToString("#,0");
    }

    void Update()
    {
        uiText.text = score.ToString("#,0"); // This 0 is a zero!
    }
}