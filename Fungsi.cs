using UnityEngine;
using UnityEngine.UI;

public class fungsi : MonoBehaviour
{
    [Header("Panel Setting")]
    public GameObject panelSetting;

    // Start dipanggil sebelum frame pertama
    void Start()
    {
        // Pastikan panel setting tertutup saat game mulai
        if (panelSetting != null)
            panelSetting.SetActive(false);
    }

    // Fungsi untuk membuka halaman Setting
    public void BukaSetting()
    {
        if (panelSetting != null)
            panelSetting.SetActive(true);
    }

    // Fungsi untuk menutup halaman Setting (untuk tombol Close)
    public void TutupSetting()
    {
        if (panelSetting != null)
            panelSetting.SetActive(false);
    }

    // Fungsi untuk tombol New Game
    public void NewGame()
    {
        // Ganti "NamaScene" dengan nama scene game lo
        UnityEngine.SceneManagement.SceneManager.LoadScene("NamaScene");
    }

    // Fungsi untuk tombol Exit
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Keluar"); // Hanya muncul di Editor
    }
}