using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
public class BearPatrolAI : MonoBehaviour
{
    [Header("IA - Configuración")]
    public Transform targetPlayer;
    public Transform[] waypoints;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4.5f;

    [Header("Detección")]
    public float visionRange = 10f;
    public Transform eyesPos;

    // Componentes internos
    NavMeshAgent agent;
    Animator anim;
    Rigidbody rb;
    
    // Estados
    private int currentWaypointIndex = 0;
    private bool isChasing = false;
    private bool isStunned = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        // Intentamos buscar el animator en los hijos automáticamente
        anim = GetComponentInChildren<Animator>();

        // Configuración inicial segura
        rb.isKinematic = true; // El NavMesh manda al principio
        agent.updateRotation = true;
    }

    void Update()
    {
        if (isStunned) return; // Si fue empujado, no calcula nada más

        // 1. Detección
        if (CanSeePlayer()) isChasing = true;
        else isChasing = false;

        // 2. Movimiento
        if (isChasing) Perseguir();
        else Patrullar();

        // 3. Animación
        if (anim != null) anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    // --- VISIÓN ---
    bool CanSeePlayer()
    {
        if (targetPlayer == null) return false;
        Vector3 origin = (eyesPos != null) ? eyesPos.position : transform.position + Vector3.up;
        Vector3 dir = (targetPlayer.position - origin).normalized;
        float dist = Vector3.Distance(transform.position, targetPlayer.position);

        if (dist > visionRange) return false;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, visionRange))
        {
            if (hit.collider.CompareTag("Player")) return true;
        }
        return false;
    }

    // --- RUTINAS DE MOVIMIENTO ---
    void Patrullar()
    {
        if (waypoints.Length == 0) return;
        agent.speed = patrolSpeed;
        agent.destination = waypoints[currentWaypointIndex].position;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
    }

    void Perseguir()
    {
        agent.speed = chaseSpeed;
        agent.destination = targetPlayer.position;
    }

    // --- EMPUJÓN (AddForce) ---
    public void RecibirEmpujon(Vector3 fuerza)
    {
        StartCoroutine(RutinaEmpujon(fuerza));
    }

    IEnumerator RutinaEmpujon(Vector3 fuerza)
    {
        isStunned = true;

        // APAGAMOS NavMesh (IA) y PRENDEMOS Rigidbody (Física)
        agent.enabled = false;
        rb.isKinematic = false;

        // Empujón seco
        rb.AddForce(fuerza, ForceMode.Impulse);
        Debug.Log("¡Oso empujado!");

        // Tiempo tirado en el suelo/empujado
        yield return new WaitForSeconds(1.5f);

        // Volvemos a la normalidad
        rb.isKinematic = true; // Apagar física
        agent.enabled = true;  // Prender IA (Aquí es donde se "pega" al suelo)
        isStunned = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}