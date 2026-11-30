using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    Common,
    Uncommon,
    Rare
}

public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.
    [SerializeField] private Rarity _rarity;
    private Katamari _katamari;

    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _katamari = FindAnyObjectByType<Katamari>();
        _colliders = GetComponentsInChildren<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
        _gameController = FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect ()
    {
        // Set the new parent and position of the Collectable.
        transform.SetParent(_katamari.transform);
        // Disable all of this object's colliders.
        foreach(Collider collider in _colliders)
        {
            collider.enabled = false;
        }
        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        _rigidbody.isKinematic = true;

        // Tell the GameController that we collected this item. 
        _gameController.CollectItem(_rarity);
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (Vector3 dropSpot)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        transform.SetParent(null);
        //  and give it a new position ABOVE the Katamari sphere.
        transform.position = dropSpot;

        // Enable all of this object's colliders.
        foreach (Collider collider in _colliders)
        {
            collider.enabled = true;
        }

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        _rigidbody.AddForce(Vector3.up * 3f, ForceMode.Impulse);
        // Tell the UI that we removed this item.   
        _gameController.RemoveItem(_rarity);
        
    }
}