// using UnityEngine;
// using UnityEngine.SceneManagement;
// public class PressurePlateOneTimeLvl4 : MonoBehaviour
// {
//     private void OnTriggerEnter(Collider other)
//     {
//         NotificationManager.Instance.ShowNotification("Thank you for Playing !");
//         SceneManager.LoadScene("Menu");
//     }

// }
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PressurePlateOneTimeLvl4 : MonoBehaviour
{
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        hasTriggered = true;

        StartCoroutine(ShowNotificationAndExit());
    }

    private IEnumerator ShowNotificationAndExit()
    {
        NotificationManager.Instance.ShowNotification("Thank you for Playing !");
        
        yield return new WaitForSeconds(3);

        SceneManager.LoadScene("Menu");
    }
}
