using System.Collections.Generic;
using UnityEngine;

public class Targets : MonoBehaviour
{
    // ターゲットの数
    [SerializeField] private const int _TargetNum = 10;
    // 敵のリスト
    [SerializeField] private Target[] _targets = new Target[_TargetNum];
    // プレイヤー
    [SerializeField] private Player _player;
}
