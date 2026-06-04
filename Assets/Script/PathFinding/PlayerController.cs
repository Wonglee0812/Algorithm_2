using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Coroutine movementCoroutine;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        //None stop during moving through waypoint
        agent.autoBraking = false;

    }

    public void PlayerMoveControl(List<Vector2> path)
    {
        if (path.Count <= 0 || path == null) return;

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

            while(agent.pathPending || agent.remainingDistance > 0.2f)
            {
                yield return null;
            }    
        }

        agent.autoBraking = true;
        agent.velocity = Vector3.zero;
    }    
}
