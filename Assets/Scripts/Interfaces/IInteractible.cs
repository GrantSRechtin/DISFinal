using System.Collections.Generic;
using UnityEngine;

public interface IInteractible
{
    void StartInteract();
    void EndInteract();
    void SetFrame(Color color, bool visible);
}