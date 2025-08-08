using UnityEngine;

public class Enemy : MonoBehaviour
{
    private CharacterController enemy;
    private Transform player;
     private float verticalVelocity;   // เก็บ Y ใน world-space ตลอด
    [SerializeField] private float speed = 0.9f;
    [SerializeField] private float gravityValue = 9.81f;
    private Vector3 velocity;
    void Start()
    {
        enemy = GetComponent<CharacterController>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (enemy.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -1f;
            Vector3 dir = player.position - transform.position;
            // Debug.Log("before nor" + dir);
            transform.localRotation = Quaternion.LookRotation(dir);
            dir.Normalize();
            // Debug.Log("Atfter nor" + dir);
            dir.y = 0;
            velocity = dir * speed;

        }

 
        velocity.y = verticalVelocity - gravityValue * Time.deltaTime;
        enemy.Move(velocity * Time.deltaTime);
    }
}
