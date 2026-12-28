using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIFRN : MonoBehaviour
{
    public float speed;

    private Rigidbody2D rig;
    private Vector2 _direction;

    public Vector2 direction
    {
        get {return _direction;}
        set {_direction = value; }
    }

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
    }


    private void Update()
    {
        _direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        OnRun();
    }

    private void FixedUpdate()
    {
        OnMove();
    }

    # region Movement

    void OnMove()
    {
        rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime);
    }

    void OnRun()
    {
        
    }

    #endregion

}
