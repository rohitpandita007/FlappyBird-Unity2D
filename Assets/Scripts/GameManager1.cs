using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager1 : MonoBehaviour
{
    public static GameManager1 Instance;
    public GameObject obstaclePrefab;
    public float timer = 0f;
    public bool isGameOver = false;

    public GameObject GameOverPanel;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        
        isGameOver = false;
        GameOverPanel.SetActive(false);
    }

    public void StartGame()
    {
        Debug.Log("Play button clicked");
        SceneManager.LoadScene("GameScene");
    }


    // Update is called once per frame
    void Update()
    {


        
            if (timer <= 0f)
            {
            if (isGameOver == false)
            {

                GameObject gm = Instantiate(obstaclePrefab, new Vector3(5f, Random.Range(-3f, 0f), 0f), Quaternion.identity);
                Destroy(gm, 5f);
                timer = 2f;
            }

            }
            else
            {
                timer -= Time.deltaTime;

            }
        }

    public void RetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
