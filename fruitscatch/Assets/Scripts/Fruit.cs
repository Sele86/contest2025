using UnityEngine;

public class Fruit : MonoBehaviour
{
    public int scoreValue = 10;

    void OnCollisionEnter2D(Collision2D collision)
    {
        //Groundに当たった
        if (collision.collider.CompareTag("Ground"))
        {
            //ミス処理
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Basket"))
        {
            //スコア加算
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null) gm.AddScore(scoreValue);

            //キャッチ演出
            Destroy(gameObject);
        }
    }
}
