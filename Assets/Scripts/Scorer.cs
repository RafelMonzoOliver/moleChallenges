using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scorer : MonoBehaviour
{
    [SerializeField] ParticleSystem celebration;
    bool hasChildren = true;
    
    bool hasCelebrated = false;

    void Update()
    {
        if (transform.childCount == 0 && !hasCelebrated)
        {
            StartCoroutine(ShowParticles());
        }
    }

    IEnumerator ShowParticles()
    {
        hasCelebrated = true;
        celebration.Play();
        yield return new WaitForSeconds(1f);
        celebration.Stop();
    }
}
