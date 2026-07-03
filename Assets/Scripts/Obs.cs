using UnityEngine;

public class Obs : MonoBehaviour
{
    [SerializeField] private float _initialRotateSpeed = 50f;
    [SerializeField] private float _speedIncrement = 10f;
    [SerializeField] private float _incrementInterval = 5f;
    [SerializeField] private float _minRotateTime = 1f;
    [SerializeField] private float _maxRotateTime = 3f;
    [SerializeField] private float _initialDirectionChance = 0.2f;
    [SerializeField] private float _maxDirectionChance = 0.8f;
    [SerializeField] private float _directionChanceIncrement = 0.1f;

    private float currentRotateSpeed;
    private float rotateTime;
    private float currentRotateTime = 0f;
    private float timer = 0f;
    private float currentDirectionChance;

    public float CurrentRotateSpeed => currentRotateSpeed;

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

        if (currentRotateTime >= rotateTime)
        {
            currentRotateTime = 0f;
            SetNewRotationTime();
            RandomizeDirection();
        }

        if (timer >= _incrementInterval)
        {
            timer = 0f;
            if (currentRotateSpeed > 0)
                currentRotateSpeed += _speedIncrement;
            else
                currentRotateSpeed -= _speedIncrement;

            currentDirectionChance = Mathf.Min(currentDirectionChance + _directionChanceIncrement, _maxDirectionChance);
        }
    }

    private void FixedUpdate()
    {
        // Xoay quanh CHA (pivot) chứ không xoay chính mình
        // -> tự nhiên tạo ra chuyển động vòng tròn quanh tâm cố định
        transform.parent.Rotate(0, 0, currentRotateSpeed * Time.fixedDeltaTime);
    }

    private void SetNewRotationTime()
    {
        rotateTime = Random.Range(_minRotateTime, _maxRotateTime);
    }

    private void RandomizeDirection()
    {
        if (Random.value < currentDirectionChance)
            currentRotateSpeed *= -1f;
    }
}