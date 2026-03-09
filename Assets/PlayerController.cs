using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueamount = 1f;
    Rigidbody2D rbd;
    void Start()
    {
       rbd= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rbd.AddTorque(torqueamount);
        }
       else if (Input.GetKey(KeyCode.LeftShift))
        {
            rbd.AddTorque(-torqueamount);
        }
    }
}
