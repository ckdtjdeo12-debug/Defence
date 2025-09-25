using UnityEngine;

public class ChairMove : MonoBehaviour
{
    private void Start()
    {
        transform.Translate(Vector3.forward * Time.deltaTime);
    }
    // Update is called once per frame
    private void Update()
    {
        //의자를 움직여라
       // Debug.Log("앞으로 이동하기");
        //transform.Translate(Vector3.forward * Time.deltaTime);
    }


}
