using UnityEngine;
using Fusion;

public struct PlayerInputData : INetworkInput
{
    public float MoveX;
    public NetworkBool JumpPressed;
}
