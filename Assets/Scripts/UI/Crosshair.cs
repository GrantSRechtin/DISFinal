using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [SerializeField] Sprite arrowIn;
    [SerializeField] Sprite arrowOut;
    [SerializeField] Sprite line;
    [SerializeField] Color unselectedColor = Color.gray;

    Image top;
    Image bottom;
    Image left;
    Image leftBack;
    Image right;
    Image rightBack;
    GravityController gc;

    void Awake()
    {
        top = FindImage("Top");
        bottom = FindImage("Bottom");
        left = FindImage("Left");
        leftBack = FindImage("LeftBack");
        right = FindImage("Right");
        rightBack = FindImage("RightBack");

        if (top == null || bottom == null || left == null || leftBack == null || right == null || rightBack == null)
        {
            enabled = false;
            return;
        }

        if (arrowIn == null || arrowOut == null || line == null)
        {
            Debug.LogError("Crosshair requires Pull, Push, and neutral sprites.", this);
            enabled = false;
        }
    }

    void OnEnable()
    {
        gc = GravityController.Instance;
        gc.GravLinksChanged += UpdateAction;
        UpdateAction();
    }

    void OnDisable()
    {
        if (gc != null)
        {
            gc.GravLinksChanged -= UpdateAction;
            gc = null;
        }
    }

    Image FindImage(string imageName)
    {
        foreach (Image image in GetComponentsInChildren<Image>(true))
        {
            if (image.name == imageName) return image;
        }
        return null;
    }

    internal void UpdateAction()
    {
        Sprite sprite;

        GravLink currentLink = gc.gravLinks[gc.currentLinkNum];

        if (gc.isUsingPlayerLinkNum && !currentLink.linkControllable)
        {
            InactiveCrosshair();
            return;
        }

        switch (currentLink.mode)
        {
            case GravityMode.Pull:
                sprite = arrowIn;
                break;
            case GravityMode.Push:
                sprite = arrowOut;
                break;
            default:
                sprite = line;
                break;
        }

        left.sprite = sprite;
        leftBack.sprite = sprite;
        right.sprite = sprite;
        rightBack.sprite = sprite;

        int gravitizableCount = currentLink.gravitizables != null ? currentLink.gravitizables.Count: 0;

        Color firstColor = gravitizableCount >= 1 ? currentLink.style.color : unselectedColor;
        Color secondColor = gravitizableCount >= 2 ? currentLink.style.color : unselectedColor;

        top.color = left.color = firstColor;
        bottom.color = right.color = secondColor;
    }

    void InactiveCrosshair()
    {
        left.sprite      = line;
        leftBack.sprite  = line;
        right.sprite     = line;
        rightBack.sprite = line;

        top.color    = unselectedColor;
        left.color   = unselectedColor;
        bottom.color = unselectedColor;
        right.color  = unselectedColor;
    }
}
