using UnityEngine;

public class RechargeZone : MonoBehaviour
{
    // Called when any collider enters this trigger volume
    private void OnTriggerEnter(Collider other)
    {
        // Find the PhoneVisionSystem on the entering object (or its parent)
        // GetComponentInParent searches the object and all parent objects
        PhoneVisionSystem phone = other.GetComponentInParent<PhoneVisionSystem>();

        // If phone system found, tell it player entered recharge zone
        if (phone != null)
            phone.SetRechargeZone(true); // Start recharging battery
    }

    // Called when any collider exits this trigger volume
    private void OnTriggerExit(Collider other)
    {
        // Find the PhoneVisionSystem on the exiting object
        PhoneVisionSystem phone = other.GetComponentInParent<PhoneVisionSystem>();

        // If phone system found, tell it player left recharge zone
        if (phone != null)
            phone.SetRechargeZone(false); // Stop recharging battery
    }
}