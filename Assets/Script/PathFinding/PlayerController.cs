using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Coroutine movementCoroutine;
    private Animator animator;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        // Disables auto-braking to ensure continuous, smooth movement between waypoints.
        agent.autoBraking = false;
        animator = GetComponent<Animator>();

    }

    public void PlayerMoveControl(List<Vector2> path)
    {
        if (path == null ||path.Count <= 0 ) return;

        if(movementCoroutine != null)
        {
            StopAllCoroutines();
        }
        movementCoroutine = StartCoroutine(FollowPath(path));
    }    

    private IEnumerator FollowPath(List<Vector2> path)
    {
        for (int i = 0; i < path.Count; i++)
        {
            Vector2 node = path[i];
            Vector3 target = new Vector3(node.x, 0, node.y);
            agent.SetDestination(target);
            animator.SetBool("isMove", true);
            while(agent.pathPending || agent.remainingDistance > 0.2f)
            {
                yield return null;
            }    
        }

        agent.autoBraking = true;
        animator.SetBool("isMove", false);
        agent.velocity = Vector3.zero;
    }    
}
