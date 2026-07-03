using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform _center;
    [SerializeField] private float _rotateSpeed = 50f;
    [SerializeField] private float _radius = 3f;
    [SerializeField] private float _speedIncrement = 10f;
    [SerializeField] private float _incrementInterval = 5f;
    [SerializeField] private GameObject deathEffectPrefab;

    private float _angle = 0f;
    private float _timer = 0f;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _rotateSpeed *= -1f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(AudioManager.Instance.move);

            FlipDirection(); // lật ngược lại so với hướng hiện tại mỗi lần click
        }

        _timer += Time.deltaTime;
        if (_timer >= _incrementInterval)
        {
            _timer = 0f;
            if (_rotateSpeed > 0)
                _rotateSpeed += _speedIncrement;
            else
                _rotateSpeed -= _speedIncrement;
        }
    }

    private void FlipDirection()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    private void FixedUpdate()
    {
        _angle += _rotateSpeed * Time.fixedDeltaTime;
        _angle %= 360f;

        float rad = _angle * Mathf.Deg2Rad;
        Vector3 newPos = _center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * _radius;
        transform.position = newPos;

        Vector3 dir = (newPos - _center.position).normalized;
        float rotZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotZ - 90f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over!");
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }

            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(AudioManager.Instance.die);

            Destroy(gameObject);
        }
    }
}