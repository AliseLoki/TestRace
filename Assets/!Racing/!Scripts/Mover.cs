using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Mover : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private float _minDistance = 5.1f;

    private int _index;

    public void StartMove(List<Vector3> points)
    {
        StartCoroutine(MoveRoutine(points));
    }

    private IEnumerator MoveRoutine(List<Vector3> points)
    {
        while (_index < points.Count)
        {
            _agent.SetDestination(points[_index]);

            if (_agent.remainingDistance < _minDistance)
            {
                _index++;
            }
            yield return null;
        }
    }
}