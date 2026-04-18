using System.Collections;
using UnityEngine;

public class BowlingGameManager : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody bola;
    public Transform puntoRespawn;
    public BowlingPin[] pinos;

    [Header("Configuración")]
    public float velocidadMinima = 2f;
    public float tiempoEspera = 5f;

    private bool lanzamientoDetectado = false;

    void Update()
    {
        DetectarLanzamiento();
    }

    void DetectarLanzamiento()
    {
        if (!lanzamientoDetectado && bola.velocity.magnitude > velocidadMinima)
        {
            lanzamientoDetectado = true;
            Debug.Log("🎳 Lanzamiento detectado");

            StartCoroutine(EvaluarTiro());
        }
    }

    IEnumerator EvaluarTiro()
    {
        // Espera a que termine el movimiento
        yield return new WaitForSeconds(tiempoEspera);

        int caidos = ContarPinos();
        Debug.Log("Pinos caídos: " + caidos);

        ResetearTodo();
    }

    int ContarPinos()
    {
        int caidos = 0;

        foreach (BowlingPin pin in pinos)
        {
            if (pin.EstaCaido())
                caidos++;
        }

        return caidos;
    }

    void ResetearTodo()
    {
        // Reset bola
        bola.velocity = Vector3.zero;
        bola.angularVelocity = Vector3.zero;
        bola.transform.position = puntoRespawn.position;
        bola.transform.rotation = Quaternion.identity;

        // Reset pinos
        foreach (BowlingPin pin in pinos)
        {
            pin.Resetear();
        }

        lanzamientoDetectado = false;

        Debug.Log("🔄 Escena reseteada");
    }
}