using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public static float currentTime = 0f;
    public float startTime = 20f;
    SceneLoader sceneLoader;
    public Text CountDownText;
    void Start()
    {
        sceneLoader = FindObjectOfType<SceneLoader>();
        currentTime = startTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentTime > 0)
        {
            currentTime -= 1 * Time.deltaTime;
            CountDownText.text = currentTime.ToString("0");
        }

        if (currentTime >= 5f) { CountDownText.color = Color.black; }
        if (currentTime < 5f) { CountDownText.color = Color.red; }
        if (currentTime <= 0.1) { sceneLoader.LoadNextScene(); }
    }
}