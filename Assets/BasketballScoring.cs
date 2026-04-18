using UnityEngine;
using TMPro;

public class BasketballScoring : MonoBehaviour
{
    [Header("Puntuación")]
    public int puntos = 0;
    public TextMeshProUGUI textoScore;
    
    [Header("Audio (Opcional)")]
    public AudioSource audioCanasta;
    
    [Header("Homenaje")]
    public GameObject imagenRecuerdo;
    public float tiempoFadeIn = 3f;
    public AudioClip musicaEmotiva;
    
    private bool pelotaDentro = false;
    private bool homenajeActivado = false;
    private AudioSource audioSource;

  void Start()
{
    ActualizarUI();
    
    if (imagenRecuerdo != null)
    {
        Renderer renderer = imagenRecuerdo.GetComponent<Renderer>();
        Material mat = renderer.material;

        // Asegurar que el color base sea blanco
        mat.color = new Color(1, 1, 1, 0); // invisible pero listo
    }

    audioSource = GetComponent<AudioSource>();
}

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Basketball") && !pelotaDentro)
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null && rb.velocity.y < 0)
            {
                pelotaDentro = true;
                AnotarCanasta();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Basketball"))
        {
            pelotaDentro = false;
        }
    }

    void AnotarCanasta()
    {
        puntos += 1; // 🔥 CAMBIADO
        ActualizarUI();
        
        if (audioCanasta != null)
        {
            audioCanasta.Play();
        }
        
        Debug.Log("¡Canasta! Puntos: " + puntos);
        
        if (puntos >= 3 && !homenajeActivado) // 🔥 CAMBIADO
        {
            MostrarHomenaje();
        }
    }

    void MostrarHomenaje()
    {
        homenajeActivado = true;
        Debug.Log("¡Homenaje activado!");
        
        if (musicaEmotiva != null && audioSource != null)
        {
            audioSource.PlayOneShot(musicaEmotiva);
        }
        
        if (imagenRecuerdo != null)
        {
            StartCoroutine(FadeInImagen());
        }
    }

    System.Collections.IEnumerator FadeInImagen()
    {
        Renderer renderer = imagenRecuerdo.GetComponent<Renderer>();
        Material mat = renderer.material;
        Color color = mat.color;

        float tiempo = 0f;

        while (tiempo < tiempoFadeIn)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 0.7f, tiempo / tiempoFadeIn);
            color.a = alpha;
            mat.color = color;
            yield return null;
        }

        color.a = 0.7f;
        mat.color = color;
    }

    void ActualizarUI()
    {
        if (textoScore != null)
        {
            textoScore.text = "Puntos: " + puntos;
        }
    }
}