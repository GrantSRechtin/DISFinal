using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GravityController : MonoBehaviour
{
    private static GravityController _instance;

    // 
    public static GravityController Instance // AI Assisted - Mostly Understood
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GravityController>();

                if (_instance == null)
                {
                    var go = new GameObject("GravityController");
                    _instance = go.AddComponent<GravityController>();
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

        InitialLinkSetup();
    }

    // -------------- Setup --------------
    [SerializeField] GameObject linePrefab;

    // -- Capabilities for current level --
    [SerializeField] bool[] startingSlot1Capabilities = new bool[2];
    [SerializeField] bool[] startingSlot2Capabilities = new bool[2];
    [SerializeField] bool[] startingSlot3Capabilities = new bool[2];

    SelectionStyle firstStyle;
    SelectionStyle secondStyle;
    SelectionStyle thirdStyle;
    Transform head;

    private void InitialLinkSetup()
    {
        firstStyle = new SelectionStyle(new Color(0f, 1f, 1f), Vector3.one * 1.01f);
        secondStyle = new SelectionStyle(new Color(1f, 0f, 1f), Vector3.one * 1.011f);
        thirdStyle = new SelectionStyle(new Color(1f, 1f, 0f), Vector3.one * 1.012f);

        head = GameObject.FindGameObjectWithTag("Head").GetComponent<Transform>();

        gravLinks[0] = new GravLink(firstStyle, Instantiate(linePrefab), 0, startingSlot1Capabilities);
        gravLinks[1] = new GravLink(secondStyle, Instantiate(linePrefab), 1, startingSlot2Capabilities);
        gravLinks[2] = new GravLink(thirdStyle, Instantiate(linePrefab), 2, startingSlot3Capabilities);
    }

    // ------------- Checks -------------

    void FixedUpdate()
    {
        for (int i = 0; i < 3; i++)
        {
            CheckLinkLength(i);
        }
    }

    // ---------- Stored stuff ---------
    public float maxLinkDistance = 20f;
    public bool isUsingPlayerLinkNum = true;
    public int currentPlayerLinkNum = 0;
    public int currentLinkNum = 0;
    public bool multiselect = false;
    public float gravitationalForce = 50f;
    public GravLink[] gravLinks = new GravLink[3];

    public event Action GravLinksChanged;

    public void SetLinkCapabilities(int linkNum, bool linkControllable, bool modeControllable)
    {
        GravLink link = gravLinks[linkNum];
        link.linkControllable = linkControllable;
        link.modeControllable = modeControllable;
        gravLinks[linkNum] = link;

        GravLinksChanged?.Invoke();
    }

    // ---- Link Starting ----

    public void PlayerStartCurrentMode(IGravitizable gravitizableB, Vector3 anchorPoint)
    {
        if (gravLinks[currentPlayerLinkNum].linkControllable) StartCurrentLink(gravitizableB, anchorPoint);
    }

    public void StartCurrentLink(IGravitizable gravitizableB, Vector3 anchorPoint) => StartLink(currentPlayerLinkNum, gravitizableB, anchorPoint);
    public void StartLink(int linkNum, IGravitizable gravitizableA, Vector3 anchorPoint)
    {
        ClearLink(linkNum);

        SelectionStyle style = gravLinks[linkNum].style;

        gravLinks[linkNum].gravitizables.Add(gravitizableA);

        gravitizableA.Select(style);
        gravitizableA.SetAnchor(anchorPoint, linkNum);

        SelectionLine lineScript = gravLinks[linkNum].line.GetComponent<SelectionLine>();
        lineScript.a = gravitizableA;
        lineScript.head = head;
        lineScript.GetComponent<LineRenderer>().enabled = true;

        GravLinksChanged?.Invoke();
    }

    // ---- Link Ending ----

    public void PlayerEndCurrentMode(IGravitizable gravitizableB, Vector3 anchorPoint)
    {
        if (gravLinks[currentPlayerLinkNum].linkControllable) EndCurrentLink(gravitizableB, anchorPoint);
    }

    public void EndCurrentLink(IGravitizable gravitizableB, Vector3 anchorPoint) => EndLink(currentPlayerLinkNum, gravitizableB, anchorPoint);
    public void EndLink(int linkNum, IGravitizable gravitizableB, Vector3 anchorPoint)
    {
        SelectionStyle style = gravLinks[linkNum].style;

        gravLinks[linkNum].gravitizables.Add(gravitizableB);
        
        gravitizableB.Select(style);
        gravitizableB.SetAnchor(anchorPoint, linkNum);
        gravitizableB.Connect(gravLinks[linkNum].gravitizables[0], linkNum);

        SelectionLine lineScript = gravLinks[linkNum].line.GetComponent<SelectionLine>();
        lineScript.b = gravitizableB;

        GravLinksChanged?.Invoke();
    }

    // ---- Link Mode Setting ----

    public void PlayerSetAllLinkModes(GravityMode newMode)
    {
        for (int i = 0; i < 3; i++)
        {
            if (gravLinks[i].modeControllable) SetLinkMode(i, newMode);
        }
    }

    public void PlayerSetCurrentLinkMode(GravityMode newMode)
    {
        if (gravLinks[currentPlayerLinkNum].modeControllable) SetCurrentLinkMode(newMode);
    }

    public void SetCurrentLinkMode(GravityMode newMode) => SetLinkMode(currentPlayerLinkNum, newMode);
    public void SetLinkMode(int linkNum, GravityMode newMode)
    {
        if (!gravLinks[linkNum].Active()) return;

        gravLinks[linkNum].mode = newMode;

        GravLinksChanged?.Invoke();
    }

    // ---- Link Clearing ----

    public void PlayerClearCurrentLink()
    {
        if (gravLinks[currentPlayerLinkNum].linkControllable) ClearCurrentLink();
    }

    public void ClearCurrentLink() => ClearLink(currentPlayerLinkNum);
    public void ClearLink(int linkNum)
    {
        foreach (IGravitizable gravitizable in gravLinks[linkNum].gravitizables)
        {
            gravitizable?.Disconnect(linkNum);
        }

        gravLinks[linkNum].gravitizables.Clear();
        gravLinks[linkNum].mode = GravityMode.None;
        SelectionLine lineScript = gravLinks[linkNum].line.GetComponent<SelectionLine>();
        lineScript.a = null;
        lineScript.b = null;
        lineScript.GetComponent<LineRenderer>().enabled = false;

        GravLinksChanged?.Invoke();
    }

    public GravLink ChangeCurrentLink(int newLinkNum)
    {
        multiselect = false;
        currentPlayerLinkNum = newLinkNum;
        currentLinkNum = newLinkNum;

        GravLinksChanged?.Invoke();
        return gravLinks[currentPlayerLinkNum];
    }

    public void EnableMultiselect()
    {
        multiselect = true;
        GravLinksChanged?.Invoke();
    }

    public void CheckLinkLength(int linkNum)
    {
        if (gravLinks[linkNum].Length() > maxLinkDistance)
        {
            ClearLink(linkNum);
        }
    }
}