using UnityEngine;
using System.Collections;

public class note_controller : MonoBehaviour
{
    [SerializeField] private float end_distance = 30f;
    public int note_value = 0;
    private float lerp_duration = 2.5f;
    private bool is_moving = false;
    void Update()
    {
        if (!is_moving)
        {
            StartCoroutine(lerp_to_position());
        }
    }
    IEnumerator lerp_to_position()
    {
        is_moving = true;
        Vector3 start_position = transform.position;
        Vector3 end_position = transform.position - new Vector3(0f, 0f, end_distance);
        float time = 0f;
        while (time < lerp_duration)
        {
            transform.position = Vector3.Lerp(start_position, end_position, time / lerp_duration);
            time += Time.deltaTime;
            yield return null;
        }
        transform.position = end_position;
        yield return new WaitForSeconds(0.2f);
        Destroy(this);
    }
}
