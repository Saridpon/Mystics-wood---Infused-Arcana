using UnityEngine;

public class Movement : MonoBehaviour
{
     public Rigidbody rb;
    // Start is called before the first frame update
    float moveSpeedModifier = 1f;
    [SerializeField]float acceleration = 13f;
    [SerializeField]float deceleration = 16f;
    [SerializeField]float velPower = 0.96f;
    Vector2 directionForce;
    float horizontalMovement =0f;
    float verticalMovement = 0f;

    private PlayerStats stats;

    void Start()
    {
        stats = GetComponent<PlayerStats>();
        
    }
    void Update()
    {
        horizontalMovement = Input.GetAxis("Horizontal");
        verticalMovement = Input.GetAxis("Vertical");
        directionForce = new Vector2(horizontalMovement, Input.GetAxis("Vertical")).normalized;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (RoomTransition.InProgress) return;
        float targetSpeed = horizontalMovement * stats.Speed * moveSpeedModifier;
        // Input ทิศทางของการเคลื่อนที่และตั่งค่า speed สูงสุด
        float speedDiff = targetSpeed - rb.linearVelocity.x;
        //หาความแตกต่างระหว่าง speed สูงสุด และ สปีดล่าสุด
        float accelerationRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        //คำนวณว่าต้องใช้ค่าความเร่งหรือความเฉื่อยในการกำหนด movement
        float movement = Mathf.Pow(Mathf.Abs(speedDiff) * accelerationRate,velPower)* Mathf.Sign(speedDiff);
        //กำหนดว่า movement จะไปในทิศทางไหนและคำนวณการเร่งและชะลอของ movement
        rb.AddForce(movement * Vector3.right);
        targetSpeed = verticalMovement * stats.Speed * moveSpeedModifier;
        // Input ทิศทางของการเคลื่อนที่และตั่งค่า speed สูงสุด
        speedDiff = targetSpeed - rb.linearVelocity.z;
        //หาความแตกต่างระหว่าง speed สูงสุด และ สปีดล่าสุด
        accelerationRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        //คำนวณว่าต้องใช้ค่าความเร่งหรือความเฉื่อยในการกำหนด movement
        movement = Mathf.Pow(Mathf.Abs(speedDiff) * accelerationRate,velPower)* Mathf.Sign(speedDiff);
        //กำหนดว่า movement จะไปในทิศทางไหนและคำนวณการเร่งและชะลอของ movement
        rb.AddForce(movement * Vector3.forward);
    }
}
