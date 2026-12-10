using UnityEngine;

namespace CancerGame.Minigames.MG2
{
    public class RunnerObstacleRow : MonoBehaviour
    {
        public bool[] blockedLanes = new bool[3];
        public bool scored;

        public void MoveDown(float speed, float dt)
        {
            transform.Translate(Vector3.down * (speed * dt), Space.World);
        }
    }
}
