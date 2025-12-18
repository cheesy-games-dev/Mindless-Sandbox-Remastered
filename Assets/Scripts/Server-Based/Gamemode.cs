using UnityEngine;

namespace Game
{
    public abstract class Gamemode : ScriptableObject
    {
        public abstract void Start();
        public abstract void Update();
        public abstract void End();
    }
}
