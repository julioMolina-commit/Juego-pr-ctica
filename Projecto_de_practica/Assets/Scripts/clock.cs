using UnityEngine;

public class clock_timer : MonoBehaviour
{
    public bool is_stop = false;
    public float max_countdown = 4f;
    public float countdown = 4f;
    public bool has_ticked {
        get;
        private set;
    }
    public event System.Action on_beat;

    void Update()
    {
        if (is_stop)
        {                
            if (countdown > 0f)
                countdown -= Time.deltaTime;
            else
            {
                countdown = max_countdown;
                has_ticked = true;
                on_beat?.Invoke();
            }
        }
    }
}