using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters
    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        _rigidbody.linearVelocity = new Vector2(horizontal * _speed, _rigidbody.linearVelocity.y);

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
        {
            _isGrounded = false;
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jump);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        if (horizontal < 0)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (horizontal > 0)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }

        if (horizontal != 0)
        {
            _animator.SetBool("walking", true);
        }
        else
        {
            _animator.SetBool("walking", false);
        }

        if (_isGrounded)
        {
            _animator.SetBool("jumping", false);
        }
        else
        {
            _animator.SetBool("jumping", true);
        }
    }

    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("kick");

        // Either activate left or right kick based on character facing
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // only count it if we landed on top of the ground (not the side)
        if (collision.gameObject.tag.Equals("Ground") && collision.GetContact(0).normal.y > 0.5f)
        {
            _isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // walking off a ledge means we're falling, so no jumping
        if (collision.gameObject.tag.Equals("Ground"))
        {
            _isGrounded = false;
        }
    }
}
