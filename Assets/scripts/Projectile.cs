using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D projectileRb;
    public string target;

    // Start is called before the first frame update
    void Awake()
    {
         projectileRb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        // Destroy bullet if it passes outside the screen
        if(transform.position.magnitude > 1000.0f)
	  {
	      Destroy(gameObject);
	  }
    }

    public void Launch(Vector2 direction, float force)
    {
        // Use the bullet's rigidbody to add force to the bullet
        projectileRb.AddForce(direction * force);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == target)
        {
            // Destroy what the bullet collides with
            Destroy(other.gameObject);
            // Destroy the bullet itself
            Destroy(gameObject);
        }
       
        
        
    }


}
