using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    public Transform alvo;
    public float suavidade = 5f;
    private Vector3 offset;
    void Start()
    {
        if (alvo != null)
            offset = transform.position - alvo.position;
    }
    void LateUpdate()
    {
        if (alvo == null)
            return;
        Vector3 destino = alvo.position + offset;
        destino.z = transform.position.z;
        transform.position = Vector3.Lerp(
        transform.position,
        destino,
        suavidade * Time.deltaTime
        );
    }
}