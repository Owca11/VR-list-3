using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    private Transform _player;
    private ScoreManager _scoreManager;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _player = player.transform;
        }

        _scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    void Update()
    {
        if (_player != null)
        {
            // Move towards player
            Vector3 direction = (_player.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            // Rotate to face player
            transform.LookAt(_player);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
        }
    }

    // Called by ScoreManager when coin is collected
    public void IncreaseSpeed()
    {
        speed += 0.5f;
    }
}