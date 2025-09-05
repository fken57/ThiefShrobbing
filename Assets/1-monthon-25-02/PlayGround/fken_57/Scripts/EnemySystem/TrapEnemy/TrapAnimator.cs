using System.Collections;
using UnityEngine;

public class TrapAnimator : MonoBehaviour
{
    [SerializeField] Animator trapAnimator;
    [SerializeField] TrapManager trapManager;

    // アニメーションステート名をInspectorで指定できるようにする
    [SerializeField] string animationStateName = "Explosion";
    private int trapAnimationHash;

    void Start()
    {
        // レイヤー名はAnimatorControllerで確認してください
        trapAnimationHash = Animator.StringToHash(animationStateName);
    }

    public void MakingTrapAnimation()
    {
        trapAnimator.SetBool("Istraped", true);
        StartCoroutine(WaitForAnimationEnd());
    }

    private IEnumerator WaitForAnimationEnd()
    {
        // アニメーションが切り替わるまで待機
        yield return null;

        // ステートが切り替わるまで待機
        while (trapAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash != trapAnimationHash)
            yield return null;

        // アニメーション終了まで待機
        while (trapAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
            yield return null;

        // TrapManagerのDestroyTrapを呼ぶ
        trapManager.DestroyTrap();
    }
}