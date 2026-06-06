using System.Collections;
using UnityEngine;

public class ZombieController : MonoBehaviour
{
    public float moveSpeed = 1.5f;

    private Animator animator;
    private SoundStage currentStage = null;

    private bool isEating = false;
    private bool isDancing = false;
    private bool isDead = false;

    private float dancingTimer = 0f;
    private const float danceKillTime = 3f;

    void Start()
    {
        animator = GetComponent<Animator>();
        PlayWalk();
    }

    void Update()
    {
        if (isDead) return;

        // ---------------------------
        // Check exit left boundary
        // ---------------------------
        if (!isDead && transform.position.x < -18f)
        {
            GameManager.Instance.ZombieDiedOrExited();
            Destroy(gameObject);
            return;
        }

        // ---------------------------
        // Check if stage stopped playing
        // ---------------------------
        if (isDancing && currentStage != null && !currentStage.IsPlaying())
        {
            StopDancing();
        }

        // ---------------------------
        // Dance kill timer
        // ---------------------------
        if (isDancing)
        {
            dancingTimer += Time.deltaTime;

            if (dancingTimer >= danceKillTime)
            {
                Die();
                return;
            }
        }

        // ---------------------------
        // Movement
        // ---------------------------
        if (!isEating && !isDancing)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        }
    }

    // ---------------------------
    // TRIGGERS
    // ---------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        // Candy logic
        if (collision.CompareTag("Candy") && !isEating && !isDancing)
        {
            Candy candy = collision.GetComponent<Candy>();
            if (candy != null && !candy.isBeingEaten)
            {
                StartCoroutine(EatCandy(candy));
            }
        }

        // SoundStage enter
        if (collision.CompareTag("SoundStage"))
        {
            currentStage = collision.GetComponent<SoundStage>();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isDead) return;
        if (!collision.CompareTag("SoundStage")) return;

        SoundStage stage = collision.GetComponent<SoundStage>();
        if (stage == null) return;

        if (stage.IsPlaying() && !isDancing)
        {
            StartDancing();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("SoundStage"))
        {
            StopDancing();
            if (currentStage == collision.GetComponent<SoundStage>())
                currentStage = null;
        }
    }

    // ---------------------------
    // ANIMATION CONTROLS
    // ---------------------------
    private void StartDancing()
    {
        if (isEating || isDead || isDancing) return;

        isDancing = true;
        dancingTimer = 0f;
        animator.Play("Zombie_Dance");
    }

    private void StopDancing()
    {
        if (!isDancing || isDead) return;

        isDancing = false;
        dancingTimer = 0f;
        PlayWalk();
    }

    private void PlayWalk()
    {
        if (!isEating && !isDancing && !isDead)
        {
            animator.Play("Zombie_Walk");
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        isEating = false;
        isDancing = false;

        animator.Play("Zombie_Die");
        Destroy(gameObject, 2f);
        GameManager.Instance.ZombieDiedOrExited();
    }

    // ---------------------------
    // EATING LOGIC
    // ---------------------------
    private IEnumerator EatCandy(Candy candy)
    {
        isEating = true;
        candy.isBeingEaten = true;

        animator.Play("Zombie_Eat");

        float savedSpeed = moveSpeed;
        moveSpeed = 0;

        yield return new WaitForSeconds(3f);

        Destroy(candy.gameObject);

        //Update candy eaten counter
        GameManager.Instance.CandyEaten();

        isEating = false;
        moveSpeed = savedSpeed;
        PlayWalk();
    }
}
