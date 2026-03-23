using UnityEngine;

public class RandomColorOnCollision : MonoBehaviour
{
    private Renderer _renderer;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Generate random color
        Color randomColor = new Color(
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Random.Range(0f, 1f)
        );

        _renderer.material.color = randomColor;
    }
}