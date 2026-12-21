using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
public class ExplodeCircle : MonoBehaviour
{
    public float power = 800f;
    public float radius = 3f;
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space)) //spacebar will trigger explode
        {
            print("Exploding ...");
            Explode();
        }
    }
    void Explode()
    {
        Vector2 explosionPos = transform.position; //moves the explosion
        Collider2D[] Colliders =
       Physics2D.OverlapCircleAll(explosionPos, radius); //takes the radius we input and creates the explosion
        foreach (Collider2D hit in Colliders)
        {
        Rigidbody2D rigidbody =
hit.GetComponent<Rigidbody2D>();
            if (rigidbody != null)
                rigidbody.AddExplosionForce(power,
               explosionPos, radius);
            Debug.Log("The objects explode");
        }
        
    }
    void OnDrawGizmosSelected()
    {
        // Creates a red circle to show radius of explosion
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
