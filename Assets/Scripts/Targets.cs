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

    private void Update()
    {
        if(_player == null)
        {
            return;
        }
    for(int i = 0; i < _targets.Length; i++)
        {
            // プレイヤーの向き
            var _playerfoward = _player.transform.forward;
            // プレイヤーの視野角
            var _playerView = Mathf.Cos(Mathf.Deg2Rad * 45f);
            // プレイヤーからターゲット方向
            var _PtoT = (_targets[0].transform.position - _player.transform.position).normalized;
            // 内積
            var _dot = Vector3.Dot(_playerfoward, _PtoT);

            if (_playerView <= _dot)
            {
                _targets[i] = _targets[i];
            }
            else
            {
                if()
                {

                }
                _targets[i] = null;
            }
        }

    }
}
