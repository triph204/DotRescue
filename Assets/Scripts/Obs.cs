using UnityEngine;

public class Obs : MonoBehaviour
{
    [SerializeField] private float _initialRotateSpeed = 50f;    // tốc độ ban đầu
    [SerializeField] private float _speedIncrement = 10f;        // tăng mỗi lần
    [SerializeField] private float _incrementInterval = 5f;      // 5 giây tăng 1 lần
    [SerializeField] private float _minRotateTime = 1f;
    [SerializeField] private float _maxRotateTime = 3f;
    [SerializeField] private float _initialDirectionChance = 0.2f; // 20% cơ hội đổi hướng ban đầu
    [SerializeField] private float _maxDirectionChance = 0.8f;     // tối đa 80%
    [SerializeField] private float _directionChanceIncrement = 0.1f; // tăng 10% mỗi lần

    private float currentRotateSpeed;
    private float rotateTime;
    private float currentRotateTime = 0f;
    private float timer = 0f;
    private float currentDirectionChance;

    private void Awake()
    {
        currentRotateSpeed = _initialRotateSpeed;
        currentDirectionChance = _initialDirectionChance;
        SetNewRotationTime();
        RandomizeDirection();
    }

    private void Update()
    {
        currentRotateTime += Time.deltaTime;
        timer += Time.deltaTime;

        // đổi thời gian ngẫu nhiên
        if (currentRotateTime >= rotateTime)
        {
            currentRotateTime = 0f;
            SetNewRotationTime();
            RandomizeDirection(); // có % chance đổi chiều
        }

        // tăng tốc mỗi _incrementInterval giây
        if (timer >= _incrementInterval)
        {
            timer = 0f;
            if (currentRotateSpeed > 0)
                currentRotateSpeed += _speedIncrement;
            else
                currentRotateSpeed -= _speedIncrement;

            // tăng khả năng đổi chiều (không vượt quá max)
            currentDirectionChance = Mathf.Min(currentDirectionChance + _directionChanceIncrement, _maxDirectionChance);
        }
    }

    private void FixedUpdate()
    {
        transform.Rotate(0, 0, currentRotateSpeed * Time.fixedDeltaTime);
    }

    private void SetNewRotationTime()
    {
        rotateTime = Random.Range(_minRotateTime, _maxRotateTime);
    }

    private void RandomizeDirection()
    {
        // random đảo chiều theo % chance hiện tại
        if (Random.value < currentDirectionChance)
            currentRotateSpeed *= -1f;
    }
}
