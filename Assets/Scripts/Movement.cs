using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction thrustdown;
    [SerializeField] InputAction rotation;

    Rigidbody rb; // made a rigidbody variable for adding physics to the rocket

    AudioSource audioSource; // made a variable of audio source

    [SerializeField] float thrustStrength = 10f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] float descendStrength = 10f;
    [SerializeField] AudioClip mainEngineSFX;

    [SerializeField] float maxFuel = 100f;
    [SerializeField] float currentFuel;
    [SerializeField] float fuelConsumptionRate = 20f; // fuel per second
    [SerializeField] float fuelRefillRate = 15f;      // fuel per second
    [SerializeField] Slider fuelBar;

    bool isThrusting;
    bool isDescending;
    float rotationInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>(); // this statements gives component to audio source 
        currentFuel = maxFuel;


        currentFuel = maxFuel;
        if (fuelBar != null)
        {
            fuelBar.maxValue = maxFuel;
            fuelBar.value = currentFuel;
        }

        // Set engine sound to loop for efficiency
        audioSource.loop = true;
        audioSource.clip = mainEngineSFX;
    }

    void OnEnable()
    {
        thrust.Enable();
        thrustdown.Enable();
        rotation.Enable();
    }

    void OnDisable()
    {
        thrust.Disable();
        thrustdown.Disable();
        rotation.Disable();
    }

    void Update()  // when we do anything with the physics it is considered as good practice to write it under update   

    {
        // Read inputs once per frame
        isThrusting = thrust.IsPressed();
        isDescending = thrustdown.IsPressed();
        rotationInput = rotation.ReadValue<float>();
    }

    void FixedUpdate()
    {
        HandleThrust();
        HandleDescend();
        HandleRotation();
        HandleFuel(isThrusting);
    }

    void HandleThrust() // made a diffrent method for thrust so the code looks clean
    {
        if (isThrusting && currentFuel > 0)
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

            if (!audioSource.isPlaying) // now audio only plays when spacebar is pressed

                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    void HandleDescend()
    {
        if (isDescending)
        {
            rb.AddRelativeForce(-Vector3.up * descendStrength * Time.fixedDeltaTime);
        }
    }

    void HandleRotation() // using relative force so it manages both local and global
    {
        if (Mathf.Abs(rotationInput) > 0.1f)
        {
            rb.freezeRotation = true;
            transform.Rotate(Vector3.forward * -rotationInput * rotationStrength * Time.fixedDeltaTime, Space.Self);
            rb.freezeRotation = false;
        }
    }

    void HandleFuel(bool isThrusting)
    {
        if (isThrusting && currentFuel > 0)
        {
            currentFuel -= fuelConsumptionRate * Time.fixedDeltaTime;
        }
        else
        {
            currentFuel += fuelRefillRate * Time.fixedDeltaTime;
        }

        currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);

        if (fuelBar != null)
            fuelBar.value = currentFuel;
    }
}
