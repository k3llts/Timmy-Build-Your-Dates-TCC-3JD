using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Config : MonoBehaviour
{
    public AudioMixer Audiio;
    public Slider volume;
    public Slider sensib;


    void Start()
    {
        //pega o valor salvo na memoria, se não tiver usa esse aqui
        float sensiSalva = PlayerPrefs.GetFloat("Sensibilidade", 0.5f);
        sensib.value = sensiSalva;

        volume.value = 1f;
        Volume(0.5f);


        int qualidadeAtual = PlayerPrefs.GetInt("NivelQualidade", 2);
        QualitySettings.SetQualityLevel(qualidadeAtual, true);
    }
    public void Sensibilidade(float valor)
    {
        //deixa o valor salvo na memoria, as outras cenas podem ler
        PlayerPrefs.SetFloat("Sensibilidade", valor);
    }

    public void Volume(float numero)
    {
        //muda o valor do slider para o do som
        Audiio.SetFloat("ParametroAudio", Mathf.Log10(numero) * 20);
    }



   public void Batata() 
    {
        GuardarQualidade(0);
    }
    public void Low()
    {
        GuardarQualidade(1);
    }
    public void Mid()
    {
        GuardarQualidade(2);
    }
    public void Ultra()
    {
        GuardarQualidade(3);
    }

    private void GuardarQualidade(int indice)
    {
        QualitySettings.SetQualityLevel(indice, true);
        PlayerPrefs.SetInt("NivelQualidade", indice);
        PlayerPrefs.Save(); // Garante que o valor seja gravado na memória imediatamente
    }
}
