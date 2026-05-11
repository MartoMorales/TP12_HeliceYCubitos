using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Interfaz : MonoBehaviour
{
    public TextMeshProUGUI Tiempo;
    public TextMeshProUGUI Perdiste;
    public float tiempocorrido = 0f;
    private GameObject Button;
    private bool empezar;
    // Start is called before the first frame update
    void Start()
    {
        Perdiste.gameObject.SetActive(false);
        Button = GameObject.FindWithTag("Button");
    }


        public void EmpezarJuego(){
            Perdiste.gameObject.SetActive(false);
            tiempocorrido += Time.deltaTime;
            Button.gameObject.SetActive(false);
            empezar = true;

        }
        public void ActualizarReloj(float tiempo)
    {
        int minutos = Mathf.FloorToInt(tiempo / 60);
        int segundos = Mathf.FloorToInt(tiempo % 60);
        int centesimas = Mathf.FloorToInt((tiempo * 100) % 100);
        Tiempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}


