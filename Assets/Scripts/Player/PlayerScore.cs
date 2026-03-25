using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    public GameSceneUIManager uimanager;
    public GameObject DeathParicle;
    void Dead()
    {
        Destroy(gameObject);
        Instantiate(DeathParicle, transform.position, transform.rotation, transform.parent);
        uimanager.Dead();
        ScoreManager.ScoreManagerInstance.UpdateHighScore();
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("ScoreTrigger"))
        {
            ScoreManager.ScoreManagerInstance.UpdateScore();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
        {
            Dead();
        }
    }
}
