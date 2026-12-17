using System.Collections.Generic;
using UnityEngine;


public class RunnerAI : MonoBehaviour
{
    public enum RunnerState
    {
        Collecting,
        Flee, 
        Wander,
        Idle
    }

    [SerializeField] private Transform chaser;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 4f; 
    [SerializeField] private float objectiveRange = 7f;
    [SerializeField] private float pathingRefresh = 0.5f;
    [SerializeField] private float fleeDistance = 6f;
    [SerializeField] private float wanderDistance = 3f;
    [SerializeField] private Transform currentObjective;
    private AStarPathfinder pathfinder;
    private RunnerState currentState;
    private List<Vector3> path = new List<Vector3>();
    private Vector3 wanderTarget;

    private void Start()
    {
        currentState = RunnerState.Wander;
    }

    private void Update()
    {
        EvaluateFSM();

        switch (currentState)
        {
            case RunnerState.Collecting:
                CollectObjective();
                break;
            
            case RunnerState.Flee:
                FleeFromChaser();
                break;
            
            case RunnerState.Wander:
                Wander();
                break;

            case RunnerState.Idle:
                StopMoving();
                break;
        }

    }

    private void EvaluateFSM()
    {
        GameObject[] objectives = GameObject.FindGameObjectsWithTag("Objectives");

        float distanceToChaser = Vector2.Distance(transform.position, chaser.position);

        if (chaser != null && distanceToChaser <= detectionRange)
        {
            ChangeState(RunnerState.Flee);
            return;
        }

        if (objectives.Length == 0)
        {
            ChangeState(RunnerState.Idle);
            return;
        }

        if (currentObjective != null)
        {
            ChangeState(RunnerState.Collecting);
        }
        else
        {
            ChangeState(RunnerState.Wander);
        }

    }
        void ChangeState(RunnerState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        path.Clear();

    }

    private void CollectObjective()
    {
        
    }

    private void FleeFromChaser()
    {
        
    }

    private void Wander()
    {
        
    }

    private void StopMoving()
    {
        
    }

}
