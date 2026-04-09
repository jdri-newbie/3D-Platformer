using UnityEngine;

public class Enemy : MonoBehaviour
{
   public float speed;
   public Transform target;
   public int playerDamage = 2;

   void Update()
   {
    //Change NPC position every frame
    transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

    //Turns NPC each frame to face target 
    transform.LookAt(target.position);
   }

   //Damage to player when collided
 private void OnTriggerEnter(Collider other)
    {
        Health playerHealth = other.GetComponent<Health>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(playerDamage);
        }
    }

}
