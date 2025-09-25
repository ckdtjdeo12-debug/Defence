using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 5;
    void Update()
    {
        //방향을 구한다
        Vector3 dir = Vector3.back;

        //2 이동하고 싶다. 공각 P = P0 +vt
        transform.position += dir * speed * Time.deltaTime;

    }
}
