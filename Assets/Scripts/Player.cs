using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform _center;
    [SerializeField] private float _rotateSpeed = 50f; // tốc độ ban đầu
    [SerializeField] private float _radius = 3f;
    [SerializeField] private float _speedIncrement = 10f; // số lượng tăng mỗi lần
    [SerializeField] private float _incrementInterval = 5f; // 5 giây tăng 1 lần
    [SerializeField] private GameObject deathEffectPrefab;

    private float _angle = 0f;
    private float _timer = 0f;

    private void Update()
    {
        // Nhấn chuột đổi chiều
        if (Input.GetMouseButtonDown(0))
        {
            _rotateSpeed *= -1f;
            AudioManager.Instance.PlaySound(AudioManager.Instance.move);
        }

        // tính thời gian để tăng tốc
        _timer += Time.deltaTime;
        if (_timer >= _incrementInterval)
        {
            _timer = 0f;

            // tăng tốc nhưng giữ chiều hiện tại
            if (_rotateSpeed > 0)
                _rotateSpeed += _speedIncrement;
            else
                _rotateSpeed -= _speedIncrement;
        }
    }

    private void FixedUpdate()
    {
        // tính góc mới
        _angle += _rotateSpeed * Time.fixedDeltaTime;
        _angle %= 360f;

        // tính vị trí theo vòng tròn
        float rad = _angle * Mathf.Deg2Rad;
        Vector3 newPos = _center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * _radius;
        transform.position = newPos;

        // hướng player theo quỹ đạo
        Vector3 dir = (newPos - _center.position).normalized;
        float rotZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotZ - 90f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // Xử lý khi va chạm với chướng ngại vật
            Debug.Log("Game Over!");
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }
            GameManager.Instance.GameOver();
            AudioManager.Instance.PlaySound(AudioManager.Instance.die);
            Destroy(gameObject);
        }
    }
}
