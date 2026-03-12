using System.Collections;
using UnityEngine;

public class CarMovingScript : MonoBehaviour
{
    [SerializeField] private float _speed = 9f;
    [SerializeField] private float _speedStep = 1f;
    [SerializeField] private float _interval = 5f;

    private float _timer;

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _interval)
        {
            _speed += _speedStep;
            _timer = 0f;
        }

        Move();
    }

    private void Move()
    {
        transform.Translate(Vector3.right * Time.deltaTime * _speed);
    }
}



public class Test : MonoBehaviour
{
    private TMPro.TextMeshProUGUI m_TextMeshPro;

    private int m_Count = 0;

    private IEnumerator Timer()
    {
        m_Count++;
        m_TextMeshPro.text = m_Count.ToString();
        yield return new WaitForSeconds(1);
    }

    private void Start()
    {
       StartCoroutine(Timer()); 
    }
}