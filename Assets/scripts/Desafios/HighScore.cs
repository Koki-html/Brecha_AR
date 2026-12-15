// HighScore.cs · Desafío ★ «Récord de puntaje»
// Guarda el mejor puntaje en el teléfono (PlayerPrefs) y lo muestra en los
// paneles de fin. Llama a Guardar() desde un evento o desde GameManager.

using TMPro;
using UnityEngine;

public class HighScore : MonoBehaviour
{
    [SerializeField] private TMP_Text textoRecord;
    private const string Clave = "BrechaAR_Record";

    private void Start() { Mostrar(PlayerPrefs.GetInt(Clave, 0)); }

    // Al final de GameManager.Terminar() agrega:
    //   HighScore hs = FindObjectOfType<HighScore>();
    //   if (hs != null) hs.Guardar();
    public void Guardar()
    {
        int record = PlayerPrefs.GetInt(Clave, 0);
        int puntaje = GameManager.Instance.Puntaje;
        if (puntaje > record)
        {
            record = puntaje;
            PlayerPrefs.SetInt(Clave, record);
            PlayerPrefs.Save();
        }
        Mostrar(record);
    }

    private void Mostrar(int record)
    {
        if (textoRecord != null) textoRecord.text = "Récord: " + record;
    }
}
