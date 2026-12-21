using UnityEngine;

public class LevitateObj : MonoBehaviour
{
    [Header("Levitate")]
    public bool levitate;
    public float amplitude = 0.1f;
    public float speed = 5f;
    private Vector3 startLocalPos;
    float timer;

    [Header("Rotate")]
    public bool rotate;

    [Header("Disappear")]
    public float disappear;

    void Start()
    {
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        OnLevitateObj();
    }

    void OnLevitateObj()
    {
        if (!levitate) return;
        if (amplitude <= 0f || speed <= 0f) return;

        timer += Time.deltaTime;

        float offsetY = Mathf.Sin(timer * speed) * amplitude;
        transform.localPosition = startLocalPos + new Vector3(0f, offsetY, 0f);
    }
}
