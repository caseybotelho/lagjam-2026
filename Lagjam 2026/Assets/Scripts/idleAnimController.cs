using UnityEngine;

public class idleAnimController : StateMachineBehaviour
{
    private float _timeUntilNext;

    private bool _nextAnim;
    private float _boilTime;
    private bool _isIdle;
    private int idlePick;

    
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _timeUntilNext = Random.Range(3.5f, 6.5f);
        _isIdle = false;
        animator.SetBool("NextAnim", false);
        animator.SetBool("Blink", true);
        _boilTime = 0;

    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_isIdle == false)
        {
            _boilTime += Time.deltaTime;

            if(_boilTime > _timeUntilNext)
            {
                _isIdle = true;
                idlePick = Random.Range(1, 5);

                if (idlePick == 1)
                {
                    animator.SetBool("Blink", false);
                    animator.SetBool("NextAnim", true);

                }
                else
                {
                    animator.SetBool("Blink", true);
                    animator.SetBool("NextAnim", true);
                }
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _isIdle = false;
        animator.SetBool("NextAnim", false);
    }

}
