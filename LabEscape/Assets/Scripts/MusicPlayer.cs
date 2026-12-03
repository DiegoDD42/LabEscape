using UnityEngine;

// Música de fundo que começa no Menu e continua tocando na Fase.
// Também toca o som de clique dos botões: como este objeto não é destruído
// ao trocar de cena, o clique não é cortado pela troca.
// Só pode existir UM: se a cena carregada tiver outra cópia, a cópia é destruída.
public class MusicPlayer : MonoBehaviour
{
    public AudioSource musicSource;   // AudioSource da trilha (Loop ligado)
    public AudioSource sfxSource;     // AudioSource dos efeitos de interface
    public AudioClip clickSound;      // som de clique dos botões

    static MusicPlayer instance;      // a cópia que está tocando

    void Awake()
    {
        // Já existe uma música vinda de outra cena: descarta esta cópia
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Primeira cópia: guarda a referência e mantém o objeto ao trocar de cena
        instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    // Chamado pelos botões (ButtonClickSound). É estático para não depender
    // de referência no Inspector, já que a cópia da cena pode ter sido destruída.
    public static void PlayClick()
    {
        if (instance == null || instance.sfxSource == null || instance.clickSound == null) return;
        instance.sfxSource.PlayOneShot(instance.clickSound);
    }
}