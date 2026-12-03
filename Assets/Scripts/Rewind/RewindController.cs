using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class RewindController : MonoBehaviour
{
    // ---------- Singleton setup ----------
    private static RewindController _instance;

    public static RewindController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<RewindController>();

                if (_instance == null)
                {
                    var go = new GameObject("RewindController");
                    _instance = go.AddComponent<RewindController>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    private void OnEnable()
    {
        input = PlayerInputHandler.Instance;
        if (input == null)
        {
            Debug.LogError("RewindController requires an active PlayerInputHandler.", this);
            return;
        }

        input.RewindPressed  += OnRewindPressed;
        input.RewindReleased += OnRewindReleased;
    }

    private void OnDisable()
    {
        if (input == null)
            return;

        input.RewindPressed  -= OnRewindPressed;
        input.RewindReleased -= OnRewindReleased;
        input = null;
    }

    [SerializeField] private GameObject rewindArrow;
    [SerializeField] private bool active = true;
    private PlayerInputHandler input;

    private bool timeStopped = false;
    private float rewindSpeedIncreaseTime = 1;
    private int currentRewindedTicks = 1;

    // Public
    public event Action TimeStarted;
    public event Action TimeStopped;
    public event Action<int> RewindTimestep;
    public event Action StoreTimestep;

    void OnRewindPressed()
    {
        currentRewindedTicks = 1;

        if (rewindArrow != null) rewindArrow.SetActive(true);
        timeStopped = true;
        TimeStopped?.Invoke();
    }
    
    void OnRewindReleased()
    {
        if (rewindArrow != null) rewindArrow.SetActive(false);
        timeStopped = false;
        TimeStarted?.Invoke();
    }

    void Start()
    {
        if (rewindArrow != null) rewindArrow.SetActive(false);

        if (active)
        {
            StartCoroutine(StoreTimestepLoop());
            StartCoroutine(RewindTimestepLoop());
            StartCoroutine(RewindSpeedIncreaser());
        }
    }

    IEnumerator StoreTimestepLoop()
    {
        yield return new WaitForEndOfFrame();

        if (!timeStopped)
        {
            StoreTimestep?.Invoke();
        }

        StartCoroutine(StoreTimestepLoop());
    }

    IEnumerator RewindTimestepLoop()
    {        
        yield return new WaitForEndOfFrame();

        if (timeStopped)
        {
            RewindTimestep?.Invoke(currentRewindedTicks);
        }

        StartCoroutine(RewindTimestepLoop());
    }

    IEnumerator RewindSpeedIncreaser()
    {        
        yield return new WaitForSeconds(rewindSpeedIncreaseTime);

        currentRewindedTicks++;

        StartCoroutine(RewindSpeedIncreaser());
    }
}