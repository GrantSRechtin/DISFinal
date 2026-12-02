using System.Collections.Generic;
using UnityEngine;

public interface IInteractible
{
    void StartInteract();
    bool EndInteract();
    void SetFrame(Color color, bool visible);
}