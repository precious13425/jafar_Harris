using TMPro;
using UnityEngine;
/// <summary>
/// Damage popup: floats upward, waits a moment, then shrinks to zero and destroys itself.
/// Put this on your popup prefab (e.g. a world-space TextMeshPro object).
/// </summary>
public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float holdTime = 0.4f;     // time at full size before shrinking
    [SerializeField] private float shrinkDuration = 0.4f;
    [SerializeField] private float floatSpeed = 1.5f;   // units per second upward
    [SerializeField] private bool faceCamera = true;

    private Vector3 startScale;
    private float timer;
    [SerializeField] TMP_Text tMP_Text;

    private void Start()
    {
        startScale = transform.localScale;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // float up
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // face the camera so the text is readable
        if (faceCamera && Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }

        // after the hold time, lerp scale from full size to zero
        if (timer >= holdTime)
        {
            float t = (timer - holdTime) / shrinkDuration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }

     public virtual void Setup(string dd)
    {
        if (tMP_Text)
        {
            tMP_Text.text=$"{dd}";
        }
       
    }

    public static DamagePopup spawnPopup(Transform gm)
    {
       var spawnedprefab= gm.SpawnAt(Vector3.zero);
       DamagePopup retval=spawnedprefab.GetComponent<DamagePopup>();

       return retval;

    }


}