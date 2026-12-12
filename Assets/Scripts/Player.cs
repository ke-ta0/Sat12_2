using UnityEngine;

public class Player : MonoBehaviour
{
    private Vector3 _Vec = new Vector3(0, 0, 0);
    // 移動量
    private const float _Scalar = 0.1f;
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
            _Vec.z += _Scalar;
        }

        if (Input.GetKey(KeyCode.S))
        {
            Debug.Log("後退");
            _Vec.z -= _Scalar;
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
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            Debug.Log("視点下移動");
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            Debug.Log("視点右移動");

        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Debug.Log("視点左移動");

        }

    }
}
