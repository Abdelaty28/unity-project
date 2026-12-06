using UnityEngine;
using TMPro;

public class timecounter : MonoBehaviour
{
    private TextMeshProUGUI time1;
    private static float timer = 10f;
    public GameObject timeIsUp;

    void Start()
    {
        timer = 10f;
        Time.timeScale = 1;
        coinscore.scorevalue = 0;
    }

    void Update()
    {
        time1 = GetComponent<TextMeshProUGUI>();
        timer -= Time.deltaTime;
        time1.text = "time left:" + Mathf.Round(timer);

        if (timer <= 0)
        {
            timeIsUp.gameObject.SetActive(true);
            Time.timeScale= 0;
        }
    }
}