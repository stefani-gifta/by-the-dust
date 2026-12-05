using System;
using UnityEngine;

public class VisitorMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] private Vector3 movementDirection = Vector3.forward;
    [SerializeField] private float maxDistance = 5f;
    
    [Header("Finish")]
    [SerializeField] private bool destroyOnFinish = true;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string walkingParameter = "IsWalking";
    
    [Header("Turning")]
    [SerializeField] private float turnAngle = 90f;
    [SerializeField] private float turnSpeed = 180f;
    
    
    private string currentState = "Idle";
    private Vector3 startPosition;
    private Quaternion targetRotation;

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
        else if (currentState == "Turning")
        {
            Turn();
        }
    }

    private void Walk()
    {
        transform.Translate(movementDirection * movementSpeed * Time.deltaTime, Space.World);
        if (HasReachedDestination())
        {
            targetRotation = transform.rotation * Quaternion.Euler(0f, turnAngle, 0f);
            currentState = "Turning";
            UpdateAnimation();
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
            animator.SetBool(walkingParameter, currentState == "Walking"); 
            Debug.Log(animator.GetCurrentAnimatorStateInfo(0).ToString());
        }
    }

    private void Turn()
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            transform.rotation = targetRotation;
            currentState = "Stopped";
            UpdateAnimation();
        }
    }
}
