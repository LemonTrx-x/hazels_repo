using System.Collections;
using UnityEngine;

public class ControlObj : MonoBehaviour
{
    [Header("Levitate")]
    public bool levitate;
    public float amplitude = 0.1f;
    public float speed = 5f;
    private Vector3 startLocalPos;
    float timer;

    [Header("Rotate")]
    public bool rotate;
    public float speedX;
    public float speedY;
    public float speedZ;

    [Header("Disappear")]
    public bool disappear;
    public float time;

    void Start()
    {
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        OnLevitateObj();
        OnRotateObject();
        OnDisappearObj();
    }

    void OnLevitateObj()
    {
        if (!levitate) return;
        if (amplitude <= 0f || speed <= 0f) return;

        timer += Time.deltaTime;

        float offsetY = Mathf.Sin(timer * speed) * amplitude;
        transform.localPosition = startLocalPos + new Vector3(0f, offsetY, 0f);
    }

    void OnRotateObject()
    {
        if (!rotate) return;

        transform.Rotate(Vector3.right * speedX * Time.deltaTime);
        transform.Rotate(Vector3.up * speedY * Time.deltaTime);
        transform.Rotate(Vector3.forward * speedZ * Time.deltaTime);
    }

    void OnDisappearObj()
    {
        if (!disappear) return;

        StartCoroutine(DisappearObj());
    }

    IEnumerator DisappearObj()
    {
        yield return new WaitForSeconds(time);

        gameObject.SetActive(false);
    }
}
