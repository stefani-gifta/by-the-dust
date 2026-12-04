using System.Collections;
using UnityEngine;

public class VisitorManager : MonoBehaviour
{
    [Header("Visitor Settings")] 
    [SerializeField] private VisitorMovement[] visitorPrefabs;
    [SerializeField] private Transform spawnPoint;

    [Header("Timing")] 
    [SerializeField] private float firstVisitorDelay = 0f;
    [SerializeField] private float delayBetweenVisitors = 1f;
    [SerializeField] private bool loop = false;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (visitorPrefabs.Length >= 0)
        {
            StartCoroutine(RunVisitors());
        }
    }

    private IEnumerator RunVisitors()
    {
        yield return new WaitForSeconds(firstVisitorDelay);

        do
        {
            foreach (VisitorMovement prefab in visitorPrefabs)
            {
                VisitorMovement visitor = SpawnVisitor(prefab);
                yield return new WaitForSeconds(delayBetweenVisitors);
            }
        } while (loop);
    }

    private VisitorMovement SpawnVisitor(VisitorMovement prefab)
    {
        Transform point = spawnPoint != null ? spawnPoint : transform;
        VisitorMovement visitor = Instantiate(prefab, point.position, point.rotation);
        visitor.Begin();
        return visitor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}