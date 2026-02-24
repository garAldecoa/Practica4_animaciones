using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    float jumpForce;
    private Animator animator;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        /********/
        movement.x = Input.GetAxis("Horizontal"); // desplaza el personaje
        animator.SetFloat("Speed", Mathf.Abs(movement.x));
        // Aplicar movimiento en ambas direcciones
        rb.linearVelocity = new Vector2(moveX * speed, moveY * speed);
        // Ajustar la animación
        animator.SetFloat("Speed", Mathf.Abs(moveX) + Mathf.Abs(moveY));
        // Voltear sprite solo cuando se mueve horizontalmente
        if (moveX > 0)
            spriteRenderer.flipX = false; // Derecha
        else if (moveX < 0)
            spriteRenderer.flipX = true; // Izquierda
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movement.x * speed, rb.linearVelocity.y);
    }
}
