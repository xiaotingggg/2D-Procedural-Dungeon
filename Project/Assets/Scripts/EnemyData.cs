using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyDifficulty
{
    Trivial,
    Easy,
    Medium,
    Hard,
    Boss
}

public class EnemyData : MonoBehaviour
{
    public EnemyDifficulty difficulty;
}
