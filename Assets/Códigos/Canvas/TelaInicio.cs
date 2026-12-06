using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class TelaInicio : MonoBehaviour
{
    public AudioSource musiquinha;

    //botões
    public GameObject Iniciar;
    public GameObject Config;
    public GameObject Itens;

    //Titulo
    public GameObject Titulo;

    //Telas
    public GameObject painelItens;
    public GameObject telaC;

    public VideoPlayer TocadorVideo;
    public VideoPlayer PreVidio;
    public GameObject pré;
    public GameObject cena;


    [HideInInspector] public static bool ursin = false;
    [HideInInspector] public static bool coracao = false;
    [HideInInspector] public static bool bombom = false;
    [HideInInspector] public static bool globo = false;
    [HideInInspector] public static bool pantelone = false;
    [HideInInspector] public static bool bengala = false;
    [HideInInspector] public static bool coolovo = false;
    [HideInInspector] public static bool cueio = false;
    [HideInInspector] public static bool normalovo = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1.0f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        painelItens.SetActive(false);
        pré.SetActive(true);

        Invoke("PararInicio", 18f);
    }

    // Update is called once per frame
    void Update()
    {
        if (pré.activeSelf  && Input.GetKeyDown(KeyCode.Space)) 
        {
            PararInicio();
        }
        if (cena.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            PararVidio();
        }


    }


    private void PararInicio()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        pré.SetActive(false);
        PreVidio.Stop();
        musiquinha.Play();
        Debug.Log("Parou essa bomba");
    }


    public void jogar()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cena.SetActive(true);
        TocadorVideo.Play();
        Invoke("PararVidio", 130f);
        musiquinha.Stop();
    }


    public void PararVidio()
    {
        SceneManager.LoadScene("Dia12");
    }





    public void VerItens()
    {
        painelItens.SetActive(true);

        Iniciar.SetActive(false);
        Config.SetActive(false);
        Itens.SetActive(false);

        Titulo.SetActive(false);
    }
    public void NaoVerItens()
    {
        painelItens.SetActive(false);

        Iniciar.SetActive(true);
        Config.SetActive(true);
        Itens.SetActive(true);

        Titulo.SetActive(true);
    }



    public void abrirC()
    {
        telaC.SetActive(true);

        Iniciar.SetActive(false);
        Config.SetActive(false);
        Itens.SetActive(false);

        Titulo.SetActive(false);
    }
    public void fecharC()
    {
        telaC.SetActive(false);

        Iniciar.SetActive(true);
        Config.SetActive(true);
        Itens.SetActive(true);

        Titulo.SetActive(true);
    }
}
