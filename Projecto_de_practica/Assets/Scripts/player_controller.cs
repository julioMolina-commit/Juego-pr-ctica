using UnityEngine;
using System.Collections;

public class player_controller : MonoBehaviour
{
    public clock_timer clock;
    [SerializeField] private Vector3[] positions = new Vector3[5];
    [SerializeField] private float lerp_duration;
    [Header("points")]
    public int point_target = 10;
    public int points = 0;
    [Header("mesh")]
    [SerializeField] private Mesh[] note_meshes = new Mesh[5];
    [SerializeField] private GameObject player_body;
    private MeshFilter player_mesh;
    private int mesh_index = 0;
    private int current_index = 3;
    private bool is_moving = false;
    

    void Start()
    {
        player_mesh = player_body.GetComponent<MeshFilter>();
    }
    void Update()
    {
        if (is_moving) return;
        if (Input.GetKeyDown(KeyCode.RightArrow) && current_index < positions.Length - 1)
        {
            StartCoroutine(lerp_to_position(current_index + 1));
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) && current_index > 0)
        {
            StartCoroutine(lerp_to_position(current_index - 1));
        }
    }
    IEnumerator lerp_to_position(int targetIndex)
    {
        is_moving = true;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = positions[targetIndex];
        float time = 0f;

        while (time < lerp_duration)
        {
            transform.position = Vector3.Lerp(startPosition, targetPosition, time / lerp_duration);
            time += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
        current_index = targetIndex;
        is_moving = false;
    }
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"Tocar");
        if (collision.transform.TryGetComponent(out note_controller note))
        {
            Debug.Log($"Toco notita");
            if (note.note_value == mesh_index)
            {
                points += 1;
                Debug.Log($"Puntos {points}");
                if (points == point_target)
                {
                    points = 0;
                    mesh_index += 1;
                    if (mesh_index == 5)
                    {
                        mesh_index = 0;
                    }
                    player_mesh.GetComponent<MeshFilter>().mesh = note_meshes[mesh_index];
                }
            }
            else
            {
                // Player death
                clock.is_stop = true;
                is_moving = true;

                // Pantalla de muerte
                
            }
            Destroy(collision.gameObject);
        }
    }
}
