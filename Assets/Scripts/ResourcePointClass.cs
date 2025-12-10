using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ResourcePointClass : MonoBehaviour
{
    public ResourcePointScriptableObject resourcePointSource;
    private ResourcePointScriptableObject resourcePointValues;
    private float cycleDuration = 0f;
    private float pointsPerCycle = 0f;
    private WaitForSeconds waitDuration;
    public List<PlayerClass> queue; 
    private bool isActive = true;

    void Start()
    {
        if (resourcePointSource == null) return; 

        queue = new List<PlayerClass>();
        //[Skill24] Populate class properties in an instantiated object from the instantiating class
        //instantiate the ScriptableObject and immediately use its data to populate the GameObject's tag
        resourcePointValues = Instantiate(resourcePointSource); 
        gameObject.tag = resourcePointValues.resourceName; 
        cycleDuration = resourcePointValues.cycleDuration;
        pointsPerCycle = resourcePointValues.pointsPerCycle;
        waitDuration = new WaitForSeconds(cycleDuration); 

        StartCoroutine(GiveResource());
    }

    // Called by Player when entering trigger
    public void StartGathering(PlayerClass go)
    {
        queue.Add(go); 
    }

    // Called by Player when exiting trigger
    public void StopGathering(PlayerClass go)
    {
        queue.Remove(go); 
    }

    IEnumerator GiveResource()
    {
         while (isActive) 
        {
            // Loop through everyone waiting and give them resources
            foreach (PlayerClass player in queue)
            {
                player.ReceiveResource(pointsPerCycle, resourcePointValues.resourceName); 
            }
            yield return waitDuration; 
        }
    }
}