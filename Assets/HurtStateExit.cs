using UnityEngine;

public class HurtStateExit : StateMachineBehaviour
{
        // Beim Verlassen der Zombie_HurtAnimation wird diese Funktion aufgerufen
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // 1. Setze den "isHurt"-Schalter zurück auf "false"
        animator.SetBool("isHurt", false);

        ZombieAI ai = animator.GetComponent<ZombieAI>();
        
        // Geschwindigkeit wird zurückgesetzt 
        if (ai != null)
        {
            ai.RestoreMoveSpeed();
        }
    }
}