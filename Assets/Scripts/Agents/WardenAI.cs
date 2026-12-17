using UnityEngine;

public class WardenAI : MonoBehaviour
{
    public enum WardenState
    {
        Observe,
        Pursue,
        Search,
        Return
    }

    [SerializeField] private Transform chaser;
    [SerializeField] private Transform runner;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float searchDuration = 3;
    [SerializeField] private float stateTimer;


    [SerializeField] private Vector3 homePosition;
    [SerializeField] private Vector3 lastKnownChaserPosition;

    private WardenState currentState;

    private void Start()
    {
        homePosition = transform.position;
        currentState = WardenState.Observe;
    }

    private void Update()
    {
        EvaluateFSM();

        switch (currentState)
        {
            case WardenState.Observe:
                Observe();
                break;
            
            case WardenState.Pursue:
                Pursue();
                break;

            case WardenState.Search:
                Search();
                break;

            case WardenState.Return:
                ReturnHome();
                break;
        }
    }

    private void EvaluateFSM()
    {
        if (chaser == null) return;

        bool chaserDetected = Vector2.Distance(transform.position, chaser.transform.position) <= detectionRange;

        bool chaserIsChasing = Vector2.Distance(runner.transform.position, chaser.transform.position) <= 4f;

        if (chaserDetected && chaserIsChasing)
        {
            lastKnownChaserPosition = chaser.transform.position;
            ChangeState(WardenState.Pursue);
            return;
        }

        if (currentState == WardenState.Pursue)
        {
            if (!chaserIsChasing)
            {
                ChangeState(WardenState.Return);
                return;
            }

            if (!chaserDetected)
            {
                ChangeState(WardenState.Search);
                return;
            }
        }

        if (currentState == WardenState.Search)
        {
            stateTimer += Time.deltaTime;

            if (stateTimer >= searchDuration)
            {
                ChangeState(WardenState.Return);
            }
        }

        if (currentState == WardenState.Return && 
            Vector2.Distance(transform.position, homePosition) < 0.2f)
        {
            ChangeState(WardenState.Observe);
        }
    }

        private void ChangeState(WardenState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
    }

    private void Observe()
    {
        
    }

    private void Pursue()
    {
        
    }

    private void Search()
    {
        
    }

    private void ReturnHome()
    {
        
    }

}
