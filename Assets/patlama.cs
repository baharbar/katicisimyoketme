using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class patlama : MonoBehaviour
{
    public AudioSource Ses_Dosyasi;
    public void SES_PLAY()
    {
        Ses_Dosyasi.Play();
    }
    public void Kapsulluye_Git()
    {
        SceneManager.LoadScene("Kapsullu_Sahne");
    }
    public void Kureliye_Git()
    {
        SceneManager.LoadScene("Kureli_Sahne");
    }
}
