using UnityEngine;

public class PoolInimigos : ObjectPool
{
    protected float _timeReal;
    [SerializeField] protected float _timeStart = 3;
    [SerializeField] protected bool timerIsRunning = false;
    protected GameObject _tempInimigo;
    protected Transform _spawner;
    protected override void Start()
    {
        base.Start();
        _timeReal = _timeStart;
        timerIsRunning = true;
        _spawner = GetComponent<Transform>();
    }

    protected virtual void Update()
    {
        if (timerIsRunning)
        {
            if (_timeReal > 0)
            {
                _timeReal -= Time.deltaTime;
            }
            else
            {
                Debug.Log("Time has run out!");
                InimigoOn(_tempInimigo);
                _timeReal = _timeStart;
                //timerIsRunning = false;
            }
        }
    }

    protected virtual void InimigoOn(GameObject bullet)
    {
      //  bullet = PoolInimigos1._polInimigos1.GetPooledObject();
        if (bullet != null)
        {
            //bullet.transform.position = turret.transform.position;
            //bullet.transform.rotation = turret.transform.rotation;
            bullet.transform.SetParent(_spawner);
            bullet.transform.localPosition = Vector3.zero;
            bullet.SetActive(true);
        }
    }
}
