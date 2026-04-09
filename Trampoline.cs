using UnityEngine;

public class Trampoline : MonoBehaviour
{

    public float jumpStrength = 2.5f;

    void OnTriggerEnter(Collider other)
    {
        Jump jump = other.GetComponent<Jump>();
        if (jump != null)
        {
            jump.jumpStrength *= jumpStrength;
        }
    }

    void OnTriggerExit(Collider other)
    {
        Jump jump = other.GetComponent<Jump>();
        if (jump != null)
        {
            jump.jumpStrength /= jumpStrength;
        }
    }

}
