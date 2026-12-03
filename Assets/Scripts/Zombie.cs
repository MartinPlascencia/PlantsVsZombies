using UnityEngine;
using System.Collections;
using System;
public class Zombie : Character
{
    [SerializeField]
    private ZombieData zombieData;
    private DetectTarget detectTarget;
    private Health currentTarget;
    public event Action<Zombie> onDie;
    public event Action onWin;
    public event Action<Zombie> RegisterEnemy;
    private bool hasWon;
    private bool canAttack;
    protected void RegisterEnemyZombie(Zombie enemy)
    {
        RegisterEnemy?.Invoke(enemy);
    }
    protected override void Awake()
    {
        base.Awake();
        health.SetMaxHealth(zombieData.maxHealth);
        detectTarget = GetComponent<DetectTarget>();
        detectTarget.SetRange(zombieData.attackRange);
    }
    public void Win()
    {
        characterAnimator.Play("Dance");
        hasWon = true;
        StopAllCoroutines();
        characterCollider.enabled = false;
        ActivateTargetDetection(false);
    }
    public override void Die()
    {
        ActivateTargetDetection(false);
        SoundManager.instance.Play(zombieData.deathSound);
        PoolManager.Instance.GetObject(zombieData.deathParticles, transform.position);
        onDie?.Invoke(this);
        base.Die();
    }
    protected override void OnEnable()
    {
        SoundManager.instance.Play(zombieData.appearSound);
        currentTarget = null;
        base.OnEnable();
        health.Initialize();
    }
    public override void Initialize()
    {
        base.Initialize();
        canAttack = true;
        ActivateTargetDetection(true);
    }
    private void ActivateTargetDetection(bool isActive)
    {
        detectTarget.SetActive(isActive);
        if (isActive)
        {
            detectTarget.OnTargetDetected += OnTargetDetected;
        }
        else
        {
            detectTarget.OnTargetDetected -= OnTargetDetected;
        }
    }
    protected virtual void Update()
    {
        if (health.IsDead || hasWon) return;
        if (currentTarget == null)
        {
            Move();
        }
        else
        {
            Attack();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("House"))
        {
            onWin?.Invoke();
        }
    }
    private void Attack()
    {
        if (!canAttack) return;
        StartCoroutine(PerformAttack());
    }
    private IEnumerator PerformAttack()
    {
        canAttack = false;
        SoundManager.instance.Play(zombieData.attackSound);
        characterAnimator.Play("Attack", 0, 0f);
        yield return new WaitForSeconds(zombieData.attackCooldown);
        currentTarget.TakeDamage(zombieData.damage);
        SoundManager.instance.Play(zombieData.hitSound);
        PoolManager.Instance.GetObject(zombieData.attackParticles, currentTarget.transform.position);
        if (currentTarget.IsDead) currentTarget = null;
        yield return new WaitForSeconds(zombieData.attackCooldown);
        canAttack = true;
    }
    private void Move()
    {
        transform.Translate(Vector3.forward * zombieData.moveSpeed * Time.deltaTime);
        characterAnimator.Play("Walk");
    }
    private void OnTargetDetected(Health target)
    {
        if(target.IsDead || currentTarget == target) return;
        if (currentTarget != null)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            float newDistance = Vector3.Distance(transform.position, currentTarget.transform.position);
            if (newDistance > distance)
            {
                currentTarget = target;
                return;
            }
        }
        currentTarget = target;
    }
}
