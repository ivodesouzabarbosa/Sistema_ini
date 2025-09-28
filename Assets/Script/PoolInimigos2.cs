using UnityEngine;

public class PoolInimigos2 : PoolInimigos
{
    public static PoolInimigos2 _polInimigos2;


    protected override void Awake()
    {
        _polInimigos2 = this;
    }


    protected override void InimigoOn(GameObject bullet)
    {
        bullet = PoolInimigos2._polInimigos2.GetPooledObject();
        base.InimigoOn(bullet);

    }

}
