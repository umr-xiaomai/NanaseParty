/********************************************
*********** Unity2019 By 男孩无衣 ************
* 功能描述:
*********************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DogHead : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Image>().alphaHitTestMinimumThreshold = 0.5f;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Bee")
        {
            StartCoroutine(EndGame());
        }
    }

    IEnumerator EndGame()
    {
        print("游戏结束");
        yield return new WaitForSeconds(1);
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void StartGame()
    {
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        int time = 10;
        while (time-- > 0)
        {
            yield return new WaitForSeconds(1);
        }
        StartCoroutine(EndGame());
    }
}
