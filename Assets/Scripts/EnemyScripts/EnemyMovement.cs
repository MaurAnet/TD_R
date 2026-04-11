using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform pathParent;

    private Enemy _enemy;

    private Transform[] _waypoints;
    private int _currentWaypoint = 0;
    private SpriteRenderer _spriteRenderer;

    void Start(){
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _enemy = GetComponent<Enemy>();

        //setting up array Path
        _waypoints = new Transform[pathParent.childCount];
        for (int i = 0; i < pathParent.childCount; i++)
        {
            _waypoints[i] = pathParent.GetChild(i);
        }
    }

    void Update(){
        //destroy enemy when it reaches last waypoint
        if (_currentWaypoint >= _waypoints.Length){
            _enemy.ReachEnd();
            return;
        }
        _enemy.AddProgress(_enemy.moveSpeed * Time.deltaTime);

        //does not move if rooted
        if (_enemy.IsRooted)
            return;

        //get current waypoint
        Vector3 currentTarget = _waypoints[_currentWaypoint].position;
        //get direction (for flipping sprites)
        Vector3 direction = (currentTarget - transform.position).normalized;

        //moves to current waypoint
        transform.position = Vector3.MoveTowards(transform.position, currentTarget, _enemy.moveSpeed * Time.deltaTime);
        
        //change facing direction based on x
        if (direction.x > 0.01f)
            _spriteRenderer.flipX = false;
        else if (direction.x < -0.01f)
            _spriteRenderer.flipX = true;

        //continue to next waypoint
        if (Vector3.Distance(transform.position, currentTarget) < 0.05f)
            _currentWaypoint++;
    }

    //Knockbacks
    public void Knockback(float distance){
        transform.position = Vector3.MoveTowards(
            transform.position,
            _waypoints[Mathf.Max(_currentWaypoint - 1, 0)].position,
            distance
        );

        MoveBack(distance);
    }
    //has to be negative
    private void MoveBack(float distance){
        _enemy.AddProgress(-distance);
    }
}