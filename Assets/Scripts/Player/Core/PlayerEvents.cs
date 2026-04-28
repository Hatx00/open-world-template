using System;

namespace Game.Player.Core { }
public static class PlayerEvents
{
    public static Action OnJump;
    public static Action<GroundType> OnHitGround;
}