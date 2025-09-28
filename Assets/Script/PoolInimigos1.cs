using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PoolInimigos1 : PoolInimigos
{
    public static PoolInimigos1 _polInimigos1;
  

    protected override void Awake()
    {
        _polInimigos1 = this;
    }


    protected override void InimigoOn(GameObject bullet)
    {
        bullet = PoolInimigos1._polInimigos1.GetPooledObject();
        base.InimigoOn(bullet);
      
    }

}
