using System.Collections.Generic;

using UnityEngine;

using UnityEngine.AI;



public class PatrollState : StateMachineBehaviour

{

    private float timer;

    private List<Transform> wayPoints = new List<Transform>();

    private NavMeshAgent agent;

    private Transform player;

    private float chaseRange = 8f;



    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)

    {

        player = GameObject.FindGameObjectWithTag("Player").transform;

        agent = animator.GetComponent<NavMeshAgent>();

        agent.speed = 1.5f;

        timer = 0f;



        GameObject[] go = GameObject.FindGameObjectsWithTag("wayPoints");

        foreach (GameObject g in go)

        {

            wayPoints.Add(g.transform);

        }



        if (wayPoints.Count > 0)

        {

            agent.SetDestination(wayPoints[Random.Range(0, wayPoints.Count)].position);

        }

    }



    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)

    {

        if (agent.remainingDistance <= agent.stoppingDistance)

        {

            if (wayPoints.Count > 0)

            {

                agent.SetDestination(wayPoints[Random.Range(0, wayPoints.Count)].position);

            }

        }



        timer += Time.deltaTime;

        if (timer > 10f)

        {

            animator.SetBool("isPatrolling", false);

        }



        float distance = Vector3.Distance(player.position, animator.transform.position);

        if (distance < chaseRange)

        {

            animator.SetBool("isChasing", true);

        }

    }



    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)

    {

        agent.SetDestination(agent.transform.position);

    }

}
