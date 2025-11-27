using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public float fuerzaEmpuje = 20f; // Auméntala si el oso pesa mucho
    public float distanciaAtaque = 4f; // Qué tan cerca tienes que estar

    void Update()
    {
        // Clic Izquierdo para atacar
        if (Input.GetMouseButtonDown(0)) 
        {
            IntentarEmpujar();
        }
    }

    void IntentarEmpujar()
    {
        // Lanzamos un rayo desde el centro exacto de la pantalla/cámara
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Si el rayo choca con algo dentro de la distancia...
        if (Physics.Raycast(ray, out hit, distanciaAtaque))
        {
            // Buscamos el script del oso (en el objeto tocado o en sus padres)
            BearPatrolAI oso = hit.transform.GetComponent<BearPatrolAI>();
            if (oso == null) oso = hit.transform.GetComponentInParent<BearPatrolAI>();

            if (oso != null)
            {
                // 1. Calculamos la dirección: Desde el Jugador -> Hacia el Oso
                Vector3 direccionEmpuje = (hit.transform.position - transform.position).normalized;

                // 2. CORRECCIÓN IMPORTANTE: Aplastamos la altura a 0.
                // Esto elimina cualquier fuerza hacia arriba o abajo.
                direccionEmpuje.y = 0;

                // 3. Normalizamos de nuevo para asegurar que la fuerza sea constante
                direccionEmpuje = direccionEmpuje.normalized;

                // 4. Aplicamos el empujón
                oso.RecibirEmpujon(direccionEmpuje * fuerzaEmpuje);
                
                Debug.Log("¡Oso empujado horizontalmente!");
            }
        }
    }
}