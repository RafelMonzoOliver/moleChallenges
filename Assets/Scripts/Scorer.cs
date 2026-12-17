using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scorer : MonoBehaviour
{
    [SerializeField] ParticleSystem celebration;
    bool hasChildren = true;
    
    bool hasCelebrated = false;

    private List<GameObject> moles;
    
    Timer timer;

    private void Start()
    {
        timer = GameObject.FindAnyObjectByType<Timer>();
        foreach (Transform child in transform)
        {
            moles.Add(child.gameObject);
        }
    }

    void Update()
    {
        if (transform.childCount == 0 && !hasCelebrated)
        {
            StartCoroutine(ShowParticles());
            StartCoroutine(SlowCelebration());
        }
    }

    IEnumerator ShowParticles()
    {
        hasCelebrated = true;
        celebration.Play();
        yield return new WaitForSeconds(1f);
        celebration.Stop();
    }

    IEnumerator SlowCelebration()
    {
        Time.timeScale = 0.5f;
        yield return new WaitForSecondsRealtime(1f);
        Time.timeScale = 1f;
        timer.tiempo = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddMole()
    {
        foreach (GameObject mole in moles)
        {
            Instantiate(mole);
        }
    }
}
