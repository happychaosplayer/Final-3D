using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    private List<Collectable> _katamariCollection = new List<Collectable>();
    // Then, uncomment the code in SetSpherePosition().

    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...

    // ------------------------------------------------------------------------

    private void Awake()
    {
        _sphereTransform = transform.GetChild(0);
    }

    private void OnTriggerEnter(Collider otherCollider)
    {
        // Find the Collectable Component on the object we collided with.
        Collectable collectable = otherCollider.gameObject.GetComponent<Collectable>();
        if (otherCollider.gameObject.tag.Equals("Ground")) { return; }
        // Modify this if statement to ALSO check and make sure the Collectable
        //      actually exists, since we might collide with other kinds of objects too.

        if (otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude && collectable != null) {
            // Grow the SPHERE OBJECT, which should be a CHILD of the Katamari object,
            //      by _radiusGrowAmount.
            _sphereTransform.localScale *= _radiusGrowAmount;
            _katamariCollection.Add(collectable);
            

            NPC npc = otherCollider.gameObject.GetComponent<NPC>();
            if (npc != null)
            {
                npc.PickUp();
            }   

            // AFTER growing the sphere, call SetSpherePosition() to update the sphere's position.
            SetSpherePosition();
            // Add the new Collectable to our list of hit objects.


            // Tell the Collectable that we want to collect it.
            collectable.Collect();
            // If the object has an NPC Component, let it know about being collected
            //      by calling PickUp on the NPC.

            _equipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter (Collision collision)
    {
        // Modify this if statement to ALSO check if we have any entries in our
        //  katamari collection
        if (collision.gameObject.tag.Equals("Ground")) { return; }

        Debug.Log("Collision");
        if (collision.gameObject.tag.Equals("Obstacle") && _katamariCollection.Count > 0)
        {
            Debug.Log("Parameters True");
            // SHRINK the katamari SPHERE by _radiusGrowAmount.
            // AFTER changing its size, call SetSpherePosition() to fix its position.
            _sphereTransform.localScale /= _radiusGrowAmount;
            SetSpherePosition();
            // Grab a RANDOM member of our katamari collection.
            Collectable randomCollectable = _katamariCollection[Random.Range(0, _katamariCollection.Count)];
            // Generate a position to drop it at- preferably by launching it far above the katamari sphere.
            Vector3 dropSpot = transform.position + Vector3.up * 2f;
            // Then, DROP that Collectable.
            randomCollectable.Drop(dropSpot);
            // Finally, remove the entry from the _katamariCollection.
            _katamariCollection.Remove(randomCollectable);

            _unequipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        foreach(Collectable collectable in _katamariCollection)
        {
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
                Debug.LogError("null item in katamari collectables list");
            }
        }
    }
    
}
