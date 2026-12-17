using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField]private ParticleSystem ps;
    bool hasCelebrated = false;

    private void Start()
    {
    }

    private void Update()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            print("Aww, you got me"); 
            
            StartCoroutine(ShowParticles());
        }
    }
    
    IEnumerator ShowParticles()
    {
        hasCelebrated = true;
        ps.Play();
        yield return new WaitForSeconds(1f);
        ps.Stop();
        Destroy(gameObject);
    }
}
