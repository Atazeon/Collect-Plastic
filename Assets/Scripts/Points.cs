using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Points : MonoBehaviour
{
    public static int score;
    public Text scoreText;
    Timer timer;
    [SerializeField] AudioClip pointsSound;
    [SerializeField] AudioClip timeSound;
    [SerializeField] AudioClip bombSound;
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;
    SceneLoader sceneLoader;

    // Start is called before the first frame update
    void Start()
    {
        sceneLoader = FindObjectOfType<SceneLoader>();
        score = 0;
        scoreText.text = score.ToString();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (currentHealth <= 0.1) { sceneLoader.LoadNextScene(); }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Points")
        {
            score = score + 10;
            scoreText.text = score.ToString();
            AudioSource.PlayClipAtPoint(pointsSound, Camera.main.transform.position);
            Destroy(other.gameObject);
        }
        else if( other.gameObject.tag == "Time")
        {
            Timer.currentTime = Timer.currentTime +5;
            AudioSource.PlayClipAtPoint(timeSound, Camera.main.transform.position);
            Destroy(other.gameObject);
        }
        else if (other.gameObject.tag == "Bomb")
        {
            TakeDamage(1);
            AudioSource.PlayClipAtPoint(bombSound, Camera.main.transform.position);
            Destroy(other.gameObject);
        }
    }
    void TakeDamage(int damage)
    {
        currentHealth -= damage;

        healthBar.SetHealth(currentHealth);
    }
}