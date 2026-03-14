using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision objectWeHit)
    {
        if (objectWeHit.gameObject.CompareTag("Target"))
        {
            if (AimLabManager.Instance != null)
            {
                AimLabManager.Instance.TargetHit();
            }

            CreateBulletImpactEffect(objectWeHit);
            
            Destroy(objectWeHit.gameObject);

            Destroy(gameObject);
        }

        if (objectWeHit.gameObject.CompareTag("Wall"))
        {
            CreateBulletImpactEffect(objectWeHit);
            Destroy(gameObject);
        }
    }

    void CreateBulletImpactEffect(Collision objectWeHit)
    {
        ContactPoint contact = objectWeHit.contacts[0]; 
        
        GameObject hole = Instantiate(
            GlobalReferences.Instance.publicImpactEffectPrefab, 
            contact.point, 
            Quaternion.LookRotation(contact.normal)
        );
        
        hole.transform.SetParent(objectWeHit.gameObject.transform);
    }
}