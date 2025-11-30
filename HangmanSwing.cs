using UnityEngine;

public class HangmanSwing : MonoBehaviour
{
    public float angle = 5f;   
    public float speed = 2f;   

    void Update()
    {
        float z = Mathf.Sin(Time.time * speed) * angle;
        transform.localRotation = Quaternion.Euler(0, 0, z);
    }
}