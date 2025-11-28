using UnityEngine;

public class BasketController : MonoBehaviour
{
    public float speed = 10f;
    public float moveRange = 8f;

    // Update is called once per frame
    void Update()
    {
        HandleKeyboard();
        HandleTouch();
    }

    void HandleKeyboard()
    {
        float h = Input.GetAxis("Horizontal");
        if (Mathf.Abs(h) > 0.01f)
        {
            Vector3 pos = transform.position;
            pos.x += h * speed * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, -moveRange, moveRange);
            transform.position = pos;
        }
    }

    void HandleTouch()
    {
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began || t.phase == TouchPhase.Stationary)
            {
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(t.position.x, t.position.y, 0));
                Vector3 pos = transform.position;
                // タッチ位置に向かってスムーズに移動させる（瞬間移動にしたい場合は直接代入）
                pos.x = Mathf.MoveTowards(pos.x, worldPos.x, speed * Time.deltaTime);
                pos.x = Mathf.Clamp(pos.x, -moveRange, moveRange);
                transform.position = pos;
            }
        }
    }
}
