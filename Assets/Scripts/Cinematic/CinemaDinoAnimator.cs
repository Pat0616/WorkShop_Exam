using UnityEngine;

public static class CinemaDinoAnimator
{
    // Cached hashes for performance (avoids string lookups every frame)
    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    private static readonly int IsRunning = Animator.StringToHash("isRunning");
    private static readonly int Attack = Animator.StringToHash("Attack");

    /// Idle / Stay Put: 1, 0, 0
    public static void SetIdle(Animator a)
    {
        if (a == null) return;
        a.SetBool(IsIdle, true);
        a.SetBool(IsMoving, false);
        a.SetBool(IsRunning, false);
    }

    /// Walking: 0, 1, 0
    public static void SetWalking(Animator a)
    {
        if (a == null) return;
        a.SetBool(IsIdle, false);
        a.SetBool(IsMoving, true);
        a.SetBool(IsRunning, false);
    }

    /// Running: 0, 1, 1
    public static void SetRunning(Animator a)
    {
        if (a == null) return;
        a.SetBool(IsIdle, false);
        a.SetBool(IsMoving, true);
        a.SetBool(IsRunning, true);
    }



    /// Fire the Attack trigger (works on top of any movement state)
    public static void TriggerAttack(Animator a)
    {
        if (a == null) return;
        a.SetTrigger(Attack);
    }
}