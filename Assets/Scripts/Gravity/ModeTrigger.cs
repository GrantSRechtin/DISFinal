using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ModeTrigger : MonoBehaviour
{
    [SerializeField] int linkNum = 0;

    [SerializeField] GravityMode mode;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(LateModeTrigger());
        }
    }

    IEnumerator LateModeTrigger()
    {
        yield return new WaitForEndOfFrame();
        GravityController gc = GravityController.Instance;

        gc.SetLinkMode(linkNum, mode);

        enabled = false;
    }
}
