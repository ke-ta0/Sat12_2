using System.Data;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("移動関係")]
    private Vector3 _Vec = new Vector3(0, 0, 0);
    // 移動量
    [SerializeField] private float _Scalar = 0.1f;

    [Header("回転関係")]
    // 角速度
    [SerializeField] private  float _RotScalar = 0.1f;
    // x軸
    private float rotationX_ = 0;
    // y軸
    private float rotationY_ = 0;
    private Vector3 _Rot = new Vector3(0, 0, 0);
    [Header("視野関係")]
    // 視野
    [SerializeField] private float _angle;
    public float Angle => _angle;
    // Update is called once per frame
    void Start()
    {
       Application.targetFrameRate = 60;
    }
    void Update()
    {
        Move();
        Roatate();
    }

    // 前後移動処理
    void Move()
    {
        // 移動ベクトル初期化
        _Vec.x = 0;
        _Vec.y = 0;
        _Vec.z = 0;

        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("前進");
            _Vec += transform.forward * _Scalar;
        }

        if (Input.GetKey(KeyCode.S))
        {
            Debug.Log("後退");
            _Vec -= transform.forward * _Scalar;
        }

        var pos = transform.position;

        pos.x += _Vec.x;
        pos.y += _Vec.y;
        pos.z += _Vec.z;

        transform.position = pos;
    }
    // 視点移動処理
    void Roatate()
    {

        if (Input.GetKey(KeyCode.UpArrow))
        {
            Debug.Log("視点上移動");
            rotationY_ += _RotScalar;
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            Debug.Log("視点下移動");
            rotationY_ -= _RotScalar;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            Debug.Log("視点右移動");
            rotationX_ += _RotScalar;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Debug.Log("視点左移動");
            rotationX_ -= _RotScalar;

        }

        float _radian = rotationX_ * Mathf.Deg2Rad;

        _Rot.x = Mathf.Cos(_radian);
        _Rot.y = Mathf.Sin(_radian);

        _Rot = _Rot * _RotScalar;

        // 回転を反映する
        transform.rotation = Quaternion.LookRotation(new Vector3(_Rot.y, 0, _Rot.x)) * Quaternion.Euler(rotationY_, 0, 0);
    }
}
