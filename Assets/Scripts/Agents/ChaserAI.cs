using Unity.VisualScripting;
using UnityEngine;

public class ChaserAI : MonoBehaviour
{
    public enum ChaserState
    {
        Chase,
        Search,
        Investigate,
        Return
        
    }

    [SerializeField] private Transform runner;
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float wanderDistance = 4f;
    [SerializeField] private float investigateDuration = 4f;
    [SerializeField] private float stateTimer;
    [SerializeField] private Vector3 homePosition;
    [SerializeField] private Vector3 lastKnownPosition;
    [SerializeField] private Vector3 wanderTarget;

    private ChaserState currentState;

    private void Start()
    {
        homePosition = transform.position;
        currentState = ChaserState.Search;
        PickWanderTarget();
    }

    private void Update()
    {
        EvaluateFSM();

        switch (currentState)
        {
            case ChaserState.Search:
                Search();
                break;

            case ChaserState.Chase:
                Chase();
                break;

            case ChaserState.Investigate:
                Investigate();
                break;

            case ChaserState.Return:
                ReturnHome();
                break;
        }
    }
    private void EvaluateFSM()
    {
        bool runnerDetected = runner != null &&
             Vector2.Distance(transform.position, runner.position)<= detectionRange;

        if (runnerDetected)
        {
            lastKnownPosition = runner.position;
            ChangeState(ChaserState.Chase);
            return;
        }

        if (currentState == ChaserState.Chase)
        {
            ChangeState(ChaserState.Investigate);
            return;
        }

        if (currentState == ChaserState.Investigate &&
            stateTimer >= investigateDuration)
        {
            ChangeState(ChaserState.Return);
            return;
        }

        if (currentState == ChaserState.Return &&
            Vector2.Distance(transform.position, homePosition) < 0.2f)
        {
            ChangeState(ChaserState.Search);
        }
    }
    

    private void ChangeState(ChaserState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
        stateTimer = 0f;

        if (newState == ChaserState.Search)
            PickWanderTarget();
    }

    private void Search()
    {
        MoveTowards(wanderTarget);

        if (Vector2.Distance(transform.position, wanderTarget) < 0.2f)
        {
            PickWanderTarget();
        }


    }

    private void Chase()
    {
        if (runner == null) return;

        lastKnownPosition = runner.position;
        MoveTowards(runner.position);
    }

    private void Investigate()
    {
        stateTimer += Time.deltaTime;
        MoveTowards(lastKnownPosition);
    }

    private void ReturnHome()
    {
        MoveTowards(homePosition);
    }

    private void MoveTowards(Vector3 target)
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );
    }

    private void PickWanderTarget()
    {
        Vector2 randomPosition = 
            Random.insideUnitCircle * wanderDistance;

        wanderTarget = homePosition + new Vector3(randomPosition.x, randomPosition.y, 0);
    }
}

