using UnityEngine;
using UnityEngine.SceneManagement;

public class ReiniciarJuego : MonoBehaviour
{
    public void Reiniciar()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene("SampleScene");
    }
}
