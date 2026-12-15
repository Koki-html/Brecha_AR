
using UnityEngine;

public class VibrationFeedback : MonoBehaviour
{
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager != null)
        {
            gameManager.AlRecibirDanio += Vibrar;
            Debug.Log("Vibración conectada al GameManager.");
        }
        else
        {
            Debug.LogError("No se encontró GameManager.");
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.AlRecibirDanio -= Vibrar;
    }

    public void Vibrar()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject vibrator =
                activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
            using (AndroidJavaClass vibrationEffect =
                new AndroidJavaClass("android.os.VibrationEffect"))
            using (AndroidJavaObject efecto =
                vibrationEffect.CallStatic<AndroidJavaObject>(
                    "createOneShot", 250L, -1))
            {
                if (vibrator.Call<bool>("hasVibrator"))
                    vibrator.Call("vibrate", efecto);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error de vibración: " + e.Message);
        }
#endif
    }
}
