using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public Transform target;
    public Action onDestroy;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        if (target == null && GameObject.FindWithTag("Player") != null)
            target = GameObject.FindWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        if (target == null) return;
        Vector3 dir = (target.position - transform.position);
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
            rb.MovePosition(rb.position + dir.normalized * speed * Time.fixedDeltaTime);
    }

    public event Action destroyed;
    void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}