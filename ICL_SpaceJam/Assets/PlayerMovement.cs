using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    private Vector3 inputKey;
    
    public float speed = 5f; 
    private float turnSmoothVelocity;

    private bool canMove = true;

    void OnEnable()
    {
        InteractMission.OnPlayerFreezeStateChanged += HandlePlayerFreeze;
    }

    void OnDisable()
    {
        InteractMission.OnPlayerFreezeStateChanged -= HandlePlayerFreeze;
    }
    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
            
        // Opsional: Memastikan interpolation menyala lewat script
        rb.interpolation = RigidbodyInterpolation.Interpolate; 
    }

    void Update()
    {
        if (!canMove)
        {
            inputKey = Vector3.zero;
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        inputKey = new Vector3(horizontal, 0f, vertical).normalized;
    }

   
 

    void FixedUpdate()
    {
        if (!canMove) return;

        if (inputKey.magnitude >= 0.1f)
        {
           
            Vector3 move = inputKey; 

            rb.MovePosition(rb.position + move * speed * Time.fixedDeltaTime);

            float targetAngle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            
            // Tambahkan Mathf.Infinity dan Time.fixedDeltaTime di parameter belakang
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, 0.1f, Mathf.Infinity, Time.fixedDeltaTime);
            
            rb.MoveRotation(Quaternion.Euler(0, smoothAngle, 0));
        }
    }


    void HandlePlayerFreeze(bool shouldFreeze)
    {
    canMove = !shouldFreeze;

        // 4. Hentikan sisa momentum secara paksa agar karakter tidak meluncur (sliding)
        if (shouldFreeze)
        {
            inputKey = Vector3.zero;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}