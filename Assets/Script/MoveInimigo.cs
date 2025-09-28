using UnityEngine;
using UnityEngine.AI;

public class MoveInimigo : MonoBehaviour
{
    NavMeshAgent _meshAgent;
  //  [SerializeField] Transform _player;
    [SerializeField] GameController1 _gameController1;
    void Start()
    {
        _gameController1 = GameObject.FindWithTag("GameController").GetComponent<GameController1>();
        _meshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        _meshAgent.SetDestination(_gameController1._player.transform.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameObject.SetActive(false);
        }
    }
}
