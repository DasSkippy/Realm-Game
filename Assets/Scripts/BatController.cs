using System;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace RealmGame
{
    public class BatController : EnemyController
    {
        private enum BatState
        {
            SLEEP,
            STOP,
            PURSUIT,
            HUNTING,
            ATTACK
        }
        
        public float moveSpeed = 0.05f;
        public float stoppingDist = 10f;
        public float lostDist = 50f;
        public float biteDist = 1f;
        public float retreatSpeed = 0.1f;
        public int huntCooldown = 60;
        public int damage = 10;
        
        private GameObject _target = null;
        private int _huntTime = 0;
        private BatState _currentState = BatState.SLEEP;
        private float _lastHuntY = 0;
        private bool _retreatFlag = false;
        private Vector3 _startingPos;

        public void Start()
        {
            _startingPos = transform.position;
        }
        public void OnTriggerEnter(Collider other)
        {
            // reverse osmosis
            if (!other.CompareTag("Player")) return;
            
            _target = other.gameObject;
            _currentState = BatState.PURSUIT;
        }

        public void Update()
        {
            if (!_target || _currentState == BatState.SLEEP) return;

            // offset to meet at eye level
            var distVector = _target.transform.position + new Vector3(0, 1, 0) - transform.position;
            var dist = distVector.sqrMagnitude;

            switch (_currentState)
            {
                case BatState.STOP:
                    StopUpdate();
                    break;
                case BatState.PURSUIT:
                    PursuitUpdate(dist);
                    break;
                case BatState.HUNTING:
                    HuntUpdate(distVector, dist);
                    break;
                case BatState.ATTACK:
                    AttackUpdate(distVector, dist);
                    break;
                    
                default:
                    break;
            }
        }

        private void StopUpdate()
        {
            float dist = (_startingPos - transform.position).sqrMagnitude;

            if (dist < 1)
            {
                _currentState = BatState.SLEEP;
                return;
            }
            
            transform.position = Vector3.MoveTowards(
                transform.position, 
                _startingPos, 
                moveSpeed);
        }

        private void PursuitUpdate(float dist)
        {
            print(dist);

            if (dist > lostDist)
            {
                _currentState = BatState.STOP;
                return;
            }
            if (dist > stoppingDist)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position, 
                    _target.transform.position, 
                    moveSpeed);
            }
            else
            {
                _currentState = BatState.HUNTING;
                print("hunting");
            }
        }

        private void HuntUpdate(Vector3 distVector, float dist)
        {
            var pursuitDir = distVector.normalized;
            _huntTime += 1;

            if (_huntTime >= huntCooldown)
            {
                _huntTime = 0;
                _currentState = BatState.ATTACK;
                _lastHuntY = transform.position.y;
                print("attack");
            }
            bool res = Physics.Raycast(transform.position, -pursuitDir, 1);
            Debug.DrawRay(transform.position, -pursuitDir, Color.green);

            // retreat
            if (dist < stoppingDist && !res)
            {
                float ramping = dist / stoppingDist;
                transform.position = Vector3.MoveTowards(
                    transform.position, 
                    transform.position + -pursuitDir * 10, 
                    retreatSpeed * ramping);
            }
            else if (dist > stoppingDist * 2)
            {
                _currentState = BatState.PURSUIT;
                print("pursuit");
            }
        }

        private void AttackUpdate(Vector3 distVector, float dist)
        {
            var pursuitDir = distVector.normalized;
            var targetPos = _retreatFlag ? new Vector3(
                _target.transform.position.x + -pursuitDir.x * 10, 
                _lastHuntY,
                _target.transform.position.z + -pursuitDir.z * 10 
                ) : _target.transform.position + Vector3.up;
            
            float ramping = Mathf.Clamp(dist, moveSpeed, 10);
            
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPos, 
                moveSpeed * ramping);

            if (_retreatFlag && dist > stoppingDist)
            {
                _currentState = BatState.HUNTING;
                _retreatFlag = false;
                return;
            }
            
            if (!_retreatFlag && dist <= biteDist)
            {
                print("ow");
                _target.GetComponent<HealthHunger>().health -= damage;
                _retreatFlag = true;
            }
        }
    }
}