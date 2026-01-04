using TMPro;
using UnityEngine;

public class FillWithTeaScript : MonoBehaviour
{
    [Header("Tea Fill")]
    public Transform tea;
    public float fillSpeed = 0.5f;
    public float targetScaleXZ = 1.9f;
    public float targetYPosition = 0.009f;

    private float startScaleXZ;
    private float startYPosition;
    private float fill = 0f;

    [Header("Vapor")]
    private ParticleSystem vapor;

    [Header("Triggers")]
    private bool teaBoxNearby = false;
    private bool sugarBowlNearby = false;
    private bool cookiePlateNearby = false;

    [Header("State")]
    private bool sugarHidden = false;
    private bool cookieHidden = false;

    [Header("Objects")]
    private GameObject sugarCube1;
    private GameObject sugarCube2;
    private GameObject cookie;

    [Header("UI")]
    public GameObject teaMessage;

    private TeaBoxScript teaBoxScript;

    void Start()
    {
        vapor = transform.Find("Vapor").GetComponent<ParticleSystem>();

        startScaleXZ = tea.localScale.x;
        startYPosition = tea.localPosition.y;

        if (teaMessage != null)
            teaMessage.SetActive(false);

        Debug.Log("[FillWithTea] Started");
    }

    void Update()
    {
        HandleTeaFill();
        HandleVapor();
        HandleSugar();
        HandleCookie();
    }

    void HandleTeaFill()
    {
        float targetFill = (teaBoxNearby && teaBoxScript != null && teaBoxScript.isBoxOpen) ? 1f : 0f;
        fill = Mathf.MoveTowards(fill, targetFill, fillSpeed * Time.deltaTime);

        float currentScale = Mathf.Lerp(startScaleXZ, targetScaleXZ, fill);
        tea.localScale = new Vector3(currentScale, tea.localScale.y, currentScale);

        float currentY = Mathf.Lerp(startYPosition, targetYPosition, fill);
        tea.localPosition = new Vector3(tea.localPosition.x, currentY, tea.localPosition.z);
    }


    void HandleVapor()
    {
        if (sugarHidden)
        {
            if (vapor.isPlaying)
                vapor.Stop();
            return;
        }

        if (fill > 0f && !vapor.isPlaying)
            vapor.Play();

        if (fill <= 0f && vapor.isPlaying)
            vapor.Stop();
    }


    void HandleSugar()
    {
        if (!sugarBowlNearby)
            return;

        if (fill < 0.99f)
            return;

        if (sugarHidden)
            return;

        Debug.Log("[Sugar] Added");

        Transform t1 = sugarBowlNearbyObj.transform.Find("Remove");
        Transform t2 = sugarBowlNearbyObj.transform.Find("Remove2");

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


    void HandleCookie()
    {
        if (!cookiePlateNearby)
            return;

        if (!sugarHidden)
            return;

        if (cookieHidden)
            return;

        Debug.Log("[Cookie] Served");

        if (teaMessage != null)
            teaMessage.SetActive(true);

        Transform t = cookiePlateNearbyObj.transform.Find("Remove");
        if (t != null)
        {
            cookie = t.gameObject;
            cookie.SetActive(false);
        }

        cookieHidden = true;
    }

    private GameObject sugarBowlNearbyObj;
    private GameObject cookiePlateNearbyObj;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TeaBox"))
        {
            teaBoxNearby = true;
            teaBoxScript = other.GetComponent<TeaBoxScript>();
        }

        if (other.CompareTag("SugarBowl"))
        {
            sugarBowlNearby = true;
            sugarBowlNearbyObj = other.gameObject;
        }

        if (other.CompareTag("CookiePlate"))
        {
            cookiePlateNearby = true;
            cookiePlateNearbyObj = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("TeaBox"))
        {
            teaBoxNearby = false;
            teaBoxScript = null;
        }

        if (other.CompareTag("SugarBowl"))
        {
            sugarBowlNearby = false;
            sugarBowlNearbyObj = null;

            if (sugarHidden)
            {
                if (sugarCube1 != null) sugarCube1.SetActive(true);
                if (sugarCube2 != null) sugarCube2.SetActive(true);
                sugarHidden = false;
            }
        }

        if (other.CompareTag("CookiePlate"))
        {
            cookiePlateNearby = false;
            cookiePlateNearbyObj = null;

            if (teaMessage != null)
                teaMessage.SetActive(false);

            if (cookieHidden)
            {
                if (cookie != null) cookie.SetActive(true);
                cookieHidden = false;
            }
        }
    }
}
