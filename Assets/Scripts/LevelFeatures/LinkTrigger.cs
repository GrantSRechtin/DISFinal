using Unity.VisualScripting;
using UnityEngine;

public class LinkTrigger : MonoBehaviour
{

    [SerializeField] int linkNum = 0;

    [SerializeField] GameObject object1;
    [SerializeField] GameObject object2;

    IGravitizable grav1;
    IGravitizable grav2;

    void Awake()
    {
        grav1 = object1.GetComponent<IGravitizable>();
        grav2 = object2.GetComponent<IGravitizable>();
        
        if (grav1 == null || grav2 == null) 
        {
            enabled = false;
            return;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Why no work");
            GravityController gc = GravityController.Instance;

            gc.StartLink(linkNum, grav1, grav1.GetAnchor(linkNum));
            gc.EndLink(linkNum, grav2, grav2.GetAnchor(linkNum));

            enabled = false;
        }
    }
}
