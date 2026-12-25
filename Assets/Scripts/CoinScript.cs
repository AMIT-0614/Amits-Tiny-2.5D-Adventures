using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinScript : MonoBehaviour
{

    public GameHandler GH;
    public AudioClip coinsound;
    void Start()
    {
        GH = GameObject.Find("ScoreCanvas").GetComponent<GameHandler>();    
    }

    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        GH.score++;
        AudioSource.PlayClipAtPoint(coinsound, transform.position, 0.5f);
        Destroy(gameObject);
    }
}
