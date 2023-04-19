using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface Interactif
{
    void BeginInteract();
    void Interact();
    void EndInteract();
    bool IsInteractionAllowed();
}
