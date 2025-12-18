using UnityEngine;

namespace Game
{
    public interface IDamagable
    {
        public void GiveHP(uint amount);

        public void TakeHP(uint amount);
    }
}
