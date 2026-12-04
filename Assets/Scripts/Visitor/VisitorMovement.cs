using System;
using UnityEngine;

public class VisitorMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private Vector3 movementDirection = Vector3.forward;
    [SerializeField] private float maxDistance = 20f;
    
    [Header("Finish")]
    [SerializeField] private bool destroyOnFinish = true;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string walkingParameter = "IsWalking";
    
    private string currentState = "Idle";
    private Vector3 startPosition;

    private void Awake()
    {
        movementDirection = movementDirection.normalized;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Begin()
    {
        startPosition = transform.position;
        currentState = "Walking";
        UpdateAnimation();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentState == "Walking")
        {
            Walk();
        }
    }

    private void Walk()
    {
        transform.Translate(movementDirection * movementSpeed * Time.deltaTime, Space.World);
        if (HasReachedDestination())
        {
            UpdateAnimation();
            currentState = "Stopped";
        }
    }

    private bool HasReachedDestination()
    {
        return Vector3.Distance(startPosition, transform.position) >= maxDistance;
    }

    private void UpdateAnimation()
    {
        if (animator != null)
        {
            animator.SetBool(walkingParameter, true);
        }
    }
}
