using UnityEngine;
using System.Collections;

public class BigZombie : Zombie
{
    [SerializeField]
    private GameObject prefabZombie;
    [SerializeField]
    private Transform targetZone;
    [SerializeField]
    private float throwTime = 1f;
    private ThrowObject throwObject;
    private bool isThrowing = false;
    protected override void Awake()
    {
        base.Awake();
        throwObject = GetComponent<ThrowObject>();
    }
    protected override void OnEnable()
    {
        isThrowing = false;
        base.OnEnable();
    }
    protected override void Update()
    {
        if (isThrowing) return;
        base.Update();
    }
    public void Throw()
    {
        StopAllCoroutines();
        isThrowing = true;
        StartCoroutine(ThrowRoutine());
    }
    private IEnumerator ThrowRoutine()
    {
        characterAnimator.Play("Throw", 0, 0f);
        yield return new WaitForSeconds(throwTime);
        Zombie zombie = PoolManager.Instance.GetObject(prefabZombie,
            Vector3.zero).GetComponent<Zombie>();
        RegisterEnemyZombie(zombie);
        yield return throwObject.StartCoroutine(throwObject.ThrowRoutine(zombie.transform, 
            targetZone.position));
        isThrowing = false;
        zombie.Initialize();
    }

}
