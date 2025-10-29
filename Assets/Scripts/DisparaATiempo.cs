using UnityEngine;
using TMPro;
using Unity.VisualScripting;
public class DisparaATiempo : MonoBehaviour
{
    
    [SerializeField]
    // Time limits in seconds
    public float maxTime = 3.0f;
    public float golMin = 1.00f;
    public float golMax = 2.00f;
    public float falta1Min = 0.50f;
    public float falta1Max = 1.00f;
    public float falta2Min = 1.30f;
    public float falta2Max = 2.00f;

    // UI Elements
    [SerializeField]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI reaultText;

    private float currentTime = 0.0f;
    private bool isRunning = false;
    
    
    void Update()
    {
        if (isRunning)
        {
            // Avanzar el tiempo continuamente y lo reinicia si supera el maximo
            currentTime += Time.deltaTime;
            if (currentTime >= maxTime)
            {
                currentTime = 0.0f;
            }
           timeText.text = currentTime.ToString("F2") + "s";
        }
        
        // Detiene el tiempo al presionar la barra espaciadora
        if (Input.GetKeyDown(KeyCode.Space) && isRunning)
        {
            isRunning = false;
            CheckResult();
        }
        
        // Inicia el tiempo al presionar la barra espaciadora
        else if (Input.GetKeyDown(KeyCode.Space) && !isRunning)
        {
            isRunning = true;
            currentTime = 0.0f;
            reaultText.text = "";
        }
    }

    void CheckResult()
    {
        if (currentTime >= golMin && currentTime <= golMax)
        {
            reaultText.text = "¡GOLAZO!" + currentTime.ToString("F2");
        }
        else if (currentTime >= falta1Min && currentTime <= falta1Max || currentTime >= falta2Min && currentTime <= falta2Max)
        {
            reaultText.text = "¡FALTA!" + currentTime.ToString("F2");
        }
        else
        {
            reaultText.text = "¡CORNER!" + currentTime.ToString("F2") + "s";
        }
    }
}
