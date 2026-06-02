using System.Collections.Generic;
using UnityEngine;

using Vector3 = UnityEngine.Vector3;

public class CreeperController : EnemyController
{
    private enum CreeperState
    {
        HIDING,
        HUNTING,
        ATTACKING
    }
    
    public GameObject player;
    public AudioSource source;
    public List<GameObject> bushes;
    public float runSpeed;
    public float creepSpeed;
    public int damage;
    public float attackDist;
    public int minHuntCooldown;
    public int maxHuntCooldown;
    public int attackCooldown;

    private CreeperState _state = CreeperState.HIDING;
    private float _facingDot;
    private int _dirTimer = 0;
    private int _huntTimer = 0;
    private int _attackTimer = 0;
    private HealthHunger _playerHealth;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerHealth = player.GetComponent<HealthHunger>();
        _attackTimer = attackCooldown;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //print(_state);
        _facingDot = Vector3.Dot(player.transform.forward, transform.forward);
        //print(_facingDot);
        switch (_state)
        {
            case CreeperState.HIDING:
                HidingUpdate();
                break;
            case CreeperState.HUNTING:
                HuntingUpdate();
                break;
            case CreeperState.ATTACKING:
                AttackingUpdate();
                break;
            default:
                break;
        }
    }

    private void HidingUpdate()
    {
        GameObject bush = GetClosestBush();
        transform.LookAt(player.transform);
        if ((bush.transform.position - transform.position).sqrMagnitude > 5)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                bush.transform.position + new Vector3(0,1.5f,0), 
                runSpeed);
        } else if ((player.transform.position - transform.position).sqrMagnitude < 25f)
        {
            _state = CreeperState.ATTACKING;
        }
        
        if (_huntTimer > 0)
        {
            print("waiting");
            _huntTimer--;
            return;
        }
        
        // print(Vector3.Dot(player.transform.forward, _facingDir));
        if (_facingDot >= 0f)
        {
            _dirTimer++;
        }

        if (_dirTimer > 100)
        {
            source.Play();
            _dirTimer = 0;
            _state = CreeperState.HUNTING;
        }
    }
    
    private void HuntingUpdate()
    {
        // if seen
        if (_facingDot <= 0f)
        {
            _huntTimer = Random.Range(minHuntCooldown, maxHuntCooldown);
            _state = CreeperState.HIDING;
        }
        
        transform.position = Vector3.MoveTowards(
            transform.position, 
            player.transform.position,
            creepSpeed);
        
        transform.LookAt(player.transform);

        if ((player.transform.position - transform.position).sqrMagnitude < attackDist)
        {
            _playerHealth.health -= damage;
            player.transform.Rotate(0,-45,0);
            _state = CreeperState.HIDING;
        }
    }
    
    private void AttackingUpdate()
    {
        if ((player.transform.position - transform.position).sqrMagnitude > attackDist)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                player.transform.position,
                creepSpeed / 2);
        }
        
        if (_attackTimer > 0)
        {
            _attackTimer--;
        }
        else
        {
            _playerHealth.health -= damage / 4;
            _attackTimer = attackCooldown;
        }
    }

    private GameObject GetClosestBush()
    {
        GameObject closest = bushes[0];
        float dist = 100000;
        
        foreach (GameObject bush in bushes)
        {
            float d = (bush.transform.position - transform.position).sqrMagnitude;

            if (d < dist)
            {
                closest = bush;
                dist = d;
            }
        }

        return closest;
    }
}
