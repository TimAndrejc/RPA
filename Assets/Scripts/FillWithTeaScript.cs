using TMPro;
using UnityEngine;

public class FillWithTeaScript : MonoBehaviour
{
    public Transform tea;
    public float fillSpeed = 0.5f;

    public float targetScaleXZ = 1.9f;
    public float targetYPosition = 0.009f;

    private float startScaleXZ;
    private float startYPosition;

    private float fill = 0f;

    private ParticleSystem vapor;

    private bool canFill = false;
    private TeaBoxScript teaBoxScript;

    private bool sugarNearby = false;
    private GameObject sugarCube1;
    private GameObject sugarCube2;
    private GameObject cookie;

    private bool sugarHidden = false;
    private bool cookieHidden = false;

    public GameObject teaMessage;

    void Start()
    {
        vapor = transform.Find("Vapor").GetComponent<ParticleSystem>();

        startScaleXZ = tea.localScale.x;
        startYPosition = tea.localPosition.y;

        if (teaMessage != null)
            teaMessage.gameObject.SetActive(false);

        Debug.Log("[FillWithTea] Script started");
    }


    void Update()
    {
        float targetFill = canFill ? 1f : 0f;
        fill = Mathf.MoveTowards(fill, targetFill, fillSpeed * Time.deltaTime);

        if (sugarNearby)
        {
            if (vapor.isPlaying)
                vapor.Stop();
        }
        else
        {
            if (fill > 0f && !vapor.isPlaying)
                vapor.Play();

            if (fill <= 0f && vapor.isPlaying)
                vapor.Stop();
        }

    
        float currentScale = Mathf.Lerp(startScaleXZ, targetScaleXZ, fill);
        tea.localScale = new Vector3(currentScale, tea.localScale.y, currentScale);

        
        float currentY = Mathf.Lerp(startYPosition, targetYPosition, fill);
        tea.localPosition = new Vector3(tea.localPosition.x, currentY, tea.localPosition.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Trigger ENTER] Hit object: {other.name}, Tag: {other.tag}");

        if (other.CompareTag("TeaBox"))
        {
            teaBoxScript = other.GetComponent<TeaBoxScript>();
        }

     
        if (other.CompareTag("SugarBowl"))
        {
            Debug.Log("[SugarBowl] Enter");

            if (fill < 0.99f)
            {
                Debug.Log("[SugarBowl] ❌ Tea not full — sugar blocked");
                return;
            }

            sugarNearby = true;

            Transform t1 = other.transform.Find("Remove");
            Transform t2 = other.transform.Find("Remove2");

            if (t1 != null)
            {
                sugarCube1 = t1.gameObject;
                sugarCube1.SetActive(false);
            }

            if (t2 != null)
            {
                sugarCube2 = t2.gameObject;
                sugarCube2.SetActive(false);
            }

            sugarHidden = true;
        }

   
        if (other.CompareTag("CookiePlate"))
        {
            Debug.Log("[CookiePlate] Enter");

            if (!sugarHidden)
            {
                Debug.Log("[CookiePlate] ❌ Sugar not added yet — cookie blocked");
                return;
            }

            if (teaMessage != null)
                teaMessage.gameObject.SetActive(true);

            Transform t = other.transform.Find("Remove");

            if (t != null)
            {
                cookie = t.gameObject;
                cookie.SetActive(false);
                cookieHidden = true;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("TeaBox") && teaBoxScript != null)
        {
            canFill = teaBoxScript.isBoxOpen;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("TeaBox"))
        {
            canFill = false;
            teaBoxScript = null;
        }

        if (other.CompareTag("SugarBowl"))
        {
            sugarNearby = false;

            if (sugarHidden)
            {
                if (sugarCube1 != null) sugarCube1.SetActive(true);
                if (sugarCube2 != null) sugarCube2.SetActive(true);
                sugarHidden = false;
            }
        }

        if (other.CompareTag("CookiePlate"))
        {
            if (teaMessage != null)
                teaMessage.gameObject.SetActive(false);

            if (cookieHidden)
            {
                if (cookie != null) cookie.SetActive(true);
                cookieHidden = false;
            }
        }
    }
}
