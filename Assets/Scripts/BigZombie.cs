using UnityEngine;
using System.Collections;

public class BigZombie : Zombie
{
    [SerializeField]
    private GameObject prefabZombie;
    [SerializeField]
    private Transform spawnPoint;
    [SerializeField]
    private Transform targetZone;
    [SerializeField]
    private float throwSpeed = 5f;
    private bool isThrowing = false;
    protected override void OnEnable()
    {
        isThrowing = false;
        base.OnEnable();
    }
    protected virtual void Update()
    {
        if (isThrowing) return;
        base.Update();
    }
    public void Throw()
    {
        isThrowing = true;
        Zombie zombie = PoolManager.Instance.GetObject(prefabZombie, 
            spawnPoint.position).GetComponent<Zombie>();
        characterAnimator.Play("Throw", 0, 0f);
        StartCoroutine(ThrowRoutine(zombie));
    }
    private IEnumerator ThrowRoutine(Zombie zombie)
    {
        while (Vector3.Distance(zombie.transform.position, targetZone.position) > 0.1f)
        {
            zombie.transform.position = Vector3.MoveTowards(zombie.transform.position, 
                targetZone.position, Time.deltaTime * throwSpeed);
            yield return null;
        }
        zombie.Initialize();
        isThrowing = false;
    }

}
