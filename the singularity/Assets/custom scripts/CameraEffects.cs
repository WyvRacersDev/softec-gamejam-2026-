using Unity.Cinemachine;
using StarterAssets;
using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [Header("Head Bob")]
    public float BobFrequency = 2f;
    public float BobAmplitude = 0.05f;

    [Header("Camera Tilt")]
    public float TiltAmount = 3f;
    public float TiltSmoothing = 8f;

    [Header("Landing Shake")]
    public float LandingShakeAmount = 0.3f;
    public float LandingShakeDecay = 5f;

    [Header("Sprint FOV")]
    public float NormalFOV = 60f;
    public float SprintFOV = 70f;
    public float FOVSmoothing = 6f;

    private CinemachineCamera _vcam;
    public StarterAssetsInputs _input;
    public FirstPersonController _fpc;
    public CharacterController _controller;

    private float _bobTimer;
    private float _currentTilt;
    private float _landingShake;
    private bool _wasGrounded;
    private Vector3 _initialPosition;
    private Transform _playerFollowCamera;

    void Start()
    {
        _vcam = FindAnyObjectByType<CinemachineCamera>();
        _playerFollowCamera = _vcam.transform;
        _initialPosition = transform.localPosition;
    }

    void Update()
    {
        HandleHeadBob();
        HandleTilt();
        HandleLandingShake();
        HandleSprintFOV();
        DetectLanding();
    }

    void HandleHeadBob()
    {
        bool isMoving = _input.move != Vector2.zero && _fpc.Grounded;

        if (isMoving)
        {
            float speed = _input.sprint ? 1.5f : 1f;
            _bobTimer += Time.deltaTime * BobFrequency * speed;

            float bobX = Mathf.Sin(_bobTimer) * BobAmplitude * 0.5f;
            float bobY = Mathf.Abs(Mathf.Sin(_bobTimer)) * BobAmplitude;

            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                _initialPosition + new Vector3(bobX, bobY, 0f),
                Time.deltaTime * 10f
            );
        }
        else
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                _initialPosition,
                Time.deltaTime * 6f
            );
        }
    }

    void HandleTilt()
    {
        float targetTilt = -_input.move.x * TiltAmount;
        _currentTilt = Mathf.Lerp(_currentTilt, targetTilt, Time.deltaTime * TiltSmoothing);

        Vector3 currentEuler = _playerFollowCamera.localRotation.eulerAngles;
        _playerFollowCamera.localRotation = Quaternion.Euler(currentEuler.x, currentEuler.y, _currentTilt);
    }

    void HandleLandingShake()
    {
        if (_landingShake > 0f)
        {
            float shakeOffset = Mathf.Sin(Time.time * 40f) * _landingShake;
            transform.localPosition += new Vector3(0f, shakeOffset * 0.01f, 0f);
            _landingShake = Mathf.Lerp(_landingShake, 0f, Time.deltaTime * LandingShakeDecay);
        }
    }

    void HandleSprintFOV()
    {
        if (_vcam == null) return;

        bool isSprinting = _input.sprint && _input.move != Vector2.zero;
        float targetFOV = isSprinting ? SprintFOV : NormalFOV;

        _vcam.Lens.FieldOfView = Mathf.Lerp(
            _vcam.Lens.FieldOfView,
            targetFOV,
            Time.deltaTime * FOVSmoothing
        );
    }

    void DetectLanding()
    {
        bool isGrounded = _fpc.Grounded;

        if (isGrounded && !_wasGrounded)
        {
            float fallSpeed = Mathf.Abs(_fpc.GetVerticalVelocity());
            _landingShake = Mathf.Clamp(fallSpeed * 0.05f, 0.1f, LandingShakeAmount);
        }

        _wasGrounded = isGrounded;
    }
}