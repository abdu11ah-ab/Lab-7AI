using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerClass : MonoBehaviour
{
    public PlayerProfileScriptableObject playerNeeds; // The template
    private PlayerProfileScriptableObject playerLevels; // The runtime copy
    public List<AttributeEntryClass> allNeeds;
    public List<AttributeEntryClass> priorityNeeds = new List<AttributeEntryClass>(); 

    private GameObject[] availableResources;
    private GameObject targetResource;
    private AttributeEntryClass targetNeed;
    private string activeNeed;
    public float speed = 5f; 
    private Rigidbody rb;

    private enum State { Idle, Locate, Move, Exit }
    private State state;

    void Start()
    {
        rb = GetComponent<Rigidbody>(); 
        // IMPORTANT: Instantiate a copy so we don't modify the original asset file
        playerLevels = Instantiate(playerNeeds); 
        allNeeds = new List<AttributeEntryClass>(playerLevels.attributes); 

        state = State.Idle;
        StartCoroutine(GameLoop()); 
    }

    void Update()
    {
        // 1. Decay Needs
         foreach (var need in allNeeds) 
        {
            need.currentValue -= need.reduceBy; 

            // 2. Check Critical Logic
            if (need.currentValue < need.criticalValue && !priorityNeeds.Contains(need))
            {
                priorityNeeds.Add(need); 
            }
            else if (need.currentValue > need.fullValue)
            {
                priorityNeeds.Remove(need); 
            }
        }

        // 3. Sort Priority
        if (priorityNeeds.Count > 0)
        {
            // Sort by lowest currentValue first
            //[Skill25] Sort a List of Key / Value pairs
            //
            priorityNeeds.Sort((x, y) => x.currentValue.CompareTo(y.currentValue)); 

            AttributeEntryClass topNeed = priorityNeeds[0]; 

            // If we have a new top priority, switch tasks
            if (targetNeed != topNeed)
            {
                targetNeed = topNeed;
                state = State.Locate; 
            }
        }
    }

    IEnumerator GameLoop()
    {
        while (state != State.Exit)
        {
            switch (state)
            {
                case State.Locate:
                    LocatePriority(); 
                    break;
                case State.Move:
                    yield return StartCoroutine(MoveToPosition()); 
                    break;
            }
            yield return null; 
        }
    }

    void LocatePriority()
    {
        targetResource = null;
        // Find objects matching the resource name (tags were set in ResourcePointClass Start)
        availableResources = GameObject.FindGameObjectsWithTag(targetNeed.resourceName); 

        if (availableResources.Length == 0)
        {
            state = State.Idle; 
            return;
        }

        // Find Closest Algorithm
        float closestDistance = Mathf.Infinity; 
        foreach (GameObject resource in availableResources)
        {
            float dist = Vector3.Distance(transform.position, resource.transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                targetResource = resource; 
            }
        }

        if (targetResource != null) state = State.Move; 
    }

    IEnumerator MoveToPosition()
    {
        state = State.Idle; // Prevent re-entry logic
        float t = 0;
        Vector3 start = transform.position;
        Vector3 end = targetResource.transform.position;

        while (t < 1)
        {
            t += Time.deltaTime / speed; // Adjust speed logic as needed 
            // Using MovePosition via Lerp as requested
            rb.MovePosition(Vector3.Lerp(start, end, t)); 
            yield return null;
        }
    }

    // Interaction Triggers
    void OnTriggerEnter(Collider col)
    {
        // Check if tag matches need AND it has the script
        if (targetNeed != null && col.CompareTag(targetNeed.resourceName))
        {
            ResourcePointClass res = col.GetComponent<ResourcePointClass>();
            if (res != null) res.StartGathering(this); 
        }
    }

    void OnTriggerExit(Collider col)
    {
        ResourcePointClass res = col.GetComponent<ResourcePointClass>();
        if (res != null) res.StopGathering(this); 
    }

    // Called by the Resource Station
    public void ReceiveResource(float amt, string type)
    {
        state = State.Idle; 
        activeNeed = type;

        foreach (var need in allNeeds)
        {
            if (need.resourceName == type && need.currentValue < need.fullValue)
            {
                need.currentValue += amt; 
            }
        }
    }
}