using UnityEngine;

using UnityEngine.AI;

using System.Collections.Generic;



public class PatrolState : StateMachineBehaviour

{

    NavMeshAgent agent;

    List<Transform> waypoints = new List<Transform>();

    Transform player;

    float chaseRange = 8f;



    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)

    {

        agent = animator.GetComponent<NavMeshAgent>();

        agent.isStopped = false;



        GameObject[] points = GameObject.FindGameObjectsWithTag("wayPoints");



        waypoints.Clear();

        foreach (GameObject p in points)

        {

            waypoints.Add(p.transform);

        }



        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)

        {

            player = playerObj.transform;

        }



        MoveToRandomPoint();

    }



    void MoveToRandomPoint()

    {

        if (agent != null && waypoints.Count > 0)

        {

            int index = Random.Range(0, waypoints.Count);

            agent.SetDestination(waypoints[index].position);

        }

    }



    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)

    {

        if (agent != null && !agent.pathPending && agent.remainingDistance < 0.5f)

        {

            MoveToRandomPoint();

        }



        if (player != null)

        {

            float distance = Vector3.Distance(player.position, animator.transform.position);



            if (distance < chaseRange)

            {

                animator.SetBool("isChasing", true);

            }

        }

    }

}
