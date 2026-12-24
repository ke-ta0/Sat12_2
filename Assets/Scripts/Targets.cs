using System.Collections.Generic;
using UnityEngine;

public class Targets : MonoBehaviour
{
    // ターゲットの数
    // [SerializeField] private const int _TargetNum = 10;
    // 敵のリスト
    [SerializeField] private Target[] _targets;
    // プレイヤー
    [SerializeField] private Player _player;
   // [SerializeField] private float _viewAngle = 45f; 

    private Renderer[] _renderers;
    private Color[] _defaultColors;

    private void Start()
    {
        _renderers = new Renderer[_targets.Length];
        _defaultColors = new Color[_targets.Length];

        for (int i = 0; i < _targets.Length; i++)
        {
            if (_targets[i] == null) continue;

            _renderers[i] = _targets[i].GetComponent<Renderer>();
            if (_renderers[i] != null)
            {
                _defaultColors[i] = _renderers[i].material.color;
            }
        }
    }

    private void Update()
    {
        if (_player == null)
        {
            return;
        }
        for (int i = 0; i < _targets.Length; i++)
        {
            if (_targets[i] == null || _renderers[i] == null) continue;

            // プレイヤーの向き
            var _playerfoward = _player.transform.forward;
            // プレイヤーの視野角
            var _playerView = Mathf.Cos(Mathf.Deg2Rad * _player.Angle);
            // プレイヤーからターゲット方向
            var _PtoT = (_targets[i].transform.position - _player.transform.position).normalized;
            // 内積
            var _dot = Vector3.Dot(_playerfoward, _PtoT);

            if (_playerView <= _dot)
            {
                _renderers[i].material.color = Color.red;
            }
            else
            {
                _renderers[i].material.color = _defaultColors[i];
            }
        }
    }
}