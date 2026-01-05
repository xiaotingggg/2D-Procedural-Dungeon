using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//using SpikeTrap = SpikeTrap;

public class SpikeTrap : MonoBehaviour
{

    public Transform spikeMesh;       
    public float spikeUpHeight = 1f;  // How far it rises
    public float speed = 2f;          // Speed of movement
    public float delay = 5f;          // How long spikes stay up/down
    public float cooldownAfterDown = 2f;

    private Vector3 startPos;
    private Vector3 upPos;
    private bool goingUp = true;
    private float timer = 0f;
    private bool cooldownActive = false;
    public bool isSpikeUp { get; private set; } = false;

    private Material spikeMat; 
    private Color originalColor;

    // Track damaged players for this cycle
    private HashSet<Collider2D> damagedThisCycle = new HashSet<Collider2D>();

    void Start()
    {
        startPos = spikeMesh.localPosition;
        upPos = startPos + Vector3.up * spikeUpHeight;

        spikeMat = spikeMesh.GetComponent<Renderer>().material;
        originalColor = spikeMat.color;

    }

    void Update()
    {
        timer += Time.deltaTime;

        if (goingUp)
        {
            spikeMesh.localPosition = Vector3.Lerp(spikeMesh.localPosition, upPos, Time.deltaTime * speed);
            float distance = Vector3.Distance(spikeMesh.localPosition, upPos);
            UpdateOpacity(1f - Mathf.Clamp01(distance / spikeUpHeight));

            if (distance < 0.01f && timer > delay)
            {
                goingUp = false;
                timer = 0f;
                isSpikeUp = true;
                damagedThisCycle.Clear();
            }
        }
        else
        {
            spikeMesh.localPosition = Vector3.Lerp(spikeMesh.localPosition, startPos, Time.deltaTime * speed);
            float distance = Vector3.Distance(spikeMesh.localPosition, startPos);
            UpdateOpacity(Mathf.Clamp01(distance / spikeUpHeight));

            if (distance < 0.01f && !cooldownActive)
            {
                cooldownActive = true;
                isSpikeUp = false;
                timer = 0f;
            }

            if (distance < 0.01f && timer >= cooldownAfterDown)
            {
                goingUp = true;
                cooldownActive = false;
                timer = 0f;
            }
        }
    }

    void UpdateOpacity(float t)
    {
        Color newColor = originalColor;
        newColor.a = Mathf.Clamp01(t);
        spikeMat.color = newColor;
        //Debug.Log("opacity change for spike");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSpikeUp && other.CompareTag("Player") && !damagedThisCycle.Contains(other))
        {
            HeroStats hero = other.GetComponent<HeroStats>();
            if (hero != null)
            {
                hero.TakeSpikeDamage();
                
                damagedThisCycle.Add(other); // Prevent multiple damage in one cycle
            }
        }
    }
}
