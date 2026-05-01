using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform puertaIzquierda;
    public Transform puertaDerecha;

    public float distanciaApertura = 1.5f;
    public float velocidadAbrir = 3f;
    public float velocidadCerrar = 3f;

    private Vector3 posInicialIzq;
    private Vector3 posInicialDer;
    private Vector3 posAbiertaIzq;
    private Vector3 posAbiertaDer;

    private bool open = false;
    private bool close = false;

    public bool isOpened;
    public bool isClosed;

    void Start()
    {
        posInicialIzq = puertaIzquierda.localPosition;
        posInicialDer = puertaDerecha.localPosition;

        posAbiertaIzq = posInicialIzq + new Vector3(-distanciaApertura, 0, 0);
        posAbiertaDer = posInicialDer + new Vector3(distanciaApertura, 0, 0);

        isClosed = true;
        isOpened = false;
    }

    void Update()
    {
        if (open)
        {
            puertaIzquierda.localPosition = Vector3.MoveTowards(puertaIzquierda.localPosition, posAbiertaIzq, velocidadAbrir * Time.deltaTime);

            puertaDerecha.localPosition = Vector3.MoveTowards(puertaDerecha.localPosition, posAbiertaDer, velocidadAbrir * Time.deltaTime);
            
        }
        if(close)
        {
            puertaIzquierda.localPosition = Vector3.MoveTowards(puertaIzquierda.localPosition, posInicialIzq, velocidadCerrar * Time.deltaTime);

            puertaDerecha.localPosition = Vector3.MoveTowards(puertaDerecha.localPosition, posInicialDer, velocidadCerrar * Time.deltaTime);
        }

        if (Vector3.Distance(puertaIzquierda.localPosition, posAbiertaIzq) < 0.001f && Vector3.Distance(puertaDerecha.localPosition, posAbiertaDer) < 0.001f)
        {
            isOpened = true;
            isClosed = false;
        }else if(Vector3.Distance(puertaIzquierda.localPosition, posInicialIzq) < 0.001f && Vector3.Distance(puertaDerecha.localPosition, posInicialDer) < 0.001f)
        {
            isOpened = false;
            isClosed = true;
        }
        else
        {
            isOpened = false;
            isClosed = false;
        }
    }

    public void OpenDoor()
    {
        open = true;
        close = false;
    }

    public void CloseDoor()
    {
        open = false;
        close = true;
    }
    public void NothingDoor()
    {
        open = false;
        close = false;
    }
}
